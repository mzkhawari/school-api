using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.domain;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.schools;
using SchoolApi.dbModels.infrustructure.extentions;

namespace SchoolApi.settingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentClassInfoController : BaseApiController<StudentClassInfo>
    {
        private readonly IMemoryCache _cache;
        private IWebHostEnvironment iwebHostEnvironment;
        public StudentClassInfoController(
            IWebHostEnvironment iwebHost,
            ICrudEntityService<StudentClassInfo> tempService,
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


        [HttpPost]
        [Route("PostValue"), ActionName("PostValue")]
        public virtual ActionResult<bool> PostValue([FromBody] StudentClassInfo model)
        {
            try
            {
                var result = base.GetIncludeFilterOrderInclude(d => d.StudentId == model.StudentId && d.ClassInfoId == model.ClassInfoId, null, "").FirstOrDefault();
                if (result ==null)
                {
                    base.Post(model);
                }
                return Ok(true);
            }
            catch (Exception ex)
            {
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }




        [HttpGet]
        [Route("GetInclude/{classInfoId}"), ActionName("GetInclude")]
        public ActionResult GetInclude(int classInfoId)
        {
            var result = base.GetIncludeFilterOrderInclude(d => d.ClassInfoId == classInfoId, null, "Student").Select(s => new
            {
                s.Id,
                Code =s.Student?.ApplicantCode,
                s.Student?.FullName,
                s.Student?.PicAvatarThumb,
                s.Student?.NationalCode,
                s.Student?.FatherName,
                //PeriodTitle = s.ClassInfo?.Title,
            }).ToList();
            return Ok(result);
        }


    }
}
