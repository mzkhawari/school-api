using SchoolApi.dtoModel;

namespace SchoolApi.dbModels.infrustructure.enums;


public static class EnumsData{

    public static List<IdTitleModel<Gender>>  genders = new List<IdTitleModel<Gender>>(){
                new IdTitleModel<Gender>{ Id= Gender.All, Title = "همه ی موارد" }, 
                new IdTitleModel<Gender>{ Id= Gender.Male, Title = "مرد" }, 
                new IdTitleModel<Gender> { Id= Gender.FeMale, Title = "زن" },
                new IdTitleModel<Gender> { Id= Gender.Otrher, Title = "سایر" }};

    public static List<IdTitleModel<AccountStatus>> accountStatus = new List<IdTitleModel<AccountStatus>>(){
        new IdTitleModel<AccountStatus> { Id= AccountStatus.All, Title = "همه ی موارد" },
        new IdTitleModel<AccountStatus> { Id= AccountStatus.Pendding, Title = "در حال بررسی" },
        new IdTitleModel<AccountStatus> { Id= AccountStatus.Complete, Title = "تایید شده" },
        new IdTitleModel<AccountStatus> { Id= AccountStatus.Reject, Title = "رد شده" }};

        public static List<IdTitleModel<AccountType>> accountType = new List<IdTitleModel<AccountType>>(){
        new IdTitleModel<AccountType> { Id= AccountType.Real, Title = "حقیقی (انفرادی)" },
        new IdTitleModel<AccountType> { Id= AccountType.Legal, Title = "حکمی (شرکتی)" },
        new IdTitleModel<AccountType> { Id= AccountType.PartnerBranch, Title = "اکانت مشتریان همکار"},
        new IdTitleModel<AccountType> { Id= AccountType.PartnerBranchAdmin, Title = "اکانت ادمین شعبه همکار"},
        new IdTitleModel<AccountType> { Id= AccountType.Other, Title = "سایر" }};
    

    public static List<IdTitleModel<IdentityType>> identityTypes = new List<IdTitleModel<IdentityType>>(){
        new IdTitleModel<IdentityType> { Id= IdentityType.None, Title = "همه ی موارد" },
        new IdTitleModel<IdentityType> { Id= IdentityType.Tazkare, Title = "تذکره" },
        new IdTitleModel<IdentityType> { Id= IdentityType.Passpord, Title = "پاسپورت" },
        new IdTitleModel<IdentityType> { Id= IdentityType.PasspordInter, Title = "پاسپورت بین المللی" },
        new IdTitleModel<IdentityType> { Id= IdentityType.None, Title = "سایر" }
    };

    public static List<IdTitleModel<DangerLevel>> dangerLevels = new List<IdTitleModel<DangerLevel>>(){
        //new IdTitleModel<DangerLevel> { Id= DangerLevel.All, Title = "نامشخص" },
        new IdTitleModel<DangerLevel> { Id= DangerLevel.Low, Title = "کم" },
        new IdTitleModel<DangerLevel> { Id= DangerLevel.Middle, Title = "متوسط" },
        new IdTitleModel<DangerLevel> { Id= DangerLevel.Higth, Title = "زیاد" }
    };

    public static List<IdTitleDangerLevelModel<TransferCashType>> TransactionTypes = new List<IdTitleDangerLevelModel<TransferCashType>>(){
        new IdTitleDangerLevelModel<TransferCashType> { Id= TransferCashType.All, Title = "نامشخص" },
        new IdTitleDangerLevelModel<TransferCashType> { Id= TransferCashType.ExchangeMoney, Title = "تبدیل پول" , DangerLevel = 2 },
        new IdTitleDangerLevelModel<TransferCashType> { Id= TransferCashType.SendMoney, Title = " حواله پول" , DangerLevel = 3 },
        new IdTitleDangerLevelModel<TransferCashType> { Id= TransferCashType.ExchangeSendMoney, Title = "حواله و تبدیل پول" , DangerLevel = 3 }        
    };

     public static List<IdTitleDangerLevelModel<DistributionChannel>> DistributionChannels = new List<IdTitleDangerLevelModel<DistributionChannel>>(){
        new IdTitleDangerLevelModel<DistributionChannel> { Id= DistributionChannel.All, Title = "نامشخص" },
        new IdTitleDangerLevelModel<DistributionChannel> { Id= DistributionChannel.Bank, Title = "بانکی" , DangerLevel = 1 },
        new IdTitleDangerLevelModel<DistributionChannel> { Id= DistributionChannel.NonBank, Title = " غیر بانکی" , DangerLevel = 1 },
    };

