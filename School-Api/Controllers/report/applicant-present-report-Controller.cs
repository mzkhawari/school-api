using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.domain;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.schools;
using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.dbModels.infrustructure.extentions;
using SchoolApi.dtoModel;

namespace SchoolApi.settingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicantPersentReportController : BaseApiController<StudentPresent>
    {
        private readonly IMemoryCache _cache;
        private IWebHostEnvironment iwebHostEnvironment;
        public ApplicantPersentReportController(
            IWebHostEnvironment iwebHost,
            ICrudEntityService<StudentPresent> tempService,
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
        [Route("studentCount"), ActionName("studentCount")]
        public ActionResult studentCount(ICrudEntityService<Student> applicantService)
        {
            var date = DateTime.Now;
            var studentCount = applicantService.Get(null, null, "").Count();
            var studnetPresentCount = base.GetIncludeFilterOrderInclude(null, null, "")
                                          .Where(w=>w.DateIn.ToShortDateString() == date.ToShortDateString())?.Count();

            var model = new
            {
                studentCount = studentCount,
                studnetPresentCount = studnetPresentCount,
                studnetAbsentCount = studentCount -studnetPresentCount,
                studnetAbsentAllowCount = 0,
            };

            return Ok(model);
        }

        [HttpGet]
        [Route("GetStudentPresentDiagram"), ActionName("GetStudentPresentDiagram")]
        public ActionResult GetStudentPresentDiagram(
           [FromServices] ICrudEntityService<Student> studentService,
           [FromServices] ICrudEntityService<StudentPresent> applicantPersentService
       )
        {

            var date = DateTime.Now;
            var dateFrom = date.AddDays(-7);
            var dateStart = dateFrom;
            var studentCount = studentService.Get(null, null, "").Count();
            var studnetPresentCount = applicantPersentService.Get(d => d.DateIn >= dateFrom && d.DateIn <= date, null, "");

            var modelDiagrams = new List<DiagramModel>();
            var tempPresent = 0;
            for (int i = 0; i < 7; i++)
            {
                    tempPresent = studnetPresentCount.Where(w => w.DateIn.ToShortDateString() == dateStart.AddDays(i).ToShortDateString()).Count();
                if( dateStart.AddDays(i).DayOfWeek == DayOfWeek.Sunday || 
                    dateStart.AddDays(i).DayOfWeek == DayOfWeek.Thursday ||
                    tempPresent >0)
                {
                    modelDiagrams.Add(new DiagramModel
                    {
                        Id = i+1,
                        Title = dateStart.AddDays(i).toPersianDate(),
                        All = studentCount,
                        Present = tempPresent,
                        Absent = studentCount - tempPresent,                   
                    });
                }
            };


            var series = new List<Series>();
            series.Add(new Series { valueField = "present", name = "حاضرین" });
            series.Add(new Series { valueField = "absent", name = "غایبین" });
            var dataDiagram = new
            {
                ArgumentField = "title",
                Series = series,
                Data = modelDiagrams,
            };
            return Ok(dataDiagram);
        }
    }
}
