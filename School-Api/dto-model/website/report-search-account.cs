using SchoolApi.dbModels.infrustructure.enums;

namespace SchoolApi.dtoModel
{
    public class ReportSearchAccount
    {
        public AccountStatus AccountStatus{get;set;}
        public string? AccountNo{get;set;}
        public int CityId{get;set;}
        public int ProvinceId{get;set;}
        public IdentityType IdentityTypeId{get;set;}
        public Gender GenderId{get;set;}
        public int AccountTypeId{get;set;}
        public int BranchId{get;set;}

        public DateTime? _DateFrom;
        public DateTime? _DateTo;
        public DateTime? DateFrom { get { return _DateFrom != null ? _DateFrom.Value.AddHours(5) : null; } set { _DateFrom = value; } }
        public DateTime? DateTo { get { return _DateTo != null ? _DateTo.Value.AddDays(1) : null; } set { _DateTo = value; } }


        public DangerLevel DangerLevel{get;set;}
        public bool IsPEP{get;set;}
        public bool IsCheckPunishment{get;set;}
        public int IncomeFrom{get;set;}
        public int IncomeTo{get;set;}

        public bool isTempAccount {get;set;}
        public bool isAllwaysAccount {get;set;}

        // [JsonProperty("dateFrom")]
        // private string? DateFrom { get; set; }
        
        // [JsonIgnore]
        // public DateTime? dateFrom
        // {
        //     get { return DateTime.Parse(DateFrom, new CultureInfo("en-US")); }
        // }

        // [JsonProperty("dateTo")]
        // private string? DateTo { get; set; }
        
        // [JsonIgnore]
        // public DateTime? dateTo
        // {
        //     get { return DateTime.Parse(DateTo, new CultureInfo("en-US")); }
        // }


    }
}