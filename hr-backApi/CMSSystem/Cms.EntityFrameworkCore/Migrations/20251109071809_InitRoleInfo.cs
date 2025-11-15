using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cms.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class InitRoleInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_RoleInfos",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Remark = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_RoleInfos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "T_UserInfos_RoleInfos",
                columns: table => new
                {
                    RoleInfosId = table.Column<long>(type: "bigint", nullable: false),
                    UserInfosId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_UserInfos_RoleInfos", x => new { x.RoleInfosId, x.UserInfosId });
                    table.ForeignKey(
                        name: "FK_T_UserInfos_RoleInfos_T_RoleInfos_RoleInfosId",
                        column: x => x.RoleInfosId,
                        principalTable: "T_RoleInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_UserInfos_RoleInfos_T_Users_UserInfosId",
                        column: x => x.UserInfosId,
                        principalTable: "T_Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_UserInfos_RoleInfos_UserInfosId",
                table: "T_UserInfos_RoleInfos",
                column: "UserInfosId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_UserInfos_RoleInfos");

            migrationBuilder.DropTable(
                name: "T_RoleInfos");
        }
    }
}
