using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CargoDesk.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameStatusHistoryNewStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CurrentStatus",
                table: "StatusHistories",
                newName: "NewStatus");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "NewStatus",
                table: "StatusHistories",
                newName: "CurrentStatus");
        }
    }
}
