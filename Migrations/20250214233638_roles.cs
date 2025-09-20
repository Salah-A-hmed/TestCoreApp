using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TestCoreApp.Migrations
{
    /// <inheritdoc />
    public partial class roles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "46f0e5ac-329b-4fbe-8f8f-7f51cfb9e6b4", "a46f3145-283c-4b67-90ae-de72c80c77c0", "User", "user" },
                    { "5dda3eda-de62-4c7c-aa72-68da8a2f8a95", "42387118-e6f2-450f-88cc-a080d4e54565", "Admin", "admin" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "46f0e5ac-329b-4fbe-8f8f-7f51cfb9e6b4");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5dda3eda-de62-4c7c-aa72-68da8a2f8a95");
        }
    }
}
