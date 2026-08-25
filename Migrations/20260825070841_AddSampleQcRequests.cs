using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EWorkflow.Migrations
{
    /// <inheritdoc />
    public partial class AddSampleQcRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SampleQcRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RequesterId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Item1Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Item1Passed = table.Column<bool>(type: "bit", nullable: false),
                    Item2Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Item2Passed = table.Column<bool>(type: "bit", nullable: false),
                    Item3Value = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Item3Passed = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SampleQcRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SampleQcRequests_Users_RequesterId",
                        column: x => x.RequesterId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SampleQcRequests_RequesterId",
                table: "SampleQcRequests",
                column: "RequesterId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SampleQcRequests");
        }
    }
}
