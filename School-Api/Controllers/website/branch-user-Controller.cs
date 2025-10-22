
using System.Transactions;
using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.Helper.AttributeFilter;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace SchoolApi.Controllers.website
{
    [ApiController]
    [Route("api/[controller]")]
    public class BranchUserController : BaseApiController<BranchUser>
    {
        private IWebHostEnvironment iwebHostEnvironment;
        public BranchUserController(IWebHostEnvironment iwebHost, ICrudEntityService<BranchUser> tempService, ICrudEntityService<BranchUser> branchUserRecordService, ICrudEntityService<User> userService, ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchUserRecordService, userService, logServiceService, httpContextAccessor, cache)
        {
            iwebHostEnvironment = iwebHost;
        }

        [HttpGet]
        [Route("GetInclude/{id}"), ActionName("GetInclude")]
        public ActionResult GetInclude(int id)
        {
            var result = GetIncludeFilterOrderInclude(d => d.BranchId == id, null, "User,Branch,Branch.User").ToList();
            return Ok(result);
        }


        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        public ActionResult GetSelectOptions([FromServices] ICrudEntityService<User> userService, [FromServices] ICrudEntityService<BranchUser> branchUserService)
        {
            var userIds = branchUserService.Get(d => d.IsActive, null, "").Select(s => s.UserId).ToList();
            var users = userService.Get(d => d.IsActive && !userIds.Contains(d.Id), null, "").ToList();
            var result = new
            {
                Users = users,
            };
            return Ok(result);
        }



    }
}