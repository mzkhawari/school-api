using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.domain;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.settingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassTimeController : BaseApiController<ClassTime>
    {

        private readonly IMemoryCache _cache;

        private IWebHostEnvironment iwebHostEnvironment;
        public ClassTimeController(
            IWebHostEnvironment iwebHost,
            ICrudEntityService<ClassTime> tempService,
            ICrudEntityService<BranchUser> branchUserRecordService,
            ICrudEntityService<User> userService,
            ICrudEntityService<LogRecord> logServiceService,
            IHttpContextAccessor httpContextAccessor, IMemoryCache cache
        )
            : base(
                tempService,
                branchUserRecordService,
                userService,
                logServiceService,
                httpContextAccessor,
                cache
            )
        {
            this.iwebHostEnvironment = iwebHost;
            _cache = cache;
        }

        [HttpGet]
        [Route("GetInclude/{classInfoId}"), ActionName("GetInclude")]
        public ActionResult GetInclude(int classInfoId)
        {
            var result = base.GetIncludeFilterOrderInclude(d=>d.ClassInfoId == classInfoId, null, "ClassInfo,User").Select(s=> new
            {
                s.Id,
                s.Title,
                s.Description,
                s.IsActive,
                s.ClassInfoId,
                s.UserId,
                PeriodTitle = s.ClassInfo?.Title,
                UserFullName = s.User?.FullName
            }).ToList();
            return Ok(result);
        }


        [HttpGet]
        [Route("GetIncludeByPaging/{size}/{page}/{status}/{searchValue}/{time}"), ActionName("GetIncludeByPaging")]
        public ActionResult GetIncludeByPaging(int size, int page, EntranceStatus status, string searchValue, double time)
        {

            if (searchValue == "0")
            {
                searchValue = "";
            }

            var result = base.GetIncludeFilterOrderInclude(null, null, "ClassInfo,User").Select(s => new
            {
                s.Id,
                s.Title,
                Description = s.Description?? "Description",
                s.IsActive,
                s.ClassInfoId,
                s.UserId,
                ClassInfoTitle = s.ClassInfo?.Title,
                UserFullName = s.User?.FullName
            }).Where(w =>
                        (
                            string.IsNullOrEmpty(searchValue) || (
                            w.Title.Contains(searchValue) ||
                            w.Description.Contains(searchValue) ||                            
                            w.ClassInfoTitle.Contains(searchValue) ||
                            w.UserFullName.Contains(searchValue))
                ));
            if (page < 1)
            {
                page = 1;
            }

            var dataPage = result.Skip(size * (page - 1)).Take(size).ToList();
            var model = new
            {
                Count = result.Count(),
                data = dataPage,
            };

            return Ok(model);
        }


        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        public ActionResult GetSelectOptions(   [FromServices]ICrudEntityService<Period> periodService,
                                                [FromServices] ICrudEntityService<User> userService)
        {
            var model = new
            {
                user = userService.Get(d=>d.IsActive ,null, "" ).ToList()
            };

            return Ok(model);
        }




    }
}
