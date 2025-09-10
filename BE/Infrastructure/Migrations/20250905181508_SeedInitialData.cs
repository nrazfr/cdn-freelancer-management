using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Freelancers",
                columns: new[] { "Id", "Email", "IsArchived", "Name", "PhoneNumber", "Username" },
                values: new object[,]
                {
                    { 1, "alice@example.com", false, "Alice", "0123456789", "alice01" },
                    { 2, "bob@example.com", false, "Bob", "0987654321", "bob02" }
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "Id", "FreelancerId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Gaming" },
                    { 2, 2, "Reading" }
                });

            migrationBuilder.InsertData(
                table: "Skillsets",
                columns: new[] { "Id", "FreelancerId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "C#" },
                    { 2, 1, "React" },
                    { 3, 2, "Java" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
