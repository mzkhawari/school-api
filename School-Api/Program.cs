using SchoolApi.dbModels.application;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json.Serialization;
using SchoolApi.Helper.Middleware;
using Microsoft.OpenApi.Models;
using SchoolApi.Helper.Services;
using Microsoft.AspNetCore.ResponseCompression;
using SchoolApi.dbModels.persistence.repository;
using SchoolApi.dbModels.persistence;
using SchoolApi.Helper.AttributeFilter;
using SchoolApi.signalR.Models;
using Microsoft.AspNetCore.Http.Connections;
using SchoolApi.dbModels.persistence.dataService;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

ConfigureMiddleware(app);
ConfigureEndpoints(app);

app.Run();

void ConfigureServices(IServiceCollection services, IConfiguration configuration)
{
    // Configuration validation
    var jwtConfig = configuration.GetSection("Jwt");
    if (string.IsNullOrEmpty(jwtConfig["Key"]))
    {
        throw new InvalidOperationException("JWT configuration is missing");
    }

    // Controllers with JSON options
    services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

    // Authentication
    services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = configuration["Jwt:Issuer"],
            ValidAudience = configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["Jwt:Key"] ?? "")
            ),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero
        };
    });

    services.AddAuthorization();
    services.AddMemoryCache();
    //Register all CrudEntityServices automatically
    services.Scan(scan => scan
        .FromAssembliesOf(typeof(ICrudEntityService<>), typeof(CrudEntityService<>))
        .AddClasses(classes => classes.AssignableTo(typeof(ICrudEntityService<>)))
        .AsImplementedInterfaces()
        .WithScopedLifetime());

    // Instead of using Scrutor's Scan, we'll manually register all ICrudEntityService implementations
    //RegisterCrudEntityServices(builder.Services);


    // Custom services
    //services.AddScoped<IAccountService, AccountService>();
    services.AddScoped<IJwtUtils, JwtUtils>();
    services.AddScoped<EmailService>();
    services.AddHttpContextAccessor();
    services.AddScoped<IHttpUserContext, HttpContextUser>();
    services.AddScoped(typeof(UnitOfWork<>));

    // CORS
    services.AddCors(options =>
    {
        options.AddPolicy("Angular", policy =>
        {
            var origins = builder.Environment.IsDevelopment()
                ? new[]
                {
                    "https://localhost:7012", "http://localhost:7012",
                    "https://localhost:4200", "http://localhost:4200",
                    "https://localhost:2000", "http://localhost:2000"
                }
                : new[]
                {
                    "http://test-ui.azi.af","http://test-ui.azi.af:1200", "https://test-ui.azi.af",
                    "http://test.azi.af","http://test.azi.af:120", "https://test.azi.af",

                    "https://192.168.200.240:4200", "http://192.168.200.240:4200",
                    "https://2.180.24.39:4300", "http://2.180.24.39:4300",
                };

            policy.WithOrigins(origins)
                  .AllowAnyMethod()
                  .AllowAnyHeader()
                  .AllowCredentials();
        });
    });

    // SignalR
    services.AddSignalR(hubOptions =>
    {
        hubOptions.EnableDetailedErrors = true;
        hubOptions.KeepAliveInterval = TimeSpan.FromMinutes(1);
    });

    // Database
    var connectionString = configuration.GetConnectionString("dbContext");
    services.AddDbContext<dbContext>(options =>
    {
        options.UseSqlServer(connectionString);
        options.EnableSensitiveDataLogging(); // ????? ?????????? ?????
        options.LogTo(Console.WriteLine); // ??? ????????
    });
    // Response compression
    services.AddResponseCompression(options =>
    {
        options.EnableForHttps = true;
        options.Providers.Add<BrotliCompressionProvider>();
        options.Providers.Add<GzipCompressionProvider>();
    });

    // Swagger
    services.AddEndpointsApiExplorer();
    services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "School API", Version = "v1" });

        // Add JWT support in Swagger
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // HTTP Client
    services.AddHttpClient();
}

void ConfigureMiddleware(WebApplication app)
{
    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles();
    app.UseRouting();

    app.UseCors("Angular");

    app.UseResponseCompression();
    app.UseAuthentication();
    app.UseAuthorization();

    app.UseMiddleware<JwtMiddleware>();
}

void ConfigureEndpoints(WebApplication app)
{
    app.MapControllers();

    app.MapHub<BroadcastHub>("/info/notify", options =>
    {
        options.Transports = HttpTransportType.WebSockets | HttpTransportType.LongPolling;
    });

    // Health check endpoint
    app.MapGet("/health", () => Results.Ok(new { Status = "Healthy" }));
}

