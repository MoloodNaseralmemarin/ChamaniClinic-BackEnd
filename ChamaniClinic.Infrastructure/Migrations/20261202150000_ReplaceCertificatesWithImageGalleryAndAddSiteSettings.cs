using ChamaniClinic.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChamaniClinic.Infrastructure.Migrations;

[DbContext(typeof(ChamaniClinicDBContext))]
[Migration("20261202150000_ReplaceCertificatesWithImageGalleryAndAddSiteSettings")]
public sealed class ReplaceCertificatesWithImageGalleryAndAddSiteSettings : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameTable(name: "Certificates", newName: "ImageGallery");

        migrationBuilder.CreateTable(
            name: "SiteSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClinicName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                InstagramUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ReceptionSchedule = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                FooterImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AttributionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                AttributionUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                HeroDesktopImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                HeroMobileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DoctorDesktopImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                DoctorMobileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                IsDeleted = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_SiteSettings", x => x.Id));

        migrationBuilder.InsertData(
            table: "SiteSettings",
            columns: new[]
            {
                "Id", "ClinicName", "PhoneNumber", "Address", "InstagramUrl", "ReceptionSchedule",
                "LogoUrl", "FooterImageUrl", "AttributionText", "AttributionUrl",
                "HeroDesktopImageUrl", "HeroMobileImageUrl", "DoctorDesktopImageUrl",
                "DoctorMobileImageUrl", "CreatedDate", "ModifiedDate", "IsDeleted"
            },
            values: new object[]
            {
                1,
                "کلینیک ارتوز و پروتز دکتر وحید چمنی",
                "08132515680",
                "همدان، خیابان خواجه رشید، انتهای کوچه نیشکر، ساختمان پزشکان صفا، طبقه همکف، کوچه هواپیمایی",
                "https://instagram.com/",
                "پذیرش صبح‌ها ۹ الی ۱۳ و عصرها ۱۶ الی ۲۰:۳۰، شنبه تا چهارشنبه",
                "/images/logo.jpg",
                "/images/footer.jpg",
                "طراحی و توسعه توسط ملودی",
                "#",
                "/images/hero-background.webp",
                "/images/hero-background-mobile.webp",
                "/images/doctor-full.webp",
                "/images/doctor-full-mobile.webp",
                new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc),
                null,
                false
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "SiteSettings");
        migrationBuilder.RenameTable(name: "ImageGallery", newName: "Certificates");
    }
}
