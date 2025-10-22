using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.Website;

namespace SchoolApi.dbModels.persistence.configuration;
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property<int>(p => p.Id);


            builder.HasOne(x => x.CreateUser)
                   .WithMany()
                   .HasForeignKey(x => x.CreateUserId)
                   .OnDelete(DeleteBehavior.NoAction);


            builder.HasOne(x => x.ModifyUser)
                   .WithMany()
                   .HasForeignKey(x => x.ModifyUserId)
                   .OnDelete(DeleteBehavior.NoAction);

    }
    }
