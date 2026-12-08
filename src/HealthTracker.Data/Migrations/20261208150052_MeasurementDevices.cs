using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class MeasurementDevices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MEASUREMENT_DEVICES",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    manufacturer_Id = table.Column<int>(type: "INTEGER", nullable: false),
                    device_type = table.Column<int>(type: "INTEGER", nullable: false),
                    model = table.Column<string>(type: "TEXT", nullable: true),
                    serial_number = table.Column<string>(type: "TEXT", nullable: true),
                    name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MEASUREMENT_DEVICES", x => x.id);
                    table.ForeignKey(
                        name: "FK_MEASUREMENT_DEVICES_MANUFACTURERS_manufacturer_Id",
                        column: x => x.manufacturer_Id,
                        principalTable: "MANUFACTURERS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MEASUREMENT_DEVICES_manufacturer_Id",
                table: "MEASUREMENT_DEVICES",
                column: "manufacturer_Id");

            migrationBuilder.CreateIndex(
                name: "IX_MEASUREMENT_DEVICES_name",
                table: "MEASUREMENT_DEVICES",
                column: "name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MEASUREMENT_DEVICES");
        }
    }
}