    public static List<IdTitleModel<TransferCashStatus>> TransferCashStatuses = new List<IdTitleModel<TransferCashStatus>>(){
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.None, Title = "یک مورد را انتخاب کنید" },
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.Pendding, Title = "درانتظار تایید" },
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.Confirm, Title = "تایید شعبه معامله" },
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.ConfirmBracnhCo, Title = "تایید پرداخت شعبه همکار" },
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.Complete, Title = "تکمیل شده" },        
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.ClearingBranchCo, Title = "تسویه با شعبه دهمکار" },        
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.Reject, Title = "رد شده" },
        new IdTitleModel<TransferCashStatus> { Id= TransferCashStatus.RejectNoCommession, Title = "رد شده بدون کمیسون" }                
    };

    public static List<IdTitleModel<TransferCashSuspiciousStatus>> TransferCashSuspiciousStatuses = new List<IdTitleModel<TransferCashSuspiciousStatus>>(){
        new IdTitleModel<TransferCashSuspiciousStatus> { Id= TransferCashSuspiciousStatus.None, Title = "نامشخص" },
        new IdTitleModel<TransferCashSuspiciousStatus> { Id= TransferCashSuspiciousStatus.Pendding, Title = "درانتظار بررسی" },
        new IdTitleModel<TransferCashSuspiciousStatus> { Id= TransferCashSuspiciousStatus.Confirm, Title = "تایید مشکوک بودن" },
        new IdTitleModel<TransferCashSuspiciousStatus> { Id= TransferCashSuspiciousStatus.Autorize, Title = "برآمده از مشکوک" }        
    };

    public static List<IdTitleModel<FinanceAmountStatus>> FinanceAmountStatuses = new List<IdTitleModel<FinanceAmountStatus>>(){
        new IdTitleModel<FinanceAmountStatus> { Id= FinanceAmountStatus.None, Title = "یک مورد را انتخاب کنید" },
        new IdTitleModel<FinanceAmountStatus> { Id= FinanceAmountStatus.Pendding, Title = "درانتظار تایید" },
        new IdTitleModel<FinanceAmountStatus> { Id= FinanceAmountStatus.Confirm, Title = "تایید " },
        new IdTitleModel<FinanceAmountStatus> { Id= FinanceAmountStatus.Confirm1, Title = "تایید شعبه دوم " },
        new IdTitleModel<FinanceAmountStatus> { Id= FinanceAmountStatus.Reject, Title = "رد شده" }        
    };

    public static List<IdTitleModel<ReportTypePeriod>> ReportTypePeriods = new List<IdTitleModel<ReportTypePeriod>>(){
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.ByDate, Title = "جستجو براساس تاریخ" },
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth1th, Title = "برج حمل" },
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth2th, Title = "برج ثور" },
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth3th, Title = "برج جوزا" },
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth4th, Title = "برج سرطان" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth5th, Title = "برج اسد" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth6th, Title = "برج سنبله" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth7th, Title = "برج میزان" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth8th, Title = "برج عقرب" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth9th, Title = "برج قوس" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth10th, Title = "برج جدی" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth11th, Title = "برج دلو" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Mounth12th, Title = "برج حوت" },        
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Season1th, Title = "ربع بهاری" } ,       
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Season2th, Title = "ربع تابستانی" } ,       
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Season3th, Title = "ربع خزانی" } ,       
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Season4th, Title = "ربع زمستانی" } ,       
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Semi1th, Title = "نیم سال اول" }   ,     
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.Semi2th, Title = "نیم سال دوم" }   ,     
        new IdTitleModel<ReportTypePeriod> { Id= ReportTypePeriod.YearFullth, Title = "کل سال" },        
    };

    // public static List<IdTitleModel<CalcType>> CalcTypes = new List<IdTitleModel<CalcType>>(){
    //     new IdTitleModel<CalcType> { Id= CalcType.Multiplication, Title = "ضرب" },
    //     new IdTitleModel<CalcType> { Id= CalcType.Devide, Title = "تقسیم" },
    // };
}