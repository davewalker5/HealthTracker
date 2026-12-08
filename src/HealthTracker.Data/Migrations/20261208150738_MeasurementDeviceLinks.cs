using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthTracker.Data.Migrations
{
    /// <inheritdoc />
    public partial class MeasurementDeviceLinks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "device_id",
                table: "CHOLESTEROL",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "device_id",
                table: "BLOOD_PRESSURE",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "device_id",
                table: "BLOOD_GLUCOSE",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CHOLESTEROL_device_id",
                table: "CHOLESTEROL",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "IX_BLOOD_PRESSURE_device_id",
                table: "BLOOD_PRESSURE",
                column: "device_id");

            migrationBuilder.CreateIndex(
                name: "IX_BLOOD_GLUCOSE_device_id",
                table: "BLOOD_GLUCOSE",
                column: "device_id");

            migrationBuilder.AddForeignKey(
                name: "FK_BLOOD_GLUCOSE_MEASUREMENT_DEVICES_device_id",
                table: "BLOOD_GLUCOSE",
                column: "device_id",
                principalTable: "MEASUREMENT_DEVICES",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BLOOD_PRESSURE_MEASUREMENT_DEVICES_device_id",
                table: "BLOOD_PRESSURE",
                column: "device_id",
                principalTable: "MEASUREMENT_DEVICES",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CHOLESTEROL_MEASUREMENT_DEVICES_device_id",
                table: "CHOLESTEROL",
                column: "device_id",
                principalTable: "MEASUREMENT_DEVICES",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BLOOD_GLUCOSE_MEASUREMENT_DEVICES_device_id",
                table: "BLOOD_GLUCOSE");

            migrationBuilder.DropForeignKey(
                name: "FK_BLOOD_PRESSURE_MEASUREMENT_DEVICES_device_id",
                table: "BLOOD_PRESSURE");

            migrationBuilder.DropForeignKey(
                name: "FK_CHOLESTEROL_MEASUREMENT_DEVICES_device_id",
                table: "CHOLESTEROL");

            migrationBuilder.DropIndex(
                name: "IX_CHOLESTEROL_device_id",
                table: "CHOLESTEROL");

            migrationBuilder.DropIndex(
                name: "IX_BLOOD_PRESSURE_device_id",
                table: "BLOOD_PRESSURE");

            migrationBuilder.DropIndex(
                name: "IX_BLOOD_GLUCOSE_device_id",
                table: "BLOOD_GLUCOSE");

            migrationBuilder.DropColumn(
                name: "device_id",
                table: "CHOLESTEROL");

            migrationBuilder.DropColumn(
                name: "device_id",
                table: "BLOOD_PRESSURE");

            migrationBuilder.DropColumn(
                name: "device_id",
                table: "BLOOD_GLUCOSE");
        }
    }
}
