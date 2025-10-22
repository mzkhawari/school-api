using System.Text.Json.Serialization;
using Ocelot.DependencyInjection;
using Ocelot.LoadBalancer.LoadBalancers;
using Ocelot.Responses;
using Ocelot.Values;
using Ocelot.Cache.CacheManager;
using Ocelot.Middleware;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.Never;
    });


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy(
        name: "Angular",
        builder =>
        {
            builder
                .WithOrigins(
                    "https://localhost:7012",
                    "https://localhost:4200",
                    "http://localhost:7012",
                    "http://localhost:4200",

                    "https://localhost:44413",
                    "http://localhost:44413",


                    "http://23.111.132.93:1201",
                    "http://23.111.132.93:1202",
                    "http://23.111.132.93:1203",
                    "https://23.111.132.93:443",

                    "http://23.111.132.93:4200",
                    "http://23.111.132.93:2000",
                    "http://23.111.132.93:2001",
                    "http://23.111.132.93:2002",
                    "http://23.111.132.93:2003",

                    "http://test-ui.azi.af:1200",
                    "https://test-ui.azi.af",
                    "http://test.azi.af:120",
                    "https://test.azi.af",

                    "http://testapi1.azi.af:1201",
                    "http://testapi2.azi.af:1202",
                    "http://testapi3.azi.af:1203",
                    "https://testapi1.azi.af",
                    "https://testapi2.azi.af",
                    "https://testapi3.azi.af",

                    "http://gat.azi.af:805",
                    "https://gat.azi.af",
                    "http://ui.azi.af:804",
                    "https://ui.azi.af",
                    "http://mis.azi.af:80",
                    "https://mis.azi.af",

                    "http://api1.azi.af:801",
                    "http://api2.azi.af:802",
                    "http://api3.azi.af:803",
                    "https://api1.azi.af",
                    "https://api2.azi.af",
                    "https://api3.azi.af"
                )
                .AllowAnyMethod()
                .AllowAnyHeader()
                .AllowCredentials();
        }
    );
});


builder.Configuration
    .AddJsonFile("ocelot.json")
    .AddJsonFile($"ocelot.{builder.Environment.EnvironmentName}.json", optional: false, reloadOnChange: true);

builder.Services.AddOcelot()
    .AddDelegatingHandler<RequestLogger>()
    .AddCacheManager(settings => settings.WithDictionaryHandle())    
    .AddCustomLoadBalancer((serviceProvider, downstreamRoute, serviceDiscoveryProvider) =>
    {
        return new CustomLoadBalancer(serviceDiscoveryProvider.GetAsync);
    });


builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 104857600; // Set to a higher value for the body
});


//builder.Services.AddAuthorization();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
else
{
    app.UseSwagger();
    app.UseSwaggerUI();
    //app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();


app.UseCors("Angular");
app.MapControllers();
app.UseOcelot().Wait();
app.Run();










public class RequestLogger : DelegatingHandler
{
    private readonly ILogger<RequestLogger> _logger;

    public RequestLogger(ILogger<RequestLogger> logger)
    {
        _logger = logger;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"Request [{request.Method}] - {request.RequestUri?.PathAndQuery} : {request.RequestUri?.Port}");
        return base.SendAsync(request, cancellationToken);
    }
}

public class CustomLoadBalancer : ILoadBalancer
{
    private readonly Func<Task<List<Service>>> _services;
    private readonly object _lock = new();
    private int _last;

    public CustomLoadBalancer(Func<Task<List<Service>>> services)
    {
        _services = services;
    }

    public async Task<Response<ServiceHostAndPort>> Lease(HttpContext httpContext)
    {
        var services = await _services();
        lock (_lock)
        {
            if (_last >= services.Count)
            {
                _last = 0;
            }

            var next = services[_last];
            _last++;
            return new OkResponse<ServiceHostAndPort>(next.HostAndPort);
        }
    }

    public void Release(ServiceHostAndPort hostAndPort) { }
}