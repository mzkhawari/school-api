using System.ComponentModel.DataAnnotations;

namespace SchoolApi.dbModels.domain.Website
{
    public class AccessKey
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(100)]
        public required string Title { get; set; }
        [MaxLength(200)]
        public string? Key { get; set; }
        public bool IsActive { get; set; }
        public string? UrlRequest { get; set; }

        public int? AccessKeyParentId { get; set; }
        public AccessKey? AccessKeyParent { get; set; }

    }
}
