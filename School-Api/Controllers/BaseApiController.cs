using System.Linq.Expressions;
using System.Reflection;
using SchoolApi.dbModels.application;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;
using SchoolApi.dbModels.infrustructure.extentions;
using SchoolApi.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using SchoolApi.dbModels.domain.msp;

namespace SchoolApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BaseApiController<T> : ControllerBase where T : class
    {
        private readonly ICrudEntityService<T> CrudEntityService;
        private readonly ICrudEntityService<User> UserService;
        private readonly ICrudEntityService<LogRecord> LogRecordService;


        public int MonitoringRoleId = 5;
        public int UserId { get; private set; }
        public int FinanceYearId { get; private set; } = 0;
        public int? UserRoleId { get; private set; }
        public User CurrentUser { get; private set; }
        public string BranchInfoTitle { get; private set; }
        public Branch BranchInfo { get; private set; }
        public string CurrentUserFullName { get {
                return CurrentUser?.FullName;
            }
        }
        public int BranchInfoId { get; private set; }
        public DateTime TodayStart
        {
            get
            {
                var date = DateTime.Now;
                return new DateTime(date.Year, date.Month, date.Day, 0, 0, 1);
            }
        }
        public bool IsSuperAdmin { get; private set; }
        public int? PersonGroupId { get; private set; }
        private int GetCurrentSecond()
        {
            return (DateTime.Now.Minute * 60 + DateTime.Now.Second) * 1000 + DateTime.Now.Millisecond;
        }

        public BaseApiController(ICrudEntityService<T> _CrudEntityService,  ICrudEntityService<BranchUser> _BranchService, ICrudEntityService<User> userService,ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache)
        {
            var services =  httpContextAccessor.HttpContext.RequestServices;
            var branchService = (ICrudEntityService<Branch>)services.GetService(typeof(ICrudEntityService<Branch>));
                       

            this.CrudEntityService = _CrudEntityService;
            this.LogRecordService = logServiceService;

            
            CurrentUser = (User)httpContextAccessor.HttpContext.Items["User"];//.FindFirstValue("id");
            if (CurrentUser != null)
            {
                UserId = CurrentUser.Id;
                UserRoleId = CurrentUser.UserRoleId;
                IsSuperAdmin = false;
                if (CurrentUser.UserRoleId == (int)UserRoleType.SuperAdmin)
                {
                    IsSuperAdmin = true;
                }
                //if (BranchInfo == null)
                //{
                //    BranchInfo = _BranchService.Get(d => d.UserId == CurrentUser.Id, o => o.OrderByDescending(oo => oo.Id), "Branch")?.FirstOrDefault()?.Branch;
                //    if (BranchInfo == null && branchService != null)
                //    {
                //        BranchInfo = branchService.Get(d => d.Id == BranchInfoId && d.IsActive, null, "").FirstOrDefault();
                //    }
                //}
            }
            var itemData = httpContextAccessor.HttpContext.Items;
            if (itemData["BranchId"] != null)
            {
                BranchInfoId = (int)httpContextAccessor.HttpContext.Items["BranchId"];
                BranchInfoTitle = (string)httpContextAccessor.HttpContext.Items["BranchInfoTitle"];
            }
            if (itemData["FinanceYearId"] != null)
            {
                FinanceYearId = (int)httpContextAccessor.HttpContext.Items["FinanceYearId"];
            }
            BranchInfo = (Branch)httpContextAccessor.HttpContext.Items["BranchInfo"];//.FindFirstValue("id");
        }

        /// <summary>
        /// دریافت همه آیتم های فعال و غیرفعال از سیسنم
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("Get"), ActionName("Get")]
        public ActionResult<IEnumerable<T>>? Get()
        {
            try
            {
                var result = CrudEntityService.Get(null, null, "");                
                return Ok(result);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("key", ex.InnerExceptionHandle()?.Message ?? "");
                var ee = BadRequest(ModelState);
                return BadRequest(ee);
            }
        }


        [HttpGet]
        [Route("GetItem/{id}"), ActionName("GetItem")]
        public ActionResult<T>? GetItem(int id)
        {
            try
            {
                var result = CrudEntityService.GetEntity(id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }


        [HttpPost]
        [Route("Post"), ActionName("Post")]
        public virtual ActionResult<bool> Post([FromBody] T model)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    
                    var createDate = model.GetType().GetProperty("CreateDate");
                    if (createDate != null)
                        createDate.SetValue(model, DateTime.Now);

                    var modifyUserId = model.GetType().GetProperty("ModifyUserId");
                    if (modifyUserId != null)
                        modifyUserId.SetValue(model, null);

                    var createUserId = model.GetType().GetProperty("CreateUserId");
                    if (createUserId != null)
                        createUserId.SetValue(model, UserId);
                    var result = CrudEntityService.CreateEntity(model);
                    //CrudEntityService.CommitTransaction();
                    this.LogRecord(model , "Post");
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPost]
        [Route("PostApi"), ActionName("PostApi")]
        public virtual ActionResult<bool> PostApi([FromBody] T model)
        {
            try
            {
                //if (ModelState.IsValid)
                //{
                    
                    var createDate = model.GetType().GetProperty("CreateDate");
                    if (createDate != null)
                        createDate.SetValue(model, DateTime.Now);

                    var modifyUserId = model.GetType().GetProperty("ModifyUserId");
                    if (modifyUserId != null)
                        modifyUserId.SetValue(model, null);

                    var createUserId = model.GetType().GetProperty("CreateUserId");
                    if (createUserId != null)
                        createUserId.SetValue(model, UserId);
                    var result = CrudEntityService.CreateEntity(model);
                    //CrudEntityService.CommitTransaction();
                    //this.LogRecord(model , "Post");
                    return result;
                //}
                //return false;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                //return BadRequest(ModelState);
                throw innerException;
            }
        }

        [HttpPost]
        [Route("PostFull"), ActionName("PostFull")]
        public virtual ActionResult<bool> PostFull([FromBody] T model , bool isStartWithBegin)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var createDate = model.GetType().GetProperty("CreateDate");
                    if (createDate != null)
                        createDate.SetValue(model, DateTime.Now);

                    var shiftId = model.GetType().GetProperty("ShiftInfoId");
                    if (shiftId != null){
                        //var shiftHelper = new ShiftInfoHelper();
                        //var resultFinal = shiftHelper.getCurrentShiftInfo(shiftInfoService, BranchInfoId, UserId);
                        //if(resultFinal==null){
                        //    return BadRequest("برای ثبت باید یک شیفت را شروع کنید");
                        //}
                           // shiftId.SetValue(model, resultFinal?.Id );
                    }

                    var createUserId = model.GetType().GetProperty("CreateUserId");
                    if (createUserId != null)
                        createUserId.SetValue(model, UserId);
                    var result = CrudEntityService.CreateEntity(model);
                    //CrudEntityService.CommitTransaction();
                    this.LogRecord(model , "Get");
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }

      
        [HttpPost]
        [Route("PostDataList"), ActionName("PostDataList")]
        public virtual ActionResult<bool> PostDataList([FromBody] List<T> model )
        {
            try
            {
                PropertyInfo createDate;
                foreach (var itemModel in model){
                    createDate = model.GetType().GetProperty("CreateDate");
                    if (createDate != null)
                        createDate.SetValue(itemModel, DateTime.Now);
                }
                var result = CrudEntityService.CreateListEntity(model);
                //CrudEntityService.CommitTransaction();
                this.LogRecords(model, "Post");
                return result;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                 
                return BadRequest(ModelState);
            }
        }

        [HttpPut()]
        [Route("Put"), ActionName("Put")]
        public virtual ActionResult<bool> Put([FromBody] T model, bool isStartWithBegin= false)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    var modifyDate = model.GetType().GetProperty("ModifyDate");
                    if (modifyDate != null)
                        modifyDate.SetValue(model, DateTime.Now);

                    var modifyUserId = model.GetType().GetProperty("ModifyUserId");
                    if (modifyUserId != null)
                        modifyUserId.SetValue(model, UserId);


                    var result = CrudEntityService.UpdateEntity(model);
                    //CrudEntityService.CommitTransaction();
                    this.LogRecord(model, "Put");
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }

        [HttpPut()]
        [Route("PutDataList"), ActionName("PutDataList")]
        public virtual ActionResult<bool> PutDataList(int id, [FromBody] List<T> model , bool isStartWithBegin=false)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var result = CrudEntityService.UpdateListEntity(model);
                    //CrudEntityService.CommitTransaction();
                    this.LogRecords(model, "Put");
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }

        [HttpDelete()]
        [Route("Delete/{id}"), ActionName("Delete")]
        public ActionResult<bool> Delete(int id, bool isStartWithBegin= false)
        {
            try
            {
                
                var model = CrudEntityService.GetEntity(id);
                var result = CrudEntityService.DeleteEntity(id);                
                this.LogRecord(model, "Delete");
                return result;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return BadRequest(ModelState);
            }
        }





        [HttpPut]
        public virtual bool UpdateEntity(T model, bool isStartWithBegin= false)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var modifyDate = model.GetType().GetProperty("ModifyDate");
                    if (modifyDate != null)
                        modifyDate.SetValue(model, DateTime.Now);

                    var result = CrudEntityService.UpdateEntity(model);
                    //CrudEntityService.CommitTransaction();
                    this.LogRecord(model, "Put");
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                throw innerException;
            }
        }

        [HttpDelete]
        public bool DeletedById(int id, bool isStartWithBegin= false)
        {
            try
            {
                var model = CrudEntityService.GetEntity(id);
                var result = CrudEntityService.DeleteEntity(id);                
                this.LogRecord(model, "Delete");
                return result;
            }
            catch (Exception ex)
            {
                var innerException = ex.InnerExceptionHandle();
                throw innerException;
            }
        }
        [HttpPost]
        public bool PostMulti([FromBody] T model, bool isStartWithBegin = false)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var createDate = model.GetType().GetProperty("CreateDate");
                    if (createDate != null)
                        createDate.SetValue(model, DateTime.Now);

                    var createUserId = model.GetType().GetProperty("CreateUserId");
                    if (createUserId != null)
                        createUserId.SetValue(model, UserId);

                    var result = CrudEntityService.CreateEntity(model);
                    this.LogRecord(model , "Post");
                    return result;
                }
                return false;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                throw innerException;
            }
        }


        protected IEnumerable<T> GetIncludeFilterOrderInclude(Expression<System.Func<T, bool>>? filter, Func<IQueryable<T>, IOrderedQueryable<T>>? orderby, string include = "")
        {
            try
            {
                var result = CrudEntityService.Get(filter, orderby, include).ToList();
                //CrudEntityService.CommitTransaction();
                return result;
            }
            catch (Exception ex)
            {
                //CrudEntityService.RollBackTransaction();
                var innerException = ex.InnerExceptionHandle();
                this.ModelState.AddModelError("key", innerException.TranslateExceptionHandle().Message);
                return null;
            }
        }


        protected void CommitTransaction(){
            //CrudEntityService.CommitTransaction();
        }

        protected void RollBackTransaction(){
            //CrudEntityService.RollBackTransaction();
        }

        private void LogRecord(T model, string KeyType)
        {
            try
            {
                var rowId =0;
                var content ="";
                var id = model.GetType().GetProperty("Id");
                if (id != null)
                    rowId = Convert.ToInt32(id.GetValue(model));
                var contentProp = model.GetType().GetProperty("RecordDescription");
                if (contentProp != null)
                    content = contentProp?.GetValue(model).ToString();
                
                dynamic modelValue = typeof(T);
                string[] tNames = modelValue.ToString().Split('.');
                var tName = tNames[tNames.Length - 1];
                
                if(KeyType=="Put"){
                    content = $"ویرایش {content} با موفقیت انجام شد";
                }
                if(KeyType=="Post"){
                    content = $"افزودن {content} با موفقیت انجام شد";
                }
                LogRecordService.CreateEntity(new LogRecord
                {
                    CreateDate = DateTime.Now,
                    CreateUserId = UserId,
                    Description = content,
                    RowId = rowId,
                    RecordContent = model.ToJson(),
                    TableName = tName,
                    TypeAction = (KeyType.ToLower()=="put" ? "ویرایش" : (KeyType.ToLower()=="post" ? "علاوه کردن" : "حذف کردن")),
                });
            }
            catch (Exception ex)
            {
                var innerException = ex.InnerExceptionHandle();
            }
        }

        private void LogRecords(List<T> model, string KeyType)
        {
            try
            {
                foreach(var item in model){
                    dynamic modelValue = typeof(T);
                    LogRecordService.CreateEntity(new LogRecord
                    {
                        CreateDate = DateTime.Now,
                        CreateUserId = UserId,
                        Description = KeyType,
                        RowId = 0,
                        RecordContent = "",
                        TableName = modelValue.ToString(),
                        TypeAction = KeyType,
                    });
                }     
            }
            catch (Exception ex)
            {
                //var innerException = ex.InnerExceptionHandle();
            }
        }

    }
}