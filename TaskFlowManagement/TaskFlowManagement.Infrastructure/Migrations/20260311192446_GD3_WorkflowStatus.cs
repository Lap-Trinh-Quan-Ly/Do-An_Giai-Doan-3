using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskFlowManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GD3_WorkflowStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Reviewer1Id",
                table: "TaskItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Reviewer2Id",
                table: "TaskItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TesterId",
                table: "TaskItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Statuses",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_Reviewer1Id",
                table: "TaskItems",
                column: "Reviewer1Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_Reviewer2Id",
                table: "TaskItems",
                column: "Reviewer2Id");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItems_TesterId",
                table: "TaskItems",
                column: "TesterId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItems_Users_Reviewer1Id",
                table: "TaskItems",
                column: "Reviewer1Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItems_Users_Reviewer2Id",
                table: "TaskItems",
                column: "Reviewer2Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItems_Users_TesterId",
                table: "TaskItems",
                column: "TesterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskItems_Users_Reviewer1Id",
                table: "TaskItems");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskItems_Users_Reviewer2Id",
                table: "TaskItems");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskItems_Users_TesterId",
                table: "TaskItems");

            migrationBuilder.DropIndex(
                name: "IX_TaskItems_Reviewer1Id",
                table: "TaskItems");

            migrationBuilder.DropIndex(
                name: "IX_TaskItems_Reviewer2Id",
                table: "TaskItems");

            migrationBuilder.DropIndex(
                name: "IX_TaskItems_TesterId",
                table: "TaskItems");

            migrationBuilder.DropColumn(
                name: "Reviewer1Id",
                table: "TaskItems");

            migrationBuilder.DropColumn(
                name: "Reviewer2Id",
                table: "TaskItems");

            migrationBuilder.DropColumn(
                name: "TesterId",
                table: "TaskItems");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Statuses");
        }
    }
}
