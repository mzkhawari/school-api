using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using SchoolApi.dbModels.domain;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dtoModel;
using SchoolApi.dbModels.infrustructure.helpers;
using SchoolApi.dbModels.infrustructure.extentions;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.Helper.AttributeFilter;
using Microsoft.Extensions.Caching.Memory;

namespace SchoolApi.Controllers.Website;

[ApiController]
[Route("api/[controller]")]
public class AuthController : BaseApiController<User>
{
    private readonly IConfiguration ConfigAppSetting;
    private string _config = "";
    private string _configIssuer = "";
    private readonly ICrudEntityService<User> UserService;
    private readonly ICrudEntityService<AccessKeyRoleUser> AccessKeyRoleUserService;
    private readonly ICrudEntityService<RefreshToken> RefreshTokenService;

    public AuthController(
        IConfiguration config,
        ICrudEntityService<User> userService,
        ICrudEntityService<AccessKeyRoleUser> accessKeyRoleUserService,
        ICrudEntityService<RefreshToken> refreshTokenService,
        ICrudEntityService<User> tempService,
        ICrudEntityService<BranchUser> branchUserRecordService,
        ICrudEntityService<LogRecord> logServiceService,
        IHttpContextAccessor httpContextAccessor, IMemoryCache cache
    )
        : base(
            tempService,
            branchUserRecordService,
            tempService,
            logServiceService,
            httpContextAccessor,
            cache
        )
    {
        this.AccessKeyRoleUserService = accessKeyRoleUserService;
        this.RefreshTokenService = refreshTokenService;
        this.UserService = userService;
        ConfigAppSetting = config;
        _config = ConfigAppSetting.GetValue<string>("Jwt:Key") ?? "";
        _configIssuer = ConfigAppSetting.GetValue<string>("Jwt:Issuer") ?? "";
    }

    [HttpGet]
    [Route("getUser"), ActionName("getUser")]
    public ActionResult getUser()
    {
        return Ok("ZaKi khawari");
    }

