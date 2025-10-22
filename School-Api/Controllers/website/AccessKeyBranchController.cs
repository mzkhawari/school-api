using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.Helper.AttributeFilter;
using SchoolApi.dbModels.domain.Website;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace AntiDrugsApp.WebsiteController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccessKeyBranchController : BaseApiController<AccessKeyBranch>
    {
        public AccessKeyBranchController(ICrudEntityService<AccessKeyBranch> tempService,  
                                           ICrudEntityService<BranchUser> branchRecordService, 
                                           ICrudEntityService<User> userService,
                                           ICrudEntityService<LogRecord> logRecordService,
                                           IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchRecordService, userService, logRecordService, httpContextAccessor, cache)
        {
        }

        [HttpGet]
        [Route("GetInclude"), ActionName("GetInclude")]
        [Authorize]
        public ActionResult GetInclude()
        {            
            var result = base.GetIncludeFilterOrderInclude(d=>IsSuperAdmin || d.UserId == UserId || d.UserRoleId == CurrentUser.UserRoleId, null, "User,UserRole,Branch").ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        [Authorize]
        public ActionResult GetSelectOptions([FromServices]ICrudEntityService<UserRole> userRoleService, 
                                             [FromServices]ICrudEntityService<Branch> branchService,
                                             [FromServices] ICrudEntityService<AccessKeyBranch> acessBranchService,
                                             [FromServices] ICrudEntityService<User> userService)
        {
            var provinceAccessIds = acessBranchService
                .Get(d => d.UserRoleId == CurrentUser.UserRoleId || d.UserId == CurrentUser.Id, null, "")
                .Select(s => s.BranchId)
                .ToList();

            var resultUserRole = userRoleService.Get(d=>d.IsActive, null, "").ToList();
            var resultUser = userService.Get(d => d.IsActive, null, "").ToList();
            var resultBranches = branchService.Get(d=>   d.IsActive && 
                                                            (IsSuperAdmin || provinceAccessIds.Contains(d.Id) || BranchInfoId == d.Id), null, "").ToList();
            var model = new
            {
                UserRole = resultUserRole,
                Branch  = resultBranches,
                User = resultUser,
                UserRoleId = CurrentUser?.UserRoleId,
            };
            return Ok(model);
        }

    }
}