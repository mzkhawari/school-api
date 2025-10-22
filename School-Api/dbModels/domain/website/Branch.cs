using System.ComponentModel.DataAnnotations.Schema;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.enums;

namespace SchoolApi.dbModels.domain.msp;
    public class Branch 
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public bool IsActive { get; set; }
        public required string Address { get; set; }
        public required string Phone { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public bool IsPartner{get;set;}
        public string? BranchManager{get;set;}

        public double CeilingAmountTrn { get; set; } //سقف معاملات در روز
        public double MinAmountTreasury { get; set; } //حداقل مقدار خزانه 
        public DangerLevel DangerLevel { get; set; } // 1,2,3
        public int? AccCodeId {get;set;}
        //public AccountingCode? AccCode {get;set;}

        public int? FinanceCashId{get;set;}        
        public int? FinanceBankId{get;set;}       


        public int? CountryId { get; set; }
        public CountryProvinceCity? Country { get; set; }

        public int? UserId { get; set; }
        public User? User { get; set; }

        public int? CityId { get; set; }
        public CountryProvinceCity? City { get; set; }

        public int? ProvinceId { get; set; }
        public CountryProvinceCity? Province { get; set; }

        [NotMapped]
        public string RecordDescription{get{
                return $"شعبه:{Title},{(IsPartner ? "همکار" : "اصلی")}";
            }
        }    

    }
