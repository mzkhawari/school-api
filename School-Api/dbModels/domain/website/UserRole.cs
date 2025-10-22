
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain.Website
{
    public class UserRole
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        [NotMapped]
        public string RecordDescription{get{
                return $"نقش کاربر:{Title}";
            }
      }

    }
}
