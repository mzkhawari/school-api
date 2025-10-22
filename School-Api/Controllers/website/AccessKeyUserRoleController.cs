using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.Helper.AttributeFilter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace SchoolApi.WebsiteController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccessKeyRoleUserController : BaseApiController<AccessKeyRoleUser>
    {
        public AccessKeyRoleUserController(ICrudEntityService<AccessKeyRoleUser> tempService,  ICrudEntityService<BranchUser> branchUserRecordService, ICrudEntityService<User> userService, ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchUserRecordService, userService, logServiceService, httpContextAccessor, cache)
        {
        }

        [HttpGet]
        [Route("GetInclude"), ActionName("GetInclude")]
        [Authorize]
        public ActionResult GetInclude()
        {            
            var result = base.GetIncludeFilterOrderInclude(d=>IsSuperAdmin || d.UserId == UserId || d.UserRoleId == CurrentUser.UserRoleId, null, "User,UserRole,AccessKey").ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetAccessByRoleId/{roleId}"), ActionName("GetAccessByRoleId")]
        [Authorize]
        public ActionResult GetAccessByRoleId(
                 [FromServices] ICrudEntityService<AccessKey> accessKeyService,
                 int roleId
             )
        {
            var result = base.GetIncludeFilterOrderInclude(
                d => d.UserRoleId == roleId,
                null,
                "AccessKey"
            )
                .ToList();
            var accessKeyIds = result.Select(s => s.AccessKeyId).ToList();
            var resultAccess = accessKeyService
                .Get(d => d.AccessKeyParentId != null, null, "")
                .Select(
                    s =>
                        new AccessKeyRoleUser
                        {
                            Id = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).Id
                                : 0,
                            AccessKeyId = s.Id,
                            AccessKey = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id)?.AccessKey
                                : s,
                            UserRoleId = roleId,
                            IsShow = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsShow
                                : false,
                            IsEdit = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsEdit
                                : false,
                            IsDelete = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsDelete
                                : false,
                            IsAdd = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsAdd
                                : false,
                        }
                )
                .ToList();
            //result.AddRange(resultNoAccess);
            return Ok(resultAccess);
        }

        [HttpGet]
        [Route("GetAccessByUserId/{id}"), ActionName("GetAccessByUserId")]
        [Authorize]
        public ActionResult GetAccessByUserId(
            [FromServices] ICrudEntityService<AccessKey> accessKeyService,
            int id
        )
        {
            var result = base.GetIncludeFilterOrderInclude(
                d => d.UserId == id,
                null,
                "AccessKey"
            )
                .ToList();
            var accessKeyIds = result.Select(s => s.AccessKeyId).ToList();
            var resultAccess = accessKeyService
                .Get(d => d.AccessKeyParentId != null, null, "")
                .Select(
                    s =>
                        new AccessKeyRoleUser
                        {
                            Id = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).Id
                                : 0,
                            AccessKeyId = s.Id,
                            AccessKey = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id)?.AccessKey
                                : s,
                            UserId = id,
                            IsShow = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsShow
                                : false,
                            IsEdit = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsEdit
                                : false,
                            IsDelete = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsDelete
                                : false,
                            IsAdd = accessKeyIds.Contains(s.Id)
                                ? result.FirstOrDefault(f => f.AccessKeyId == s.Id).IsAdd
                                : false,
                        }
                )
                .ToList();
            return Ok(resultAccess);
        }

        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        [Authorize]
        public ActionResult GetSelectOptions(
            [FromServices] ICrudEntityService<UserRole> userRoleService
        )
        {
            var resultUserRole = userRoleService.Get(d => d.IsActive, null, "").ToList();
            var model = new
            {
                UserRole = resultUserRole,
                ProvinceId = 0,// (!IsSuperAdmin && BranchInfo != null) ? BranchInfo?.ProvinceId : 0,
                UserRoleId = CurrentUser?.UserRoleId,
            };
            return Ok(model);
        }
    }
}