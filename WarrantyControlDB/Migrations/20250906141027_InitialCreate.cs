using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace WarrantyControlDB.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    client_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    contact_info = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("clients_pkey", x => x.client_id);
                });

            migrationBuilder.CreateTable(
                name: "components",
                columns: table => new
                {
                    component_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    serial_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    manufacturer = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    purchase_date = table.Column<DateOnly>(type: "date", nullable: true),
                    installation_date = table.Column<DateOnly>(type: "date", nullable: true),
                    warranty_period_months = table.Column<int>(type: "integer", nullable: true),
                    client_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("components_pkey", x => x.component_id);
                    table.ForeignKey(
                        name: "components_client_id_fkey",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "client_id");
                });

            migrationBuilder.CreateTable(
                name: "repairs",
                columns: table => new
                {
                    repair_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    component_id = table.Column<int>(type: "integer", nullable: true),
                    repair_date = table.Column<DateOnly>(type: "date", nullable: true),
                    problem_description = table.Column<string>(type: "text", nullable: true),
                    repair_details = table.Column<string>(type: "text", nullable: true),
                    repaired_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_under_warranty = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("repairs_pkey", x => x.repair_id);
                    table.ForeignKey(
                        name: "repairs_component_id_fkey",
                        column: x => x.component_id,
                        principalTable: "components",
                        principalColumn: "component_id");
                });

            migrationBuilder.CreateTable(
                name: "replacements",
                columns: table => new
                {
                    replacement_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    old_component_id = table.Column<int>(type: "integer", nullable: true),
                    new_component_id = table.Column<int>(type: "integer", nullable: true),
                    replacement_date = table.Column<DateOnly>(type: "date", nullable: true),
                    reason = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("replacements_pkey", x => x.replacement_id);
                    table.ForeignKey(
                        name: "replacements_new_component_id_fkey",
                        column: x => x.new_component_id,
                        principalTable: "components",
                        principalColumn: "component_id");
                    table.ForeignKey(
                        name: "replacements_old_component_id_fkey",
                        column: x => x.old_component_id,
                        principalTable: "components",
                        principalColumn: "component_id");
                });

            migrationBuilder.CreateIndex(
                name: "components_serial_number_key",
                table: "components",
                column: "serial_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_components_client_id",
                table: "components",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "IX_repairs_component_id",
                table: "repairs",
                column: "component_id");

            migrationBuilder.CreateIndex(
                name: "IX_replacements_new_component_id",
                table: "replacements",
                column: "new_component_id");

            migrationBuilder.CreateIndex(
                name: "IX_replacements_old_component_id",
                table: "replacements",
                column: "old_component_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "repairs");

            migrationBuilder.DropTable(
                name: "replacements");

            migrationBuilder.DropTable(
                name: "components");

            migrationBuilder.DropTable(
                name: "clients");
        }
    }
}
