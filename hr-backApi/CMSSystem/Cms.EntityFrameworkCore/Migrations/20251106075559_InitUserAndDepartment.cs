using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cms.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class InitUserAndDepartment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "T_Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "T_Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartmentName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DepartmentCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DepartmentDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<long>(type: "bigint", nullable: false),
                    City = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Manager = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_Departments", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_Users_DepartmentId",
                table: "T_Users",
                column: "DepartmentId");

            migrationBuilder.AddForeignKey(
                name: "FK_T_Users_T_Departments_DepartmentId",
                table: "T_Users",
                column: "DepartmentId",
                principalTable: "T_Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_T_Users_T_Departments_DepartmentId",
                table: "T_Users");

            migrationBuilder.DropTable(
                name: "T_Departments");

            migrationBuilder.DropIndex(
                name: "IX_T_Users_DepartmentId",
                table: "T_Users");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "T_Users");
        }
    }
}
