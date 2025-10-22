namespace SchoolApi.dbModels.infrustructure.enums;

public enum Language
{
    en = 1,
    tr = 2,
}


public enum EntranceStatus
{
    All = 0,
    Present = 1,
    Absent = 2,
}















public enum IdentityType
{
    None = 0,
    Tazkare = 1,
    Passpord = 2,
    PasspordInter = 3,
}

public enum Gender
{
    All = 0,
    Male = 1,
    FeMale = 2,
    Otrher = 3,
}

public enum AccountStatus
{
    All = 0,
    Pendding = 1,
    Complete = 2,
    Reject = 3,
}

public enum AccountType
{
    Real = 1, /// حقیقی 
    Legal = 2, // حقوقی
    PartnerBranch = 3,
    PartnerBranchAdmin= 31,  // اکانت ادمین شعبه
    Other = 4, // مشتریان همکار
}

public enum FinanceAmountAccCodeEnum
{
    None =0,
    Loss = 200000, ///مصارف 
    Profit = 100000, //عواید
 
    AccountDebit = 291000,
    AccountCredit = 161000,

    /// <summary>
    /// Accounts Related to Employee
    /// </summary>
    AccountUser = 165000,

    AccountCash_Branch = 122000,


    AccountCredit_ShareHolder = 162000, // برای بدهکار کردن حساب سهامداران می باشد
    //AccountDebit_ShareHolder = 292000, /// برای بستامکار کردن حساب می باشد

    Account_Temp_Customer = 161210, // برای بدهکار یا طلبکار  کردن حساب مشتریان موقت می باشد
    AccountCredit_BranchPartner = 163000, // برای بدهکار و طلبکار کردن حساب می باشد
    //AccountDebit_BranchPartner = 293000, /// برای بستامکار کردن حساب می باشد

    AccountTrnCommession = 141000,
    AccountTrnBenefit = 142000,
    AccountTrnBackCommession = 145003, /// دریافت کمیشن از معامله برگشت خورده 


    
    //Account = ,
 
 

    
    /// این موارد تغییر کرده و نیاز به بررسی مجدد دارد.
    CurrentAssets = 180000, 
    FixedAssets = 130000, 
    ///دارایی ملموس
    FixedTangible = 131000,  
    ///دارایی ملموس
    FixedInTangible = 132000,  

    ///;کاهش دارایی ملموس
    ReduceTangible = 232000,  
    /// کاهش دارایی ملموس
    ReduceInTangible = 233000,  

    ExpenceOperation = 280000,
    //ExpenceOperationTransaction = 280000,
    ExpenceOperationTransactionCommession = 281001, // هزینه کمیشن پرداخت شده به شعبه همکار
    ExpenceOperationTransactionExchangeRate = 281002,// مفاد از تسعیر ارز  در بازار و صرافی




    CurrentLiabilities = 250000,  // بدیهی های جاری
    Fund = 300000,
    Tax = 213000,  


    PartialPayment_Ghest = 251001,  // خرید اقساطیی
    PartialPayment_Paid = 252001,  // خرید مدت دار  
}


public enum AccountingCodeEnum
{
    None =0,
    Income = 100000,
    BankMoney = 110000,
    CashMoney = 120000,

    ///دارایی عای ملموی و غیر ملموس
    FixedTangibleInTangible = 130000,  
    FixedTangible = 131000,  /// ملموس
    FixedInTangible = 132000,  /// غیر ملموس
     
     
     
     ///دارایی های دیگر
    OtherAssets = 170000,      
    OtherAssetsInDaAfghanistan = 171000,      // طلبات بالای دافغانیتان بانک
    OtherAssetsInPreContract = 172000,     //پیش پرداخت ها 
    OtherAssetsOthers = 174000, ///دارایی های جاری    
    OtherIncome = 190000,  ///// سایر درآمدها
    



    ///سرمایه
    Fund = 300000,  
    FundBranch = 310000,  
    /// حساب های   درآمدی
    TransactonIncome = 145000,  
    
    
    ///حساب های مشتریان
    AccountReciveable = 160000,  
    AccountReciveableCustomer = 161000,  
    AccountReciveableShareHolder = 162000,  
    AccountReciveableBranchCo = 163000,
    /// حساب انتقالات بین شعبات
    //این سه کد حذف شد بخاظر اینکه کاربرد خاصی نداشت
    // AccountClearing = 164000,  
    // AccountClearingReciveable = 164001,  
    // AccountClearingPaidable = 164002, 

