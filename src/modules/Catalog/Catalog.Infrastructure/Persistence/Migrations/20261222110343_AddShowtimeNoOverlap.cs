using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catalog.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddShowtimeNoOverlap : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Impede sessões sobrepostas na mesma sala. Sessões canceladas ou excluídas não contam.
            // O intervalo é [início, fim): uma sessão pode começar quando a anterior termina.
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");
            migrationBuilder.Sql("""
                ALTER TABLE catalog.showtimes ADD CONSTRAINT no_overlap
                    EXCLUDE USING gist ("RoomId" WITH =, tstzrange("StartsAt", "EndsAt") WITH &&)
                    WHERE ("Status" <> 'Cancelled' AND "DateDeleted" IS NULL);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE catalog.showtimes DROP CONSTRAINT no_overlap;");
        }
    }
}