    protected string GenerateToken(User user, int financeYearId, int branchId)
    {
        // generate token that is valid for 7 days
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_config);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim("id", user.Id.ToString()) , new Claim("financeYearId", financeYearId.ToString()), new Claim("branchId", branchId.ToString()) }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature
            )
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    private User? AuthenticateUser(UserModel login)
    {
        var passsword = EncryptingHelper.Encrypt(login.Password);
        System.Linq.Expressions.Expression<Func<User, bool>> filter = (d) =>
            d.IsActive  && (d.UserName == login.UserName
                        && d.Password == passsword);
        var user = UserService.Get(filter, null, "UserRole")?.FirstOrDefault();
        return user;
    }

    //[AllowAnonymous]
    [HttpPost]
    [Route("login"), ActionName("login")]
    [AllowAnonymous]
    public ActionResult login(
        [FromServices] ICrudEntityService<BranchUser> branchUserService,
        [FromServices] ICrudEntityService<Branch> branchService,
        [FromServices] ICrudEntityService<FinanceYear> financeYearService,
        UserModel model
    )
    {
        try
        {
            var userData = AuthenticateUser(model);
            var cliemTicketToken = new ClaimsIdentity();

            if (userData is not null)
            {
                var branchInfo = branchService
                    .Get(d => d.IsActive && d.UserId == userData.Id, null, "")
                    .FirstOrDefault();
                if (branchInfo == null)
                {
                    branchInfo = branchUserService
                        .Get(d => d.IsActive && d.UserId == userData.Id, null, "Branch")
                        ?.FirstOrDefault()
                        ?.Branch;
                }
                var financeYearId = 0;
                var financeYear = financeYearService.Get(d => d.IsActive, null, "").LastOrDefault();
                if (financeYear != null)
                {
                    financeYearId = financeYear.Id;
                }
                else
                {
                    financeYearId = 1;
                }
                var modelResponse = new LoginResultModel() { CurrentUser = userData };
                var token = GenerateToken(userData, financeYearId, branchInfo.Id); // GenerateJSONWebToken(userData);// customToken.CreateToken(modelResponse, out cliemTicketToken);
                var refreshTokenId = Guid.NewGuid().ToString("n");
                var refreshModel = new RefreshToken
                {
                    Id = SercurityHelper.GetHash(refreshTokenId),
                    UserName = userData.UserName,
                    IsActive = true,
                    IsLogout = false,
                    IssuedTime = DateTime.Now,
                    ExpiredTime = DateTime.Now.AddMinutes(5 * 60), //  userData.RefreshTokenLifeTime),
                    UserId = modelResponse.CurrentUser.Id,
                    ProtectedTicket = "" // protectedTicket,// ,
                };
                RefreshTokenService.CreateEntity(refreshModel);
                var tokemModel = new TokenModel
                {
                    accessToken = token,
                    tokenType = "bearer",
                    expireIn = 0,
                    refreshToken = refreshModel.Id,
                    userName = refreshModel.UserName,
                    expireDate = refreshModel.ExpiredTime,
                    issuedDate = refreshModel.IssuedTime,
                };
                modelResponse.Token = tokemModel;
                if (model.IsRemember)
                {
                    var lifetimeRefreshToken = 60 * 24 * 7;
                    userData.RefreshTokenLifeTime = lifetimeRefreshToken;
                    Put(userData);
                }
                else
                {
                    var lifetimeRefreshToken = 60 * 3;
                    userData.RefreshTokenLifeTime = lifetimeRefreshToken;
                    Put(userData);
                }

                System.Linq.Expressions.Expression<Func<AccessKeyRoleUser, bool>> filterAccess = (
                    d
                ) => (d.UserId == userData.Id || d.UserRoleId == userData.UserRoleId) && d.AccessKey!=null && !string.IsNullOrEmpty(d.AccessKey.UrlRequest) ;
                var accessKeyPage = AccessKeyRoleUserService
                    .Get(filterAccess, null, "AccessKey").GroupBy(g=>g.AccessKeyId)
                    .Select(
                        s =>
                            new AccessItem
                            {
                                Id = s.Key,
                                UrlRequest = s.FirstOrDefault()?.AccessKey?.UrlRequest ,
                                Key = s.FirstOrDefault()?.AccessKey?.Key ?? "",
                                IsAdd =  s.Select(ss=>ss.IsAdd).Any(a=>a==true),
                                IsEdit = s.Select(ss=>ss.IsEdit).Any(a=>a==true), 
                                IsDelete = s.Select(ss=>ss.IsDelete).Any(a=>a==true),
                                IsShow = s.Select(ss=>ss.IsShow).Any(a=>a==true),
                            }
                    )
                    .ToList();
           
                modelResponse.AccessKey = accessKeyPage;
                modelResponse.BranchInfo = branchInfo;
                modelResponse.FinanceYearId = financeYearId;
                modelResponse.UserRoleTitle = userData?.UserRole?.Title;
                Response.Headers["Cashe-Control"] = "no-cache, no-store";
                return Ok(modelResponse);
            }
            else if (userData == null)
            {
                return Unauthorized(); //  response;
            }
            else
            {
                return NotFound();
            }
        }
        catch (Exception err)
        {
            ModelState.AddModelError("key", err.InnerExceptionHandle()?.Message ?? "");
            return BadRequest(ModelState);
        }
    }

    [HttpPost]
    [Route("logout"), ActionName("logout")]
    public bool logout( RefreshTokenModel model)
    {
        var cliemTicketToken = new ClaimsIdentity();
        System.Linq.Expressions.Expression<Func<RefreshToken, bool>> filter = (d) =>
            d.Id == model.refreshToken && d.IsActive && !d.IsLogout;
        var refreshTokenModel = RefreshTokenService.Get(filter, null, "User").FirstOrDefault();
        bool result = false;
        if (refreshTokenModel != null)
        {
            var refTokenModel = new RefreshToken
            {
                ExpiredTime = refreshTokenModel.ExpiredTime,
                UserId = refreshTokenModel.UserId,
                Id = refreshTokenModel.Id,
                IsActive = false,
                IsLogout = true,
                IssuedTime = refreshTokenModel.IssuedTime,
                ProtectedTicket = refreshTokenModel.ProtectedTicket,
                UserName = refreshTokenModel.UserName,
            };

            result = RefreshTokenService.UpdateEntity(refTokenModel);

            // LogEntranceExitService.CreateEntity(new LogEntranceExit
            // {
            //     LogDate = DateTime.Now,
            //     RoleName = refreshTokenModel.User?.UserRole?.Title,
            //     UserName = refreshTokenModel.UserName,
            //     LoginType = (int)EnumsHelper.LogEntranceExitType.LogOut,
            //     Email = refreshTokenModel.User.Email,
            //     UserId = refreshTokenModel.UserId,
            //     UserRoleId = refreshTokenModel.User?.UserRoleId,
            // });
        }
        return result;
    }

    [HttpPost]
    [Route("refreshToken"), ActionName("refreshToken")]
    public ActionResult refreshToken([FromServices] ICrudEntityService<BranchUser> branchUserService,
                        [FromServices] ICrudEntityService<Branch> branchService,
                        [FromServices] ICrudEntityService<FinanceYear> financeYearService, RefreshTokenModel model)
    {
        System.Linq.Expressions.Expression<Func<RefreshToken, bool>> filter = (d) =>
            d.Id == model.refreshToken && !d.IsLogout && d.IsActive;
        var refreshTokenModel = RefreshTokenService.Get(filter, null, "User").FirstOrDefault();
        var date = DateTime.Now;
        var userData = refreshTokenModel.User;
        var branchInfo = branchService
            .Get(d => d.IsActive && d.UserId == userData.Id, null, "")
            .FirstOrDefault();
        if (branchInfo == null)
        {
            branchInfo = branchUserService
                .Get(d => d.IsActive && d.UserId == userData.Id, null, "Branch")
                ?.FirstOrDefault()
                ?.Branch;
        }
        var financeYearId = 0;
        var financeYear = financeYearService.Get(d => d.IsActive, null, "").LastOrDefault();
        if (financeYear != null)
        {
            financeYearId = financeYear.Id;
        }
        else
        {
            financeYearId = 1;
        }
        if (refreshTokenModel != null)
        {
            var modelResponse = refreshTokenModel.User;
            var token = "";
            if (modelResponse is not null)
            {
                GenerateToken(modelResponse, financeYearId, BranchInfoId); //  GenerateJSONWebToken(modelResponse);
            }
            var tokemModel = new TokenModel
            {
                accessToken = token,
                tokenType = "bearer",
                expireIn = 0,
                refreshToken = refreshTokenModel.Id,
                userName = refreshTokenModel.UserName,
                expireDate = refreshTokenModel.ExpiredTime,
                issuedDate = refreshTokenModel.IssuedTime,
            };

            if (refreshTokenModel != null && refreshTokenModel.ExpiredTime < date)
            {
                var diffMinute = date.Subtract(refreshTokenModel.ExpiredTime).TotalMinutes;
                if (Math.Abs(diffMinute) < 5)
                {
                    tokemModel.expireDate = refreshTokenModel.ExpiredTime.AddMinutes(5 * 60);
                    return Ok(tokemModel);
                }
            }
            else
            {
                return Ok(tokemModel);
            }
            return Unauthorized(); // BadRequest("لطفا دوباره وارد شوید");
        }
        else
        {
            return Unauthorized();
        }
    }

    [Authorize]
    [HttpPost]
    [Route("ChangePassword"), ActionName("ChangePassword")]
    public ActionResult<bool> ChangePassword(ChangePassword model)
    {
        try
        {
            var passwordOld = EncryptingHelper.Encrypt(model.CurrentPassword ?? "");
            var currentUser = UserService
                .Get(d => d.Id == UserId && d.Password == passwordOld, null, "")
                ?.FirstOrDefault();

            if (currentUser != null)
            {
                currentUser.IsResetPassword = false;
                currentUser.Password = EncryptingHelper.Encrypt(model.NewPassword ?? "");
                var result = Put(currentUser);
                return true;
            }
            else if (currentUser == null)
            {
                return false;
            }
            else
            {
                return false;
            }
        }
        catch (Exception err)
        {
            return BadRequest(err);
        }
    }

    [Authorize]
    [HttpPost]
    [Route("ChangePasswordAdmin"), ActionName("ChangePasswordAdmin")]
    public ActionResult<bool> ChangePasswordAdmin(ChangePasswordAdmin model)
    {
        try
        {
            var currentUser = UserService
                .Get(d => d.Id == model.CurrentUserId, null, "")
                ?.FirstOrDefault();

            if (currentUser != null)
            {
                currentUser.IsResetPassword = true;
                currentUser.Password = EncryptingHelper.Encrypt(model.NewPassword ?? "");
                var result = Put(currentUser);
                return true;
            }
            else if (currentUser == null)
            {
                return false;
            }
            else
            {
                return false;
            }
        }
        catch (Exception err)
        {
            return BadRequest(err);
        }
    }
}
