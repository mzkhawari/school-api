using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.dbModels.persistence.configuration;
public class ClassTimeConfig : IEntityTypeConfiguration<ClassTime>
    {
        public void Configure(EntityTypeBuilder<ClassTime> builder)
        {
            builder.Property<int>(p => p.Id);


            builder.HasOne(x => x.User)
               .WithMany()
               .HasForeignKey(x => x.UserId)
               .OnDelete(DeleteBehavior.NoAction);

             builder.HasOne(x => x.ClassInfo)
               .WithMany()
               .HasForeignKey(x => x.ClassInfoId)
               .OnDelete(DeleteBehavior.NoAction);
    }
    }
