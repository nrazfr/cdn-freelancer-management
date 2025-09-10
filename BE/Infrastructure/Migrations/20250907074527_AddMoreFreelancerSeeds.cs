using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreFreelancerSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Freelancers",
                columns: new[] { "Id", "Email", "IsArchived", "Name", "PhoneNumber", "Username" },
                values: new object[,]
                {
                    { 3, "faiz.ahmad@example.com", false, "Ahmad Faiz", "0111234567", "faiz03" },
                    { 4, "weiling.tan@example.com", false, "Tan Wei Ling", "0128765432", "weiling04" },
                    { 5, "rajesh.kumar@example.com", false, "Rajesh Kumar", "0133344556", "rajesh05" },
                    { 6, "aisyah.nur@example.com", false, "Nur Aisyah", "0144455667", "aisyah06" },
                    { 7, "kahmun.chong@example.com", false, "Chong Kah Mun", "0179988776", "kahmun07" },
                    { 8, "zulaikha.siti@example.com", false, "Siti Zulaikha", "0182233445", "zulaikha08" },
                    { 9, "arun.maniam@example.com", false, "Arun Maniam", "0161122334", "arun09" },
                    { 10, "meiyen.lim@example.com", false, "Lim Mei Yen", "0198877665", "meiyen10" },
                    { 11, "danish.muhammad@example.com", false, "Muhammad Danish", "0104455667", "danish11" },
                    { 12, "priya.sharma@example.com", false, "Priya Sharma", "0115566778", "priya12" }
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "Id", "FreelancerId", "Name" },
                values: new object[,]
                {
                    { 3, 3, "Cycling" },
                    { 4, 4, "Cooking" },
                    { 5, 5, "Badminton" },
                    { 6, 6, "Traveling" },
                    { 7, 7, "Photography" },
                    { 8, 8, "Hiking" },
                    { 9, 9, "Music" },
                    { 10, 10, "Dancing" },
                    { 11, 11, "Football" },
                    { 12, 12, "Yoga" }
                });

            migrationBuilder.InsertData(
                table: "Skillsets",
                columns: new[] { "Id", "FreelancerId", "Name" },
                values: new object[,]
                {
                    { 4, 3, "Python" },
                    { 5, 3, "SQL" },
                    { 6, 4, "UI/UX Design" },
                    { 7, 4, "HTML/CSS" },
                    { 8, 5, "Java Spring Boot" },
                    { 9, 5, "Oracle DB" },
                    { 10, 6, "Flutter" },
                    { 11, 6, "Firebase" },
                    { 12, 7, "PHP Laravel" },
                    { 13, 7, "MySQL" },
                    { 14, 8, "Node.js" },
                    { 15, 8, "MongoDB" },
                    { 16, 9, "Data Analysis" },
                    { 17, 9, "Power BI" },
                    { 18, 10, "Vue.js" },
                    { 19, 10, "Nuxt.js" },
                    { 20, 11, "C++" },
                    { 21, 11, "Embedded Systems" },
                    { 22, 12, "Project Management" },
                    { 23, 12, "Agile/Scrum" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Hobbies",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Skillsets",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Freelancers",
                keyColumn: "Id",
                keyValue: 12);
        }
    }
}
