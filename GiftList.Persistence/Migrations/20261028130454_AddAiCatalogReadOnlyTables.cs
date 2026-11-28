using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GiftList.Persistence.Migrations
{
    /// <summary>
    /// Model-only migration: brings the snapshot in sync, changes nothing in the database.
    /// - "products" / "stores" (AI catalog) are owned by the ML service and excluded from migrations.
    /// - GiftItem "xmin" is the Postgres system column used as a concurrency token; it already exists.
    /// </summary>
    public partial class AddAiCatalogReadOnlyTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
