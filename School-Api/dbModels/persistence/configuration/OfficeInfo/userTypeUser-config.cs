using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.OfficeInfo;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.dbModels.persistence.configuration;
public class UserTypeUserConfig : IEntityTypeConfiguration<UserTypeUser>
    {
        public void Configure(EntityTypeBuilder<UserTypeUser> builder)
        {
            builder.Property<int>(p => p.Id);


            builder.HasOne(x => x.UserType)
                   .WithMany()
                   .HasForeignKey(x => x.UserTypeId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
