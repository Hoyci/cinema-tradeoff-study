using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueSeatIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "unique_seat_per_room",
                schema: "inventory",
                table: "Seats",
                columns: new[] { "RoomId", "Row", "Number" },
                unique: true,
                filter: "\"DateDeleted\" IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "unique_seat_per_room",
                schema: "inventory",
                table: "Seats");
        }
    }
}
