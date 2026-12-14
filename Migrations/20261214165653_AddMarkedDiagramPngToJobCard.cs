using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SpeedMeterJobCard.Migrations
{
    /// <inheritdoc />
    public partial class AddMarkedDiagramPngToJobCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DiagramNotes",
                table: "JobCards",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MarkedDiagramContentType",
                table: "JobCards",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "MarkedDiagramPng",
                table: "JobCards",
                type: "bytea",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiagramNotes",
                table: "JobCards");

            migrationBuilder.DropColumn(
                name: "MarkedDiagramContentType",
                table: "JobCards");

            migrationBuilder.DropColumn(
                name: "MarkedDiagramPng",
                table: "JobCards");
        }
    }
}
