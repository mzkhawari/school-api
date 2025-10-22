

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
    public class UserTypeController : BaseApiController<UserType>
    {
        public UserTypeController(ICrudEntityService<UserType> tempService,  ICrudEntityService<BranchUser> branchUserRecordService, ICrudEntityService<User> userService, ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchUserRecordService, userService, logServiceService, httpContextAccessor, cache)
        {

        }
    }
}