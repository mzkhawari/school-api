using Microsoft.EntityFrameworkCore;
using SchoolApi.dbModels.domain;
using SchoolApi.dbModels.domain.Website;
using SchoolApi.dbModels.persistence.configuration;
using SchoolApi.dbModels.persistence.configuration.settingInfo;
using SchoolApi.dbModels.domain.msp;
using SchoolApi.dbModels.persistence.configuration.msp;
using SchoolApi.dbModels.domain.schools;
using SchoolApi.dbModels.domain.OfficeInfo;

namespace SchoolApi.dbModels.persistence
{
    public class dbContext : DbContext
    {
        protected readonly IConfiguration Configuration;

        public dbContext(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // connect to sqlite database
            options.UseSqlServer(Configuration.GetConnectionString("dbContext"));
            
            // , builder =>
            //     {
            //         builder.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
            //     });
            // base.OnConfiguring(options);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfig());
            modelBuilder.ApplyConfiguration(new AccessKeyConfig());
            modelBuilder.ApplyConfiguration(new AccessKeyRoleUserConfig());
            modelBuilder.ApplyConfiguration(new AccessKeyBranchConfig());
            modelBuilder.ApplyConfiguration(new UserRoleConfig());
            modelBuilder.ApplyConfiguration(new RefreshTokenConfig());
            modelBuilder.ApplyConfiguration(new CountryProvinceCityConfig());

            modelBuilder.ApplyConfiguration(new BranchConfig());
            modelBuilder.ApplyConfiguration(new BranchUserConfig());

            modelBuilder.ApplyConfiguration(new FinanceYearConfig());
            modelBuilder.ApplyConfiguration(new ShiftInfoConfig());



            modelBuilder.ApplyConfiguration(new ApplicantConfig());
            modelBuilder.ApplyConfiguration(new ApplicantPresentConfig());


            modelBuilder.ApplyConfiguration(new StudentConfig());
            modelBuilder.ApplyConfiguration(new StudentClassInfoConfig());
            modelBuilder.ApplyConfiguration(new StudentPresentConfig());
            modelBuilder.ApplyConfiguration(new ClassInfoConfig());
            modelBuilder.ApplyConfiguration(new ClassTimeConfig());
            modelBuilder.ApplyConfiguration(new PeriodConfig());
            modelBuilder.ApplyConfiguration(new PeriodDayConfig());

            modelBuilder.ApplyConfiguration(new UserTypeConfig());
            modelBuilder.ApplyConfiguration(new UserTypeUserConfig());



        }

        public DbSet<LogRecord>? LogRecord { get; set; }
        public DbSet<User>? User { get; set; }
        public DbSet<UserRole>? UserRole { get; set; }
        public DbSet<AccessKey>? AccessKey { get; set; }
        public DbSet<AccessKeyRoleUser>? AccessKeyRoleUser { get; set; }
        public DbSet<AccessKeyBranch>? AccessKeyBranch { get; set; }
        public DbSet<RefreshToken>? RefreshToken { get; set; }
        public DbSet<CountryProvinceCity>? CountryProvinceCity { get; set; }
        public DbSet<Branch>? Branch { get; set; }
        public DbSet<BranchUser>? BranchUser { get; set; }
        public DbSet<FinanceYear>? FinanceYear { get; set; }



        public DbSet<Applicant>? Applicant { get; set; }
        public DbSet<ApplicantPersent>? ApplicantPersent { get; set; }


        public DbSet<Student>? Student { get; set; }
        public DbSet<StudentPresent>? StudentPresent { get; set; }
        public DbSet<StudentClassInfo>? StudentClassInfo { get; set; }
        public DbSet<ClassInfo>? ClassInfo { get; set; }
        public DbSet<ClassTime>? ClassTime { get; set; }

        public DbSet<Period>? Period { get; set; }
        public DbSet<PeriodDay>? PeriodDay { get; set; }

        public DbSet<UserType>? UserType { get; set; }
        public DbSet<UserTypeUser>? UserTypeUser { get; set; }
    }
}
