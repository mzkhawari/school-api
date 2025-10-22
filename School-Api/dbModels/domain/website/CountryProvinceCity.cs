using System.ComponentModel.DataAnnotations.Schema;
using SchoolApi.dbModels.infrustructure.enums;

namespace SchoolApi.dbModels.domain.Website
{
    public class CountryProvinceCity
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public CountryProviceCityType Type { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }

        public DangerLevel DangerLevel { get; set; } // 1,2,3

        public int? ParentId { get; set; }
        public CountryProvinceCity? Parent { get; set; }

        [NotMapped]
        public string RecordDescription{get{
                return $"ولایت/شهر:{Title}";
            }
        }
    }
}
