using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolApi.Migrations
{
    /// <inheritdoc />
    public partial class CreateInitialCreate20250927_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PicAvatar",
                table: "Applicant",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PicAvatarThumb",
                table: "Applicant",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Applicant",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Period",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSunday = table.Column<bool>(type: "bit", nullable: false),
                    IsSatarday = table.Column<bool>(type: "bit", nullable: false),
                    IsMonday = table.Column<bool>(type: "bit", nullable: false),
                    IsTueday = table.Column<bool>(type: "bit", nullable: false),
                    IsWedsday = table.Column<bool>(type: "bit", nullable: false),
                    IsThursday = table.Column<bool>(type: "bit", nullable: false),
                    IsFirday = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Period", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicantCode = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FatherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CellPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CellPhoneEitaa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BrithDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PicAvatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PicAvatarThumb = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Student_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClassInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PeriodId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassInfo_Period_PeriodId",
                        column: x => x.PeriodId,
                        principalTable: "Period",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClassInfo_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PeriodDay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsHoliday = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfClass = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HourFrom = table.Column<TimeSpan>(type: "time", nullable: false),
                    HourTo = table.Column<TimeSpan>(type: "time", nullable: false),
                    PeriodId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PeriodDay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PeriodDay_Period_PeriodId",
                        column: x => x.PeriodId,
                        principalTable: "Period",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudentPresent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateOut = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ByMother = table.Column<bool>(type: "bit", nullable: false),
                    ByFather = table.Column<bool>(type: "bit", nullable: false),
                    ByOther = table.Column<bool>(type: "bit", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentPresent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentPresent_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassTime",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassInfoId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassTime", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassTime_ClassInfo_ClassInfoId",
                        column: x => x.ClassInfoId,
                        principalTable: "ClassInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClassTime_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StudentClassInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ClassInfoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentClassInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentClassInfo_ClassInfo_ClassInfoId",
                        column: x => x.ClassInfoId,
                        principalTable: "ClassInfo",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentClassInfo_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Applicant_UserId",
                table: "Applicant",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassInfo_PeriodId",
                table: "ClassInfo",
                column: "PeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassInfo_UserId",
                table: "ClassInfo",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassTime_ClassInfoId",
                table: "ClassTime",
                column: "ClassInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassTime_UserId",
                table: "ClassTime",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PeriodDay_PeriodId",
                table: "PeriodDay",
                column: "PeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_Student_UserId",
                table: "Student",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentClassInfo_ClassInfoId",
                table: "StudentClassInfo",
                column: "ClassInfoId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentClassInfo_StudentId",
                table: "StudentClassInfo",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentPresent_StudentId",
                table: "StudentPresent",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applicant_User_UserId",
                table: "Applicant",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applicant_User_UserId",
                table: "Applicant");

            migrationBuilder.DropTable(
                name: "ClassTime");

            migrationBuilder.DropTable(
                name: "PeriodDay");

            migrationBuilder.DropTable(
                name: "StudentClassInfo");

            migrationBuilder.DropTable(
                name: "StudentPresent");

            migrationBuilder.DropTable(
                name: "ClassInfo");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Period");

            migrationBuilder.DropIndex(
                name: "IX_Applicant_UserId",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "PicAvatar",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "PicAvatarThumb",
                table: "Applicant");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Applicant");
        }
    }
}
