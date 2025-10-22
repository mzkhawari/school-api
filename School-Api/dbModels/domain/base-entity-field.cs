using System.ComponentModel.DataAnnotations.Schema;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.extentions;

namespace SchoolApi.dbModel.Domain.Entities
{
    public class BaseEntityField
    {
        public int? CreateUserId { get; set; }
        public User? CreateUser { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? ModifyDate { get; set; }


        public int? ModifyUserId { get; set; }
        public User? ModifyUser { get; set; }



        [NotMapped]
        public string CreateDateFa{ get { return CreateDate.toPersianDatetime();
         } }

        [NotMapped]
        public string ModifyDateFa { get { return ModifyDate.toPersianDatetime(); 
        } }


    }
}
