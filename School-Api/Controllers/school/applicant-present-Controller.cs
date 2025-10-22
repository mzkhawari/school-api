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
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SchoolApi.settingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicantPersentController : BaseApiController<ApplicantPersent>
    {
        private readonly IMemoryCache _cache;
        private IWebHostEnvironment iwebHostEnvironment;
        public ApplicantPersentController(
            IWebHostEnvironment iwebHost,
            ICrudEntityService<ApplicantPersent> tempService,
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
        [Route("GetIncludeByPaging/{size}/{page}/{status}/{searchValue}/{time}"), ActionName("GetIncludeByPaging")]
        public ActionResult GetIncludeByPaging(int size, int page, EntranceStatus status, string searchValue, double time)
        {
            if (searchValue == "0")
            {
                searchValue = "";
            }
            var date = DateTime.Now.ToShortDateString();
            var result = base.GetIncludeFilterOrderInclude(
                null,
                o => o.OrderByDescending(oo => oo. DateIn),
                "Applicant").Select(s=>new
                {
                    s.Id,
                    DateIn = s.DateIn.toPersianDatetime(),
                    DateInEn = s.DateIn,
                    DateOut = s.DateOut.toPersianDatetime(),
                    ByMother = s.ByMother.ToText(),
                    ByFather = s.ByFather.ToText(),
                    ByOther = s.ByOther.ToText(),
                    s.Applicant?.FullName,
                    ApplicantCode = s.Applicant?.ApplicantCode.ToString()
                })
                .Where(w => w.DateInEn.ToShortDateString()==date &&(
                            string.IsNullOrEmpty(searchValue) || (
                            w.FullName.Contains(searchValue) ||
                            w.ApplicantCode.Contains(searchValue))));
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

        /// <summary>
        /// byPerson:0: none, 1: mother, 2: father , 3 : other
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("setStudentInOut/{id}/{byPerson}"), ActionName("setStudentInOut")]
        public ActionResult setStudentInOut(ICrudEntityService<Applicant> applicantService, int id, int byPerson)
        {
            var student = applicantService.Get(d => d.ApplicantCode == id, null, "").FirstOrDefault();
            if(student == null)
            {
                return Ok("آموزشیاری با این شماره کد وجود ندارد");
            }
            var date = DateTime.Now;
            var result = base.GetIncludeFilterOrderInclude(d => d.Applicant.ApplicantCode == id,
                null,
                "Applicant").Where(w=>w.DateIn.ToShortDateString() == date.ToShortDateString())?.FirstOrDefault();
            if (result == null)
            {
                var resultPost =base.PostApi(new ApplicantPersent
                { 
                    Id=0,
                    ApplicantId= student.Id,
                    DateIn = DateTime.Now,
                    ByMother = byPerson == 1 ? true : false,
                    ByFather = byPerson == 2 ? true : false,
                    ByOther =  byPerson == 3 ? true : false, 
                });
                return Ok("1");
            }
            else
            {
                var dateIn = result.DateIn.AddHours(1);
                if(dateIn < date)
                {
                    if(result.DateOut == null)
                    {
                        result.DateOut = DateTime.Now;
                        base.UpdateEntity(result);
                        return Ok("2");
                    }
                    else
                    {
                        return Ok("3");
                    }
                }
                else
                {
                    return Ok("4");
                }
            }
        }


        [HttpPost]
        [Route("PostValue"), ActionName("PostValue")]
        public ActionResult<bool> PostValue([FromServices]ICrudEntityService<ApplicantPersent> appService, ApplicantPersent model)
        {

            var result = base.GetIncludeFilterOrderInclude(d => d.ApplicantId == model.ApplicantId, null, "").FirstOrDefault();
            if(result == null)
            {
                return base.Post(model);
                //return result1;
            }
            return Ok(false);
        }


    }
}
