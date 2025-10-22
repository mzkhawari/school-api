using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.persistence.configuration;
    public class AccessKeyRoleUserConfig : IEntityTypeConfiguration<AccessKeyRoleUser>
    {
        public void Configure(EntityTypeBuilder<AccessKeyRoleUser> builder)
        {
            builder.Property<int>(p => p.Id);
        }
    }