// Add this method to your configuration
void RegisterCrudEntityServices(IServiceCollection services)
{
    services.AddScoped<ICrudEntityService<User>, CrudEntityService<User>>();
    services.AddScoped<ICrudEntityService<UserRole>, CrudEntityService<UserRole>>();
    services.AddScoped<ICrudEntityService<AccessKey>, CrudEntityService<AccessKey>>();
    services.AddScoped<ICrudEntityService<AccessKeyRoleUser>, CrudEntityService<AccessKeyRoleUser>>();
    services.AddScoped<ICrudEntityService<AccessKeyBranch>, CrudEntityService<AccessKeyBranch>>();
    services.AddScoped<ICrudEntityService<RefreshToken>, CrudEntityService<RefreshToken>>();
    services.AddScoped<ICrudEntityService<LogRecord>, CrudEntityService<LogRecord>>();
    services.AddScoped<ICrudEntityService<CountryProvinceCity>, CrudEntityService<CountryProvinceCity>>();
    services.AddScoped<ICrudEntityService<Branch>, CrudEntityService<Branch>>();
    services.AddScoped<ICrudEntityService<BranchUser>, CrudEntityService<BranchUser>>();
}

//using SchoolApi.dbModels.application;
//using Microsoft.EntityFrameworkCore;
//using SchoolApi.dbModels.domain.Website;
//using SchoolApi.dbModels.persistence;
//using SchoolApi.dbModels.persistence.dataService;
//using SchoolApi.dbModels.persistence.repository;
//using SchoolApi.dbModels.domain;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.IdentityModel.Tokens;
//using System.Text;
//using SchoolApi.dbModels.domain.settingInfo;
//using SchoolApi.dbModels.domain.msp;
//using System.Text.Json.Serialization;
//using SchoolApi.Helper.Middleware;
//using SchoolApi.Helper.AttributeFilter;
//using SchoolApi.DbModels.Application.Services;
//using SchoolApi.DbModels.Persistence.DataService.Services;
//using Microsoft.AspNetCore.Http.Connections;
//using SchoolApi.dbModels.domain.sms_token;
//using SchoolApi.signalR.Models;
//using SchoolApi.Helper.Services;
//using SchoolApi.dtoModel;



//var builder = WebApplication.CreateBuilder(args);
//builder.Services.AddScoped<EmailService>();
//builder.Services
//    .AddAuthentication(options =>
//    {
//        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
//    })
//    .AddJwtBearer(o =>
//    {
//        o.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidIssuer = builder.Configuration["Jwt:Issuer"],
//            ValidAudience = builder.Configuration["Jwt:Audience"],
//            IssuerSigningKey = new SymmetricSecurityKey(
//                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "")
//            ),
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = false,
//            ValidateIssuerSigningKey = true,
//            ClockSkew = TimeSpan.Zero
//        };
//    });
//builder.Services.AddAuthorization();

//builder.Services
//    .AddControllers()
//    .AddJsonOptions(options =>
//    {
//        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
//    });

////builder.Services.AddControllersWithViews();
//builder.Services
//    .AddControllers()
//    .AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

//builder.Services.AddScoped<ICrudEntityService<User>, CrudEntityService<User>>();
//builder.Services.AddScoped<ICrudEntityService<UserRole>, CrudEntityService<UserRole>>();
//builder.Services.AddScoped<ICrudEntityService<AccessKey>, CrudEntityService<AccessKey>>();
//builder.Services.AddScoped<
//    ICrudEntityService<AccessKeyRoleUser>,
//    CrudEntityService<AccessKeyRoleUser>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<AccessKeyBranch>,
//    CrudEntityService<AccessKeyBranch>
//>();
//builder.Services.AddScoped<ICrudEntityService<RefreshToken>, CrudEntityService<RefreshToken>>();
//builder.Services.AddScoped<ICrudEntityService<LogRecord>, CrudEntityService<LogRecord>>();
//builder.Services.AddScoped<ICrudEntityService<ContactUs>, CrudEntityService<ContactUs>>();
//builder.Services.AddScoped<ICrudEntityService<AboutUs>, CrudEntityService<AboutUs>>();
//builder.Services.AddScoped<
//    ICrudEntityService<CountryProvinceCity>,
//    CrudEntityService<CountryProvinceCity>
//>();

//builder.Services.AddScoped<ICrudEntityService<Branch>, CrudEntityService<Branch>>();
//builder.Services.AddScoped<ICrudEntityService<BranchUser>, CrudEntityService<BranchUser>>();
//builder.Services.AddScoped<ICrudEntityService<Account>, CrudEntityService<Account>>();
//builder.Services.AddScoped<ICrudEntityService<AccountNoSeq>, CrudEntityService<AccountNoSeq>>();
//builder.Services.AddScoped<ICrudEntityService<Customer>, CrudEntityService<Customer>>();
//builder.Services.AddScoped<ICrudEntityService<License>, CrudEntityService<License>>();
//builder.Services.AddScoped<ICrudEntityService<Currency>, CrudEntityService<Currency>>();
//builder.Services.AddScoped<ICrudEntityService<CurrencyPair>, CrudEntityService<CurrencyPair>>();
//builder.Services.AddScoped<
//    ICrudEntityService<CurrencyBuySell>,
//    CrudEntityService<CurrencyBuySell>
//>();
//builder.Services.AddScoped<ICrudEntityService<TransferCash>, CrudEntityService<TransferCash>>();
//builder.Services.AddScoped<
//    ICrudEntityService<TransferCashProcess>,
//    CrudEntityService<TransferCashProcess>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<TransferCashConfirmFinger>,
//    CrudEntityService<TransferCashConfirmFinger>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<TransferCashSuspicious>,
//    CrudEntityService<TransferCashSuspicious>
//>();
//builder.Services.AddScoped<ICrudEntityService<TransferCashsuspiciousProcess>, CrudEntityService<TransferCashsuspiciousProcess>>();
//builder.Services.AddScoped<
//    ICrudEntityService<AttachmentFile>,
//    CrudEntityService<AttachmentFile>
//>();
//builder.Services.AddScoped<ICrudEntityService<WorkSite>, CrudEntityService<WorkSite>>();
//builder.Services.AddScoped<ICrudEntityService<WorkLicense>, CrudEntityService<WorkLicense>>();

