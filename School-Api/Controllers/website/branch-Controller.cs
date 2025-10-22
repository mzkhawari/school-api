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
    public class BranchController : BaseApiController<Branch>
    {
        private readonly IMemoryCache _cache;
        private IWebHostEnvironment iwebHostEnvironment;
        public BranchController(IWebHostEnvironment iwebHost, ICrudEntityService<Branch> tempService, ICrudEntityService<BranchUser> branchUserRecordService, ICrudEntityService<User> userService, ICrudEntityService<LogRecord> logServiceService, IHttpContextAccessor httpContextAccessor, IMemoryCache cache) : base(tempService, branchUserRecordService, userService, logServiceService, httpContextAccessor, cache)
        {
            iwebHostEnvironment = iwebHost;
            _cache = cache;
        }

        [HttpGet]
        [Route("GetSelectOptions"), ActionName("GetSelectOptions")]
        public ActionResult GetSelectOptions(
            [FromServices] ICrudEntityService<Branch> branchesService,
            [FromServices] ICrudEntityService<AccessKeyBranch> accessBranchService,
            [FromServices] ICrudEntityService<User> userService,
            [FromServices] ICrudEntityService<BranchUser> branchUserService
        )
        {

            string cacheKey = $"BranchOption{(IsSuperAdmin ? 1 : 0)}{CurrentUser.Id}{CurrentUser.UserRoleId}";
            if (_cache.TryGetValue(cacheKey, out object cachedData))
            {
                return Ok(cachedData);
            }


            var branches = branchesService.Get(d => d.IsActive, null, "Province,City").Select(s => new
            {
                s.Id,
                s.Title,
                s.IsActive,
                s.IsPartner,
                s.CityId,
                s.ProvinceId,
                s.MinAmountTreasury,
                s.Phone,
                s.UserId,
                s.AccCodeId,
                s.Address,
                s.CountryId,
                ProvinceTitle = s.Province.Title,
                CityTitle = s.City.Title,

            }).ToList();
            var branchPartner = branches.Where(w => w.IsPartner).ToList();

            var branchAccessIds = accessBranchService
                .Get(d => d.UserRoleId == CurrentUser.UserRoleId || d.UserId == CurrentUser.Id, null, "")
                .Select(s => s.BranchId)
                .ToList();
            var branch = branches.Where(d => d.IsActive && (
                                                d.Id == BranchInfoId ||
                                                branchAccessIds.Contains(d.Id))).ToList(); //Province,City
            if (IsSuperAdmin || MonitoringRoleId == UserRoleId)
            {
                branch = branches.Where(d => d.IsActive && !d.IsPartner).ToList(); //Province,City
            }

            var buService = branchUserService.Get(d => d.IsActive, null, "").Select(s => s.UserId).ToList();
            var bUserIds = branches.Select(s => s.UserId).ToList();
            var users = userService.Get(d => d.IsActive &&
                                                d.UserRoleId == (int)UserRoleType.AdminBranch, null, "").Where(d => !buService.Contains(d.Id) &&
                                                                                                                    !bUserIds.Contains(d.Id)).ToList();
            var CurrentAccessBranchIds = branchAccessIds;
            CurrentAccessBranchIds.Add(BranchInfoId);
            var result = new
            {
                branchAll = branches,
                branch = IsSuperAdmin ? branches : branch,
                BranchPartner = branchPartner,
                Users = users,
                DangerLevel = EnumsData.dangerLevels,
                CurrentBranchId = BranchInfoId,
                IsSuperAdmin,
                currentUserRoleId = UserRoleId,
                CurrentAccessBranchId = CurrentAccessBranchIds
            };

            cachedData = result;
            // تنظیمات کش
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5)); // کش برای ۵ دقیقه
            // ذخیره داده در کش
            _cache.Set(cacheKey, cachedData, cacheEntryOptions);
            return Ok(result);
        }




        [HttpGet]
        [Route("GetInclude"), ActionName("GetInclude")]
        public ActionResult GetInclude()
        {
            var result = base.GetIncludeFilterOrderInclude(d => (d.UserId == UserId || IsSuperAdmin) && !d.IsPartner, null, "Province,City,Country,User").ToList();
            return Ok(result);
        }

        [HttpGet]
        [Route("GetPartnerBranch"), ActionName("GetPartnerBranch")]
        public ActionResult GetPartnerBranch()
        {

            var result = base.GetIncludeFilterOrderInclude(d => (d.UserId == UserId || IsSuperAdmin) && d.IsPartner, null, "Province,City,Country,User").ToList();
            return Ok(result);
        }






        [HttpPost()]
        [Authorize]
        [Route("PostBranch"), ActionName("PostBranch")]
        public ActionResult<bool> PostBranch([FromBody] Branch model)
        {

            var resultTreasury = false;
            var resultBranch = false;
            if (model.CountryId == null || model.CountryId == 0)
            {
                model.CountryId = (int)CountryType.Afghanistan;
            }

            if (!model.IsPartner)
            {
                // var resulCashDebitId = treasuryCatService.Get(d => d.ParentId == (int)FinanceAmountAccCodeEnum.AccountCash_Branch, oo => oo.OrderByDescending(o => o.Code), "").FirstOrDefault();
                // if (resulCashDebitId == null)
                // {
                //     model.CashDebitId = ((int)FinanceAmountAccCodeEnum.AccountCash_Branch + 1);
                // }
                // else
                // {
                //     model.CashDebitId = (resulCashDebitId.Code + 1);
                // }

                // var modelList = new List<AccountingCode>();
                // modelList.Add(new AccountingCode
                // {
                //     Title = $"حساب نقدی شعبه: {model.Title}",
                //     Code = (int)model.CashDebitId,
                //     Description = $"کد حسابداری برای نقدی شعبه می باشد که از آن هزینه های بدهی و سایر مصارف را اجرا می کند {model.Title}",
                //     isAdd = true,
                //     ParentId = (int)FinanceAmountAccCodeEnum.AccountCash_Branch,
                // });

                using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew,
                 new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }))
                {
                    resultBranch = PostMulti(model);
                    //resultTreasury = treasuryCatService.CreateListEntity(modelList);
                    scope.Complete();
                }



                return Ok(true);
            }
            else
            {

                if (model.CityId == 0)
                    model.CityId = null;
                if (model.ProvinceId == 0)
                    model.ProvinceId = null;
                if (model.UserId == 0)
                    model.UserId = null;
                try
                {
                //    var resulDebit = treasuryCatService.Get(d => d.ParentId == (int)FinanceAmountAccCodeEnum.AccountCredit_BranchPartner, oo => oo.OrderByDescending(o => o.Code), "").FirstOrDefault();
                //    if (resulDebit == null)
                //    {
                //        model.AccCodeId = (int)FinanceAmountAccCodeEnum.AccountCredit_BranchPartner + 1;
                //    }
                //    else
                //    {
                //        model.AccCodeId = resulDebit.Code + 1;
                //    }

                //    var modelList = new List<AccountingCode>();
                //    modelList.Add(new AccountingCode
                //    {
                //        Title = $"شعبه همکار: {model.Title}",
                //        Code = (int)model.AccCodeId,
                //        Description = $"کد حسابداری برای دریافت از شعبه همکار بابت حواله اجرا شده از آن با مشخصات زیر ایجاد شد {model.Title}",
                //        isAdd = true,
                //        Type = "Cash",
                //        ParentId = (int)FinanceAmountAccCodeEnum.AccountCredit_BranchPartner,
                //    });

                    // modelList.Add(new AccountingCode
                    // {
                    //     Title = $"شعبه همکار: {model.Title}",
                    //     //Code = (int)model.AccountDebitId,
                    //     Description = $"کد حسابداری برای پرداخت به شعبه همکار برای اجرا کردن حواله ها، با مشخصات زیر ایجاد شد {model.Title}",
                    //     isAdd = false,
                    //     ParentId = (int)FinanceAmountAccCodeEnum.AccountDebit_BranchPartner,
                    // });

                    using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew,
                     new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }))
                    {
                       // resultTreasury = treasuryCatService.CreateListEntity(modelList);
                        resultBranch = PostMulti(model);
                        scope.Complete();
                    }



                    return Ok(true);
                }
                catch (Exception ex)
                {
                    RollBackTransaction();

                    return BadRequest("خطا در ایجاد اکانت های حسابداری شعبات همکار");
                }
            }
        }


        // [HttpPost()]
        // [Authorize]
        // [Route("financeAccount"), ActionName("financeAccount")]
        // public ActionResult<bool> financeAccount([FromServices] ICrudEntityService<AccountingCode> treasuryCatService, [FromBody] Branch model)
        // {
        //     var resultTreasury = false;
        //     if (model.CountryId == null || model.CountryId == 0)
        //     {
        //         model.CountryId = (int)CountryType.Afghanistan;
        //     }

        //     if (model.Id > 0)
        //     {
        //         var modelBranch = base.GetIncludeFilterOrderInclude(d => d.Id == model.Id, null, "").FirstOrDefault();
        //         if (modelBranch.CashDebitId == 0 || modelBranch.CashDebitId == null)
        //         {
        //             var resulCashDebitId = treasuryCatService.Get(d => d.ParentId == (int)FinanceAmountAccCodeEnum.AccountCash_Branch, oo => oo.OrderByDescending(o => o.Code), "").FirstOrDefault();
        //             if (resulCashDebitId == null)
        //             {
        //                 model.CashDebitId = ((int)FinanceAmountAccCodeEnum.AccountCash_Branch + 1);
        //             }
        //             else
        //             {
        //                 model.CashDebitId = (resulCashDebitId.Code + 1);
        //             }

        //             var modelList = new List<AccountingCode>();
        //             modelList.Add(new AccountingCode
        //             {
        //                 Title = $"حساب نقدی شعبه: {model.Title}",
        //                 Code = (int)model.CashDebitId,
        //                 Description = $"کد حسابداری برای نقدی شعبه می باشد که از آن هزینه های بدهی و سایر مصارف را اجرا می کند {model.Title}",
        //                 isAdd = true,
        //                 ParentId = (int)FinanceAmountAccCodeEnum.AccountCash_Branch,
        //             });
        //             using (var scope = new TransactionScope(TransactionScopeOption.RequiresNew,
        //              new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted }))
        //             {
        //                 base.UpdateEntity(model);
        //                 resultTreasury = treasuryCatService.CreateListEntity(modelList);
        //                 scope.Complete();
        //             }
        //             return Ok(true);
        //         }
        //         else
        //         {
        //             return BadRequest(" قبلا کداکانت نقدی برای شعبه اضافه شده است.");
        //         }
        //     }
        //     return Ok(true);
        // }






    }
}