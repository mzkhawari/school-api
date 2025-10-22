using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using Microsoft.AspNetCore.Mvc;
using SchoolApi.dbModels.domain;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.schools;
using System.Drawing;
using SchoolApi.Helper.Utility;

namespace SchoolApi.settingController
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : BaseApiController<Student>
    {

        private readonly IMemoryCache _cache;

        private IWebHostEnvironment iwebHostEnvironment;
        public StudentController(
            IWebHostEnvironment iwebHost,
            ICrudEntityService<Student> tempService,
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



        [HttpPost]
        [Route("postStudentAvatar"), ActionName("postStudentAvatar")]
        public async Task<ActionResult<bool>> PostStudentAvatar([FromForm] Student student)
        {
            var contentRoot = iwebHostEnvironment.ContentRootPath;
            var path = Path.Combine(contentRoot, "content", "student");
            var pathThumb = Path.Combine(contentRoot, "content", "student", "thumb");

            var httpRequest = HttpContext.Request;

            if (student is null)
            {
                return BadRequest("مدل دانش‌آموز معتبر نیست");
            }

            #region Insert Image
            if (student != null)
            {
                var date = DateTime.Now;
                var filePath = "";
                var filePathThumb = "";

                foreach (var f in httpRequest.Form.Files)
                {
                    var formFile = f;
                    try
                    {
                        // مسیر ذخیره فایل اصلی
                        filePath = Path.Combine(
                            path,
                            $"File_{date:yyyyMMddHHmmssfff}_{formFile.FileName}"
                        );

                        // مسیر ذخیره فایل کوچک (thumbnail)
                        filePathThumb = Path.Combine(
                            pathThumb,
                            $"File_{date:yyyyMMddHHmmssfff}_{formFile.FileName}"
                        );

                        // ذخیره تصویر
                        using (var inputStream = new FileStream(filePath, FileMode.Create))
                        {
                            await formFile.CopyToAsync(inputStream);
                            inputStream.Seek(0, SeekOrigin.Begin);

                            var img = System.Drawing.Image.FromStream(inputStream);
                            var imgThumb = UtilityFunc.resizeImage(img, new Size(300, 400));
                            imgThumb.Save(filePathThumb);
                        }

                        // مسیر نسبی برای ذخیره در دیتابیس
                        filePathThumb = $"/content/{filePathThumb.Split("content")[1]}";
                        student.PicAvatarThumb = filePathThumb;
                        filePath = $"/content/{filePath.Split("content")[1]}";
                        student.PicAvatar = filePath;
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("file", ex.InnerException?.Message ?? ex.Message);
                        return BadRequest(ModelState);
                    }
                }

                // درج یا ویرایش دانش‌آموز
                if (student.Id > 0)
                {
                    student.UserId = student.UserId == 0 ? null : student.UserId;
                    base.Put(student);
                }
                else
                {
                    student.UserId = student.UserId == 0 ? null : student.UserId;
                    base.Post(student);
                }
            }
            #endregion

            return Ok(true);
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
