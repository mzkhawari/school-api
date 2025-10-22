
using System.Drawing;
using System.Security.Cryptography;
using SchoolApi.Controllers;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.dbModels.infrustructure.extentions;
using SchoolApi.dbModels.infrustructure.helpers;
using SchoolApi.Helper.AttributeFilter;
using SchoolApi.Helper.Services;
using SchoolApi.Helper.Utility;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.OfficeInfo;

namespace SchoolApi.PersonController
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : BaseApiController<User>
    {
        private IWebHostEnvironment iwebHostEnvironment;
        private readonly EmailService _emailService;
        private readonly ICrudEntityService<UserRole> UserRoleService;
        public UserController(EmailService emailService,IWebHostEnvironment iwebHost, ICrudEntityService<User> tempService, ICrudEntityService<UserRole> userRoleService,  ICrudEntityService<BranchUser> branchUserRecordService, ICrudEntityService<User> userService, ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchUserRecordService, userService, logServiceService, httpContextAccessor, cache)
        {
            this.UserRoleService = userRoleService;
            iwebHostEnvironment = iwebHost;
             _emailService = emailService;
        }


        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        public ActionResult GetSelectOptions(ICrudEntityService<Branch> branchService,
                                             ICrudEntityService<UserType> UserTypeService)
        {
            var resultUserRole = UserRoleService.Get(null, null, "").ToList();
            var branches = branchService.Get(d=>d.IsActive, null, "").ToList();
            var userTypes = UserTypeService.Get(d => d.IsActive, null, "").ToList();
            var model = new
            {
                UserRole = resultUserRole,
                Branch = branches,
                userType = userTypes,
            };
            return Ok(model);
        }


        [HttpGet]
        [Route("GetOptions"), ActionName("GetOptions")]
        public ActionResult GetOptions(ICrudEntityService<UserType> userTypeService)
        {
            var userTypes = userTypeService.Get(s=>s.IsActive, null, "").ToList();
            var model = new
            {
                userType = userTypes,
            };
            return Ok(model);
        }


        [HttpPost()]
        [Route("PostValue"), ActionName("PostValue")]
        public ActionResult<bool> PostValue([FromBody] User model)
        {
            model.RefreshTokenLifeTime = 1440;
            model.Password = EncryptingHelper.Encrypt(model.Password);
            return base.Post(model);
        }


        [HttpPut()]
        [Route("PutValue"), ActionName("PutValue")]
        public ActionResult<bool> PutValue([FromBody] User model)
        {
            model.Password = EncryptingHelper.Encrypt(model.Password);
            return base.Put(model);
        }

        [HttpGet]
        [Route("GetInclude"), ActionName("GetInclude")]
        public ActionResult GetInclude([FromServices]ICrudEntityService<BranchUser> branchUserService, ICrudEntityService<User> userService)
        {
            var userids = branchUserService.Get(d=>d.IsActive && d.BranchId== BranchInfoId, null,"").Select(s=>s.UserId).ToList();
            var result = base.GetIncludeFilterOrderInclude(null, o=>o.OrderByDescending(oo=>oo.Id), "UserRole").Where(w=> userids.Contains(w.Id) || IsSuperAdmin).ToList();
            return Ok(result);
        }

        [HttpPost]
        [Route("postUserAvatar"), ActionName("postUserAvatar")]
        public async Task<ActionResult<bool>> postUserAvatar([FromForm] User user)
        {
            var contentRoot = iwebHostEnvironment.ContentRootPath;
            var path = Path.Combine(contentRoot, "content", "user");
            var pathThumb = Path.Combine(contentRoot, "content", "user","thumb");

            var dataLoading = new Dictionary<string, Object>();
            var httpRequest = HttpContext.Request;

            if (user is null)
            {
                return BadRequest(user.ToJson());
            }

            #region  Insert Images
            if (user is not null)
            {
                var Counter = 0;
                var date = DateTime.Now;
                var filePath = "";
                var filePathThumb = "";

                foreach (var f in httpRequest.Form.Files)
                {
                    Counter++;
                    var formFile = f;
                    try
                    {
                        filePath = Path.Combine(path, $"File_{date.Year}{date.Month}{date.Day}{date.Hour}{date.Minute}{date.Second}{date.Millisecond}_{formFile.FileName}");
                        filePathThumb = Path.Combine(pathThumb, $"File_{date.Year}{date.Month}{date.Day}{date.Hour}{date.Minute}{date.Second}{date.Millisecond}_{formFile.FileName}");

                        using (var inputStream = new FileStream(filePath, FileMode.Create))
                        {
                            // read file to stream
                            await formFile.CopyToAsync(inputStream);
                            // stream to byte array
                            byte[] array = new byte[inputStream.Length];
                            inputStream.Seek(0, SeekOrigin.Begin);
                            inputStream.Read(array, 0, array.Length);
                            // get file name
                            string fName = formFile.FileName;
                            var img = System.Drawing.Image.FromStream(inputStream);  
                            var imgThumb = UtilityFunc.resizeImage(img, new Size(300,400));
                            imgThumb.Save(filePathThumb);
                        }
                        filePathThumb = $"/content/{filePathThumb.Split("content")[1]}";
                        user.PicUrlAvatar = filePathThumb;
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("key", ex.InnerExceptionHandle()?.Message ?? "");
                        var ee = BadRequest(ModelState);
                        return ee;
                    }
                }
                // if(user.BranchId==0){
                //     user.BranchId = null;
                // }
                if (user.Id == 0 )
                {
                    //var resulAccCodeCredit = treasuryCatService.Get(
                    //    d => d.ParentId == (int)FinanceAmountAccCodeEnum.AccountUser, null, "")?.LastOrDefault();

                    //if (resulAccCodeCredit is null)
                    //{
                    //    user.AccCodeId = ((int)FinanceAmountAccCodeEnum.AccountUser + 1);
                    //}
                    //else
                    //{
                    //    user.AccCodeId = (resulAccCodeCredit.Id + 1);
                    //}

                    //var modelList = new AccountingCode
                    //{
                    //    Title = $"کارمند: {user.FullName}",
                    //    Code = (int)user.AccCodeId,
                    //    Description =
                    //            $"کد حسابداری برای دریافت و پرداخت قرضه ها به کارمندان با مشخصات زیر ایجاد شد {user.FullName}",
                    //    isAdd = true,
                    //    Type="Cash",
                    //    ParentId = (int)FinanceAmountAccCodeEnum.AccountUser,
                    //};
                    //treasuryCatService.CreateEntity(modelList);
                }


                if (user.Id > 0)
                {                    
                    base.Put(user);                    
                }
                else
                {
                    user.Password = EncryptingHelper.Encrypt(user.Password);
                    base.Post(user);
                }
            }
            #endregion

            return Ok(true);
        }

        [HttpGet]
        [Route("resetPassword/{id}"),ActionName("resetPassword")]
        public async Task<IActionResult> ResetPassword(int id,[FromServices] ICrudEntityService<User> userService)
        {
           
            var user =  userService.Get(d => d.Id == id, null, "").FirstOrDefault();

            if (user == null)
            {
                return NotFound("User not found.");
            }
            var newPassword = GenerateRandomPassword();

            user.Password = EncryptingHelper.Encrypt(newPassword); 

            userService.UpdateEntity(user);        

            await _emailService.SendPasswordResetEmailAsync(user.UserName,user.Email, newPassword);

            return Ok(true);
        }

        private string GenerateRandomPassword()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }
        public class PasswordResetRequest
        {
            public int userId { get; set; }
        }
    }
}