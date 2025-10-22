using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain.schools;

namespace SchoolApi.dbModels.persistence.configuration;
public class StudentClassInfoConfig : IEntityTypeConfiguration<StudentClassInfo>
    {
        public void Configure(EntityTypeBuilder<StudentClassInfo> builder)
        {
            builder.Property<int>(p => p.Id);

            builder.HasOne(x => x.Student)
               .WithMany()
               .HasForeignKey(x => x.StudentId)
               .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(x => x.ClassInfo)
               .WithMany()
               .HasForeignKey(x => x.ClassInfoId)
               .OnDelete(DeleteBehavior.NoAction);
        }
    }
