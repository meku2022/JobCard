using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SpeedMeterJobCard.Migrations
{
    /// <inheritdoc />
    public partial class InitialJobCardCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    JobCardNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FormNo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    BranchCode = table.Column<string>(type: "text", nullable: true),
                    BranchName = table.Column<string>(type: "text", nullable: true),
                    OwnerName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Tel = table.Column<string>(type: "text", nullable: true),
                    VehicleModel = table.Column<string>(type: "text", nullable: true),
                    VehicleType = table.Column<string>(type: "text", nullable: true),
                    EngineNo = table.Column<string>(type: "text", nullable: true),
                    ChassisNo = table.Column<string>(type: "text", nullable: true),
                    PlateNo = table.Column<string>(type: "text", nullable: true),
                    Km = table.Column<int>(type: "integer", nullable: true),
                    JobOrderLeft = table.Column<string>(type: "text", nullable: true),
                    JobOrderRight = table.Column<string>(type: "text", nullable: true),
                    TireNo = table.Column<string>(type: "text", nullable: true),
                    BatteryNo = table.Column<string>(type: "text", nullable: true),
                    Other = table.Column<string>(type: "text", nullable: true),
                    FuelLevel = table.Column<string>(type: "text", nullable: true),
                    IsWarrantyClaim = table.Column<bool>(type: "boolean", nullable: false),
                    WarrantyReferenceJobNumber = table.Column<string>(type: "text", nullable: true),
                    WarrantyMonths = table.Column<int>(type: "integer", nullable: false),
                    WarrantyKm = table.Column<int>(type: "integer", nullable: true),
                    WarrantyExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CustomerDriverName = table.Column<string>(type: "text", nullable: true),
                    CustomerServiceName = table.Column<string>(type: "text", nullable: true),
                    TermsAccepted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobCards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VehicleConditionItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    JobCardId = table.Column<int>(type: "integer", nullable: false),
                    Section = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ItemName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Checked = table.Column<bool>(type: "boolean", nullable: false),
                    ConditionCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleConditionItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleConditionItems_JobCards_JobCardId",
                        column: x => x.JobCardId,
                        principalTable: "JobCards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobCards_JobCardNumber",
                table: "JobCards",
                column: "JobCardNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VehicleConditionItems_JobCardId",
                table: "VehicleConditionItems",
                column: "JobCardId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VehicleConditionItems");

            migrationBuilder.DropTable(
                name: "JobCards");
        }
    }
}
