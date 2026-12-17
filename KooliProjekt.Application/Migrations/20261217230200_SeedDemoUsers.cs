using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KooliProjekt.Application.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "IsAdmin", "PasswordHash", "UserName" },
                values: new object[,]
                {
                    { 1, true, "ze9SsRUai6hrknOSO2hgGuNowTIc4RTWzvzaOxNAoMzSvmd8p7NI9TSWQL3207X+", "demoAdmin" },
                    { 2, false, "ymx14B7sPPARM43YB/sDWXF6VpnWkBsU/gIwNoB7YAsIX94U7yaxiUUYLB4SxB4f", "demoUser" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValues: new object[] { 1, 2 });
        }
    }
}
