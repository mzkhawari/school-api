using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.dbModels.infrustructure.extentions;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.domain;
using System.Transactions;
using SchoolApi.dtoModel;
using SchoolApi.Utility;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.infrustructure.extentions;
using SchoolApi.dbModels.domain.schools;
using Azure;
using System.Buffers;
using System.Drawing;

namespace SchoolApi.settingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class ApplicantController : BaseApiController<Applicant>
    {

        private readonly IMemoryCache _cache;

        private IWebHostEnvironment iwebHostEnvironment;
        public ApplicantController(
            IWebHostEnvironment iwebHost,
            ICrudEntityService<Applicant> tempService,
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

            if(searchValue=="0"){
                searchValue ="";
            }

            var result = base.GetIncludeFilterOrderInclude(
                null, 
                o=>o.OrderByDescending(oo=>oo.Id),
                "")
                .Where(w => 
                        (
                            string.IsNullOrEmpty(searchValue) || (
                            w.FirstName.Contains(searchValue) || 
                            w.LastName.Contains(searchValue) || 
                            w.FullName.Contains(searchValue) || 
                            w.FatherName.Contains(searchValue) || 
                            w.CellPhone.Contains(searchValue) || 
                            w.CellPhoneEitaa.Contains(searchValue) || 
                            w.ApplicantCode.ToString().Contains(searchValue) || 
                            w.BrithDate.Contains(searchValue)) 
                ));
                 if(page<1){
                    page =1;
                }

                var dataPage = result.Skip(size * (page-1)).Take(size).ToList();
                var model = new {
                    Count = result.Count(), 
                    data = dataPage, 
                };

            return Ok(model);
        }


        [HttpGet]
        [Route("getStudentInfo/{id}"), ActionName("getStudentInfo")]
        public ActionResult getStudentInfo(int id)
        {
            var result = base.GetIncludeFilterOrderInclude(d => d.ApplicantCode == id,
                null,
                "").FirstOrDefault();
            return Ok(result);
        }
    }
}
