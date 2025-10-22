using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.Helper.AttributeFilter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace AntiDrugsApp.WebsiteController
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccessKeyController : BaseApiController<AccessKey>
    {
        private readonly ICrudEntityService<UserRole> UserRoleService;
        public AccessKeyController(ICrudEntityService<AccessKey> tempService, 
                                   ICrudEntityService<UserRole> userRoleService,  
                                   ICrudEntityService<BranchUser> branchRecordService, 
                                   ICrudEntityService<User> userService, 
                                   ICrudEntityService<LogRecord> logService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchRecordService, userService, logService, httpContextAccessor, cache)
        {
            this.UserRoleService = userRoleService;
        }


        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        [Authorize]
        public ActionResult GetSelectOptions()
        {
            var resultUserRole = UserRoleService.Get(null, null, "").ToList();
            var model = new
            {
                UserRole = resultUserRole,
                ProvinceId  = ( !IsSuperAdmin && BranchInfo!=null) ? BranchInfo?.ProvinceId : 0,
                UserRoleId = CurrentUser?.UserRoleId,
            };
            return Ok(model);
        }
    }
}