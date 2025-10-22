using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.persistence.configuration;

public class AccessKeyConfig : IEntityTypeConfiguration<AccessKey>
{
    public void Configure(EntityTypeBuilder<AccessKey> builder)
    {
        builder.Property<int>(p => p.Id);
    }
}
