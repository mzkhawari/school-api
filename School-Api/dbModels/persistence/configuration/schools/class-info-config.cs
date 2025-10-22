using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.dbModels.persistence.configuration;
public class ClassInfoConfig : IEntityTypeConfiguration<ClassInfo>
    {
        public void Configure(EntityTypeBuilder<ClassInfo> builder)
        {
            builder.Property<int>(p => p.Id);


            builder.HasOne(x => x.Period)
                   .WithMany()
                   .HasForeignKey(x => x.PeriodId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.User)
                   .WithMany()
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
