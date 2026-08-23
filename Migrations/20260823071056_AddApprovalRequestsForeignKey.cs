using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EWorkflow.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovalRequestsForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ApprovalRequests_RequesterId",
                table: "ApprovalRequests",
                column: "RequesterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ApprovalRequests_Users_RequesterId",
                table: "ApprovalRequests",
                column: "RequesterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ApprovalRequests_Users_RequesterId",
                table: "ApprovalRequests");

            migrationBuilder.DropIndex(
                name: "IX_ApprovalRequests_RequesterId",
                table: "ApprovalRequests");
        }
    }
}
