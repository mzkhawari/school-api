using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.OfficeInfo;

namespace SchoolApi.PersonController
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserTypeUserController : BaseApiController<UserTypeUser>
    {
        public UserTypeUserController(ICrudEntityService<UserTypeUser> tempService,  ICrudEntityService<BranchUser> branchUserRecordService, ICrudEntityService<User> userService, ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchUserRecordService, userService, logServiceService, httpContextAccessor, cache)
        {
        }

        [HttpGet]
        [Route("GetInclude/{userId}"), ActionName("GetInclude")]
        public ActionResult GetInclude(int userId)
        {
            var result = base.GetIncludeFilterOrderInclude(d=>d.UserId == userId, null, "UserType,User").Select(s => new
            {
                s.Id,
                UserTypeTitle = s.UserType?.Title,
                UserFullName = s.User?.FullName
            }).ToList();
            return Ok(result);
        }
    }
}