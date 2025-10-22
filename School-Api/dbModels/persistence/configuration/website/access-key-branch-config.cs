using SchoolApi.dbModels.domain.Website;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SchoolApi.dbModels.persistence.configuration;
public class AccessKeyBranchConfig : IEntityTypeConfiguration<AccessKeyBranch>
    {
        public void Configure(EntityTypeBuilder<AccessKeyBranch> builder)
        {
            builder.Property<int>(p => p.Id);
        }
    }
