using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Inventory.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlignSeatsWithCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Seats",
                schema: "inventory",
                table: "Seats");

            migrationBuilder.RenameTable(
                name: "Seats",
                schema: "inventory",
                newName: "seats",
                newSchema: "inventory");

            // SQL manual: o AlterColumn gravaria o número como texto ('0') em vez do nome do enum.
            migrationBuilder.Sql("""
                ALTER TABLE inventory.seats ALTER COLUMN "Type" TYPE character varying(30) USING CASE "Type"
                    WHEN 0 THEN 'STANDARD'
                    WHEN 1 THEN 'COUPLE'
                    WHEN 2 THEN 'VIP'
                    WHEN 3 THEN 'WHEELCHAIR'
                    WHEN 4 THEN 'COMPANION'
                END;
                """);

            migrationBuilder.AddPrimaryKey(
                name: "PK_seats",
                schema: "inventory",
                table: "seats",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_seats",
                schema: "inventory",
                table: "seats");

            migrationBuilder.RenameTable(
                name: "seats",
                schema: "inventory",
                newName: "Seats",
                newSchema: "inventory");

            migrationBuilder.Sql("""
                ALTER TABLE inventory."Seats" ALTER COLUMN "Type" TYPE integer USING CASE "Type"
                    WHEN 'STANDARD' THEN 0
                    WHEN 'COUPLE' THEN 1
                    WHEN 'VIP' THEN 2
                    WHEN 'WHEELCHAIR' THEN 3
                    WHEN 'COMPANION' THEN 4
                END;
                """);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Seats",
                schema: "inventory",
                table: "Seats",
                column: "Id");
        }
    }
}
