using Microsoft.IdentityModel.Tokens;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.domain;
using SchoolApi.Controllers;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dtoModel;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.Helper.AttributeFilter;
using Microsoft.Extensions.Caching.Memory;

namespace CustClub.Api.Controllers.Website
{
    [Route("api/Login")]   
    [Authorize]
    public class LoginController : BaseApiController<User>
    {
        private string _config;
        private string _configIssuer;
        private ICrudEntityService<User> UserService;
        public LoginController(    ICrudEntityService<User> userService,
                                   ICrudEntityService<BranchUser> branchUserRecordService, ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(userService, branchUserRecordService, userService, logServiceService, httpContextAccessor, cache)
        {
            _config = "" ;// System.Configuration.ConfigurationManager.AppSettings["JwtKey"];// new System.Configuration.Configuration(Configuration);
            _configIssuer = "";// System.Configuration.ConfigurationManager.AppSettings["JwtIssuer"];
            UserService = userService;
        }


        [AllowAnonymous]
        [HttpPost]
        [Route("GetToken")]
        public ActionResult<string> GetToken([FromBody]UserModel login)
        {
            var user = AuthenticateUser(login);

            if (user != null)
            {
                return GenerateJSONWebToken(user);
            }
            return "";
        }

        private string GenerateJSONWebToken(User userInfo)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[] {
                new Claim("Id" , userInfo.Id.ToString()),
                new Claim("FullName", $"{userInfo.FirstName} { userInfo.LastName}"),
                new Claim("UserName" , userInfo.UserName ?? ""),
                new Claim("Email", userInfo.Email ?? ""),
                new Claim("UserPhoto", userInfo.PicUrlAvatar ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };


            var token = new JwtSecurityToken(_configIssuer,
              _configIssuer,
              claims,
              expires: DateTime.Now.AddMinutes(120),
              signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private User? AuthenticateUser(UserModel login)
        {
            var passsword = login.Password;
            System.Linq.Expressions.Expression<Func<User, bool>> filter = (d) => d.IsActive &&
                                                                                 (d.UserName == login.UserName &&
                                                                                 d.Password == passsword);
            var user = UserService.Get(filter, null, "")?.FirstOrDefault();
            return user;
        }
    }
}