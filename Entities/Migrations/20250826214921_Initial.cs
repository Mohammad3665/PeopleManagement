using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Entities.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    PersonID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Avatar = table.Column<string>(type: "nvarchar(100)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Job = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.PersonID);
                });

            migrationBuilder.InsertData(
                table: "Persons",
                columns: new[] { "PersonID", "Avatar", "DateOfBirth", "Email", "FirstName", "Job", "LastName", "PhoneNumber" },
                values: new object[,]
                {
                    { new Guid("012107df-862f-4f16-ba94-e5c16886f005"), "/Avatars/Default.png", new DateTime(1990, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "hmosco8@tripod.com", "Mobina", "Actor", "Moradi", "09123456789" },
                    { new Guid("28d11936-9466-4a4b-b9c5-2f0a8e0cbde9"), "/Avatars/Default.png", new DateTime(1990, 5, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "mconachya@va.gov", "Mina", "Artist", "Hosseini", "09123456789" },
                    { new Guid("29339209-63f5-492f-8459-754943c74abf"), "/Avatars/Default.png", new DateTime(1983, 2, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "mjarrell6@wisc.edu", "Mahdi", "Guitarist", "Mirzaei", "09123456789" },
                    { new Guid("2a6d3738-9def-43ac-9279-0310edc7ceca"), "/Avatars/Default.png", new DateTime(1988, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "mlingfoot5@netvibes.com", "Mahmood", "Musician", "Moosavi", "09155678901" },
                    { new Guid("89e5f445-d89f-4e12-94e0-5ad5b235d704"), "/Avatars/Default.png", new DateTime(1995, 2, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "ttregona4@stumbleupon.com", "Hamid", "Singer", "Khalili", "09018765432" },
                    { new Guid("a3b9833b-8a4d-43e9-8690-61e08df81a9a"), "/Avatars/Default.png", new DateTime(1987, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "vklussb@nationalgeographic.com", "Shahin", "Developer", "Behzadi", "09014456789" },
                    { new Guid("ac660a73-b0b7-4340-abc1-a914257a6189"), "/Avatars/Default.png", new DateTime(1998, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "pretchford7@virginia.edu", "Pedram", "Footbalist", "Bahrami", "09186543219" },
                    { new Guid("c03bbe45-9aeb-4d24-99e0-4743016ffce9"), "/Avatars/Default.png", new DateTime(1989, 8, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "mwebsdale0@people.com.cn", "Mohammad", "Dentist", "Alizadeh", "09121234567" },
                    { new Guid("c3abddbd-cf50-41d2-b6c4-cc7d5a750928"), "/Avatars/Default.png", new DateTime(1990, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "ushears1@globo.com", "Zahra", "Doctor", "nasiri", "09217654321" },
                    { new Guid("c6d50a47-f7e6-4482-8be0-4ddfc057fa6e"), "/Avatars/Default.png", new DateTime(1995, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "fbowsher2@howstuffworks.com", "Naser", "Teacher", "Taleghani", "09350987654" },
                    { new Guid("cb035f22-e7cf-4907-bd07-91cfee5240f3"), "/Avatars/Default.png", new DateTime(1997, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "lwoodwing9@wix.com", "Saeid", "Driver", "Frahadi", "09123123456" },
                    { new Guid("d15c6d9f-70b4-48c5-afd3-e71261f1a9be"), "/Avatars/Default.png", new DateTime(1987, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "asarvar3@dropbox.com", "Mehrsana", "Nurse", "Mohammadi", "09023456789" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Persons");
        }
    }
}