    CurrentAssets = 180000,
    FixAssets = 1500000,
    
    
    ///مصارف . هزینه ها
    Expences = 200000,  
    ExpenceCurrent = 210000,  
    ExpenceOffice = 220000,  
    ExpenceEstehlak = 230000,  
    ExpenceOther = 240000,  
    OtherCurrentLiablities = 250000,
    LongTermLiabilities = 270000,
    ExpenceOperation = 280000,      
    Tax= 243000, /////مالیات    
    Insurance= 242000, /////بیمه
    /// حساب های پرداختنی
    ///  این کدها حذف میشه بخاطر اینکه ماهیت بستانکار و بدهکار تغییر میکنه و عوض کرده
    /// خالت دیبیت و کردیدیت از طریق IsCredit 
    ///  در جدول مقدار دهی های  FinanceAmount شناسایی میشه 
    // AccountPaidable = 290000,
    // AccountPaidableCustomer = 291000,
    // AccountPaidableShareHolder = 292000,
    // AccountPaidableBranchCo = 293000,
    //ExpenceOperation = 280000,

    ShareHolder = 162000, // برای بدهکار کردن حساب سهامداران می باشد

}

public enum AttachmentType
{
    None = 0,
    Account = 1, /// حقیقی 
    Customer = 2, // حقوقی
    TransferCash=3,
}

public enum TransferCashType
{
    All = 0,
    ExchangeMoney = 1,
    SendMoney = 2,
    ExchangeSendMoney = 3,
}

public enum DistributionChannel
{
    All = 0,
    Bank = 1,
    NonBank = 2,    
}


public enum BranchProvince
{
    None=0,
    HeadeOffice = 2,
}

public enum TransferCashStatus
{
    None = 0,
    Pendding = 1,
    Confirm = 2,
    ConfirmBracnhCo = 3,
    Complete = 4,
    Reject = 5,
    RejectNoCommession = 55,
    ClearingBranchCo = 6,
    AccountTo = 7,
}

public enum TransferCashSuspiciousStatus
{
    None = 0,
    Pendding = 1,  
    Confirm = 2,  // Confirm Suspicous
    Autorize = 3, // Not Suspicous
}


public enum FinanceAmountStatus
{
    None = 0,
    Pendding = 1,
    Confirm = 2,
    Confirm1 = 21,
    Reject = 3,
}

public enum FinanceMasterEnum
{
    None = 0,
    Hawala = 1,  
    Capital = 2,  // ثبت سرمایه
    BetweenBranch = 3, //انتقال بین شعبات
    Qarza = 4,   // قرضه
    Journal = 5, // جورنال
    Assets = 6, // دارایی
    Expeces = 7, // مصارف
    CapitalBack = 8,  // ثبت سرمایه
}


public enum CountryProviceCityType
{
    Country = 0,
    Zone = 1,
    Provice = 2,
    City = 3,
}

public enum CountryType
{
    Afghanistan = 1,
}

public enum UserRoleType
{
    SuperAdmin = 1,
    AdminBranch = 2,
    UserBranch = 3,
}

public enum CurrencyType
{
    All = 0,
    Afg = 1,
    Toman = 2,
    Usd = 3,
}

public enum DangerLevel
{
    All = 0,
    Low = 1,
    Middle = 2,
    Higth = 3,
}

public enum ReportTypePeriod
{
    ByDate = 0, /// بازه زمانی 
    Mounth1th = 1, // ماه حمل
    Mounth2th = 2,
    Mounth3th = 3,
    Mounth4th = 4,
    Mounth5th = 5,
    Mounth6th = 6,
    Mounth7th =7,
    Mounth8th = 8,
    Mounth9th = 9,
    Mounth10th = 10,
    Mounth11th = 11,
    Mounth12th = 12,

    Season1th = 21,
    Season2th = 22,
    Season3th = 23,
    Season4th = 24,

    Semi1th = 31,
    Semi2th = 32,

    YearFullth = 41,
}


// public enum CalcType
// {
//     Multiplication = 0,
//     Devide = 1,
// }