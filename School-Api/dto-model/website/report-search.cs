
using SchoolApi.dbModels.infrustructure.enums;

namespace SchoolApi.dtoModel
{
    public class ReportSearch
    {
        public double Amount {get;set;}
        public double BuySellRate{get;set;}
        public double MarketRate{get;set;}
        public double BenefitRate{get;set;}
        public double Paidable{get;set;}
        public double Commession{get;set;}
        public string? Remark{get;set;}
        public string? TransactionCode{get;set;}
        public int AccCodeTypeId{get;set;} //0:All, 1 in Bank, 2: In Cash
        public int ProvinceId{get;set;}
        public int CityId{get;set;}

        public int Page{get;set;}
        public int Size{get;set;}
        

        public DateTime? _DateFrom;
        public DateTime? _DateTo;
        public DateTime? DateFrom { get{ return _DateFrom != null ? _DateFrom.Value.AddHours(5) : null; } set{_DateFrom = value;} }
        public DateTime? DateTo { get{ return _DateTo != null ? _DateTo.Value.AddDays(1) : null; } set{_DateTo = value;} }
        public TransferCashStatus TransferCashStatus{get;set;}

        public int BranchId{get;set;}

        public int ReciverBranchId{get;set;}

        public int AccountFromId{get;set;}

        public int AccountToId{get;set;}

        public int CurrencyFromId{get;set;}

        public int CurrencyToId{get;set;}

        public TransferCashType TransferCashTypeId{get;set;}


        public DangerLevel DangerLevel{get;set;}
        public bool IsCheckPunishment{get;set;}
        public bool IsPEP{get;set;}
        public int MountlyIncomeFrom{get;set;}
        public int MountlyIncomeTo{get;set;}
        public string? SourceIncome{get;set;}
        public string? TargetAccount{get;set;}
        public string? TIN{get;set;}

        public int SubAccountingId{ get; set;}
        public int AccountingId { get; set; }

        public bool IsFullPrint { get; set; }

    }
}