using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.domain;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.schools;
using SchoolApi.dbModels.infrustructure.extentions;
using SchoolApi.dbModels.persistence.dataService;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;

namespace SchoolApi.settingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeriodDayController : BaseApiController<PeriodDay>
    {

        private readonly IMemoryCache _cache;

        private IWebHostEnvironment iwebHostEnvironment;
        public PeriodDayController(
            IWebHostEnvironment iwebHost,
            ICrudEntityService<PeriodDay> tempService,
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
        public virtual ActionResult<bool> PostValue([FromBody] PeriodDayDto model)
        {
            try
            {
                var hourFroms = model?.HourFrom?.Split(':') ?? ["00", "00"];
                var hourTos = model?.HourTo?.Split(':')?? ["00","00"];

                var dataModel = new PeriodDay
                {
                    Id = 0,
                    Title = model.Title,
                    DateOfClass = model.DateOfClass,                    
                    HourFrom = TimeSpan.FromHours(Convert.ToInt32(hourFroms[0])) + TimeSpan.FromMinutes(Convert.ToInt32(hourFroms[1])),
                    HourTo = TimeSpan.FromHours(Convert.ToInt32(hourTos[0])) + TimeSpan.FromMinutes(Convert.ToInt32(hourTos[1])),
                    PeriodId = model.PeriodId,
                };
                base.Post(dataModel);
                return Ok(true);
            }
            catch (Exception ex)
            {        
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPut]
        [Route("putValue"), ActionName("putValue")]
        public virtual ActionResult<bool> putValue([FromBody] PeriodDayDto model)
        {
            try
            {
                var hourFroms = model?.HourFrom?.Split(':') ?? ["00", "00"];
                var hourTos = model?.HourTo?.Split(':') ?? ["00", "00"];

                var modelDB = base.GetIncludeFilterOrderInclude(d => d.Id == model.Id, null, "").FirstOrDefault();
                modelDB.Title = model.Title;
                modelDB.DateOfClass = model.DateOfClass;
                modelDB.HourFrom = TimeSpan.FromHours(Convert.ToInt32(hourFroms[0])) + TimeSpan.FromMinutes(Convert.ToInt32(hourFroms[1]));
                modelDB.HourTo = TimeSpan.FromHours(Convert.ToInt32(hourTos[0])) + TimeSpan.FromMinutes(Convert.ToInt32(hourTos[1]));

                base.Put(modelDB, false);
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
        [Route("GetInclude/{periodId}"), ActionName("GetInclude")]
        public ActionResult GetInclude(int periodId)
        {
            var result = base.GetIncludeFilterOrderInclude(d=>d.PeriodId == periodId, null, "Period").Select(s=> new
            {
                s.Id,
                s.Title,                                
                HourTo = $"{s.HourTo.Hours}:{s.HourTo.Minutes}",//.ToString("HH:mm"),
                HourFrom = $"{s.HourFrom.Hours}:{s.HourFrom.Minutes}",  //s.HourFrom.ToString("HH:mm"),
                s.PeriodId,
                s.DateOfClass,
                DateOfClassFa = s.DateOfClass.toPersianDate(),
                PeriodTitle = s.Period?.Title,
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

            var result = base.GetIncludeFilterOrderInclude(null, null, "Period").Select(s => new
            {
                s.Id,
                s.Title,
                s.PeriodId,
                s.DateOfClass,
                DateOfClassFa = s.DateOfClass.toPersianDate(),
                PeriodTitle = s.Period?.Title,
            }).Where(w =>
                        (
                            string.IsNullOrEmpty(searchValue) || (
                            w.Title.Contains(searchValue) ||
                            w.DateOfClassFa.Contains(searchValue) ||                            
                            w.PeriodTitle.Contains(searchValue))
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
