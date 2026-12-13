using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddObservations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Observation_Facilities_FacilityId",
                table: "Observation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Observation",
                table: "Observation");

            migrationBuilder.DropIndex(
                name: "IX_Observation_FacilityId",
                table: "Observation");

            migrationBuilder.DropColumn(
                name: "BaseStatus",
                table: "Observation");

            migrationBuilder.RenameTable(
                name: "Observation",
                newName: "Observations");

            migrationBuilder.AlterColumn<string>(
                name: "Source",
                table: "Observations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "Observations",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FacilityId",
                table: "Observations",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "EvidenceUrl",
                table: "Observations",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PlatformId",
                table: "Observations",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Observations",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Observations",
                table: "Observations",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Observations_FacilityId_CheckedAtUtc",
                table: "Observations",
                columns: new[] { "FacilityId", "CheckedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Observations_PlatformId_CheckedAtUtc",
                table: "Observations",
                columns: new[] { "PlatformId", "CheckedAtUtc" });

            migrationBuilder.AddCheckConstraint(
                name: "ck_observation_one_target",
                table: "Observations",
                sql: "(\"FacilityId\" IS NOT NULL AND \"PlatformId\" IS NULL) OR (\"FacilityId\" IS NULL AND \"PlatformId\" IS NOT NULL)");

            migrationBuilder.AddCheckConstraint(
                name: "ck_observation_verified_source",
                table: "Observations",
                sql: "\"Status\" <> 'Verified' OR \"Source\" IN ('OfficialPage','SiteVisit')");

            migrationBuilder.AddForeignKey(
                name: "FK_Observations_Facilities_FacilityId",
                table: "Observations",
                column: "FacilityId",
                principalTable: "Facilities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Observations_Platforms_PlatformId",
                table: "Observations",
                column: "PlatformId",
                principalTable: "Platforms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Observations_Facilities_FacilityId",
                table: "Observations");

            migrationBuilder.DropForeignKey(
                name: "FK_Observations_Platforms_PlatformId",
                table: "Observations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Observations",
                table: "Observations");

            migrationBuilder.DropIndex(
                name: "IX_Observations_FacilityId_CheckedAtUtc",
                table: "Observations");

            migrationBuilder.DropIndex(
                name: "IX_Observations_PlatformId_CheckedAtUtc",
                table: "Observations");

            migrationBuilder.DropCheckConstraint(
                name: "ck_observation_one_target",
                table: "Observations");

            migrationBuilder.DropCheckConstraint(
                name: "ck_observation_verified_source",
                table: "Observations");

            migrationBuilder.DropColumn(
                name: "PlatformId",
                table: "Observations");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Observations");

            migrationBuilder.RenameTable(
                name: "Observations",
                newName: "Observation");

            migrationBuilder.AlterColumn<int>(
                name: "Source",
                table: "Observation",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "Observation",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(300)",
                oldMaxLength: 300,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "FacilityId",
                table: "Observation",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EvidenceUrl",
                table: "Observation",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BaseStatus",
                table: "Observation",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Observation",
                table: "Observation",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Observation_FacilityId",
                table: "Observation",
                column: "FacilityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Observation_Facilities_FacilityId",
                table: "Observation",
                column: "FacilityId",
                principalTable: "Facilities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