//builder.Services.AddScoped<
//    ICrudEntityService<FinanceYear>,
//    CrudEntityService<FinanceYear>>();
//builder.Services.AddScoped<
//    ICrudEntityService<FinanceMaster>,
//    CrudEntityService<FinanceMaster>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<FinanceMasterType>,
//    CrudEntityService<FinanceMasterType>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<FinanceAmount>,
//    CrudEntityService<FinanceAmount>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<FinanceAmountProcess>,
//    CrudEntityService<FinanceAmountProcess>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<FinanceAmountPartialPayment>,
//    CrudEntityService<FinanceAmountPartialPayment>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<FinanceAmountPartialPaymentDetail>,
//    CrudEntityService<FinanceAmountPartialPaymentDetail>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<FinanceClearingBranch>,
//    CrudEntityService<FinanceClearingBranch>
//>();
//builder.Services.AddScoped<
//    ICrudEntityService<AccountingCode>,
//    CrudEntityService<AccountingCode>
//>();
//builder.Services.AddScoped<ICrudEntityService<ShiftInfo>, CrudEntityService<ShiftInfo>>();
//builder.Services.AddScoped<ICrudEntityService<ShiftInfoReport>, CrudEntityService<ShiftInfoReport>>();
//builder.Services.AddScoped<ICrudEntityService<ChartOrgan>, CrudEntityService<ChartOrgan>>();
//builder.Services.AddScoped<ICrudEntityService<Shareholder>, CrudEntityService<Shareholder>>();

//builder.Services.AddScoped<ICrudEntityService<SmsToken>, CrudEntityService<SmsToken>>();
//builder.Services.AddScoped<ICrudEntityService<SmsLog>, CrudEntityService<SmsLog>>();
//builder.Services.AddScoped<ICrudEntityService<AccountJob>, CrudEntityService<AccountJob>>();

//builder.Services.AddScoped<IAccountService, AccountService>();

//builder.Services.AddScoped<IJwtUtils, JwtUtils>();

//builder.Services.AddHttpContextAccessor();
//builder.Services.AddScoped<IHttpUserContext, HttpContextUser>();

//builder.Services.AddScoped(typeof(UnitOfWork<>));

//builder.Services.AddCors(options =>
//{
//    options.AddPolicy(
//        name: "Angular",
//        builder =>
//        {
//            builder
//                .WithOrigins(
//                    "https://localhost:7012",
//                    "https://localhost:4200",
//                    "http://localhost:7012",
//                    "http://localhost:4200",
//                    "http://localhost:2000",
//                    "https://localhost:2000",

//                    "http://test-ui.azi.af",
//                    "https://test-ui.azi.af",
//                    "http://test.azi.af",
//                    "https://test.azi.af"
//                )
//                .AllowAnyMethod()
//                .AllowAnyHeader()
//                .AllowCredentials();
//        }
//    );
//});

//builder.Services.AddSignalR(hubOptions =>
//{
//    hubOptions.EnableDetailedErrors = true;
//    hubOptions.KeepAliveInterval = TimeSpan.FromMinutes(1);
//});

//var connectionString = builder.Configuration.GetConnectionString("dbContext");
//builder.Services.AddDbContext<dbContext>(options => options.UseSqlServer(connectionString));
//builder.Services.AddResponseCompression(options =>
//{
//    options.EnableForHttps = true;
//});
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
//builder.Services.AddControllers();
//builder.Services.AddHttpClient();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    //app.UseHsts();
//}else{
//    app.UseSwagger();
//    app.UseSwaggerUI();
//    //app.UseHsts();
//}

////app.UseHttpsRedirection();
//app.UseHttpsRedirection();
//app.UseStaticFiles();
//app.UseRouting();
//app.UseAuthentication();
//app.UseAuthorization();
//app.UseMiddleware<JwtMiddleware>();

//app.UseCors("Angular");

//app.UseAuthorization();
//app.MapControllers();

//app.MapHub<BroadcastHub>(
//    "/info/notify",
//    options =>
//    {
//        options.Transports = HttpTransportType.WebSockets | HttpTransportType.LongPolling;
//    }
//);
//app.Run();
