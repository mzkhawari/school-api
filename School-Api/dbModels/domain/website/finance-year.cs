using SchoolApi.dbModel.Domain.Entities;

namespace SchoolApi.dbModels.domain.msp;
    public class FinanceYear:BaseEntityField
    {
        public int Id {get; set;}
        public string Title { get; set; }
        public string Description { get; set; }
        ///when finished Year is tobe Deactive
        public bool IsActive { get; set; }  

        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }


    }



