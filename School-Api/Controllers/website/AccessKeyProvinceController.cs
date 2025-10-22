using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.Helper.AttributeFilter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace AntiDrugsApp.WebsiteController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccessKeyProvinceController : BaseApiController<AccessKeyBranch>
    {
        public AccessKeyProvinceController(ICrudEntityService<AccessKeyBranch> tempService,  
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
            var result = base.GetIncludeFilterOrderInclude(d=>IsSuperAdmin || d.UserId == UserId || d.UserRoleId == CurrentUser.UserRoleId, null, "User,UserRole,Province").ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        [Authorize]
        public ActionResult GetSelectOptions([FromServices]ICrudEntityService<UserRole> userRoleService, 
                                             [FromServices]ICrudEntityService<CountryProvinceCity> provinceService,
                                             [FromServices] ICrudEntityService<AccessKeyBranch> acessProvinceService,
                                             [FromServices] ICrudEntityService<User> userService)
        {
            var provinceAccessIds = acessProvinceService
                .Get(d => d.UserRoleId == CurrentUser.UserRoleId || d.UserId == CurrentUser.Id, null, "")
                .Select(s => s.BranchId)
                .ToList();

            var resultUserRole = userRoleService.Get(d=>d.IsActive, null, "").ToList();
            var resultUser = userService.Get(d => d.IsActive, null, "").ToList();
            var resultProvinces = provinceService.Get(d=>   d.IsActive && 
                                                            d.Type == CountryProviceCityType.Provice &&
                                                            (IsSuperAdmin || provinceAccessIds.Contains(d.Id) || BranchInfo.ProvinceId == d.Id), o=> o.OrderBy(oo=>oo.Priority), "").ToList();
            var model = new
            {
                UserRole = resultUserRole,
                Province  = resultProvinces,
                User = resultUser,
                UserRoleId = CurrentUser?.UserRoleId,
            };
            return Ok(model);
        }

    }
}