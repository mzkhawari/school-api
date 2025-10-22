using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.infrustructure.extentions;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolApi.dbModels.domain;

[Table("LogRecord")]
public class LogRecord
{
    [Key]
    public int Id { get; set; }
    public DateTime CreateDate { get; set; }
    public int? CreateUserId { get; set; }
    public string? Description { get; set; }
    public int RowId { get; set; }
    public string? RecordContent { get; set; }
    public string? TableName { get; set; }
    public string? TypeAction { get; set; }

    public int? UserId { get; set; }
    public User? User { get; set; }

    [NotMapped]
    public string CreateDateFa { get { return CreateDate.toPersianDate(); } }
}