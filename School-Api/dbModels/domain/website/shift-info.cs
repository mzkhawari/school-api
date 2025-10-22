using SchoolApi.dbModels.domain.Website;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain.msp;
    public class ShiftInfo
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public DateTime OpenShift{get; set;} 
        public DateTime CloseShift{get; set;}

        public bool IsConfirm { get; set; }
        public DateTime? ConfirmDate { get; set; }

        public int? UserConfirmId { get; set; }
        public User? UserConfirm { get; set; }

        public int UserId{get;set;}
        public User? User{get;set;}                                

        public int BranchId{get;set;}
        public Branch? Branch{get;set;}      


        public int? FinanceYearId{get;set;}
        public FinanceYear? FinanceYear{get;set;}                          

        [NotMapped]
        public string? ShiftInfoDetail{get;set;}

        [NotMapped]
        public string RecordDescription{get{
                return $"شیفت کاربر:{User?.FullName},شعبه:{Branch?.Title}";
            }
        }
    }
