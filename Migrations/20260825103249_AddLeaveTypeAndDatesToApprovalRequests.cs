using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EWorkflow.Migrations
{
    /// <inheritdoc />
    public partial class AddLeaveTypeAndDatesToApprovalRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Title",
                table: "ApprovalRequests");

            migrationBuilder.AddColumn<DateOnly>(
                name: "EndDate",
                table: "ApprovalRequests",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "LeaveType",
                table: "ApprovalRequests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateOnly>(
                name: "StartDate",
                table: "ApprovalRequests",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "ApprovalRequests");

            migrationBuilder.DropColumn(
                name: "LeaveType",
                table: "ApprovalRequests");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "ApprovalRequests");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "ApprovalRequests",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }
    }
}
