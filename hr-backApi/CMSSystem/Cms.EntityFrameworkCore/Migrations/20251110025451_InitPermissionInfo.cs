using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cms.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class InitPermissionInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "T_PermissionInfos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PermissionName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PermissionType = table.Column<int>(type: "int", nullable: false),
                    PermissionCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PermissionDescription = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_PermissionInfos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "T_PermissionApis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApiUrl = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ApiMethod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_PermissionApis", x => x.Id);
                    table.ForeignKey(
                        name: "FK_T_PermissionApis_T_PermissionInfos_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "T_PermissionInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_PermissionMenus",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MenuIcon = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    MenunOrder = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ApiMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_PermissionMenus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_T_PermissionMenus_T_PermissionInfos_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "T_PermissionInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_PermissionPoints",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PointClass = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PointIcon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    PointStatus = table.Column<int>(type: "int", nullable: false),
                    ApiMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermissionId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_PermissionPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_T_PermissionPoints_T_PermissionInfos_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "T_PermissionInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "T_RoleInfos_Permissions",
                columns: table => new
                {
                    PermissionInfosId = table.Column<int>(type: "int", nullable: false),
                    RoleInfosId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_T_RoleInfos_Permissions", x => new { x.PermissionInfosId, x.RoleInfosId });
                    table.ForeignKey(
                        name: "FK_T_RoleInfos_Permissions_T_PermissionInfos_PermissionInfosId",
                        column: x => x.PermissionInfosId,
                        principalTable: "T_PermissionInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_T_RoleInfos_Permissions_T_RoleInfos_RoleInfosId",
                        column: x => x.RoleInfosId,
                        principalTable: "T_RoleInfos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_T_PermissionApis_PermissionId",
                table: "T_PermissionApis",
                column: "PermissionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_T_PermissionMenus_PermissionId",
                table: "T_PermissionMenus",
                column: "PermissionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_T_PermissionPoints_PermissionId",
                table: "T_PermissionPoints",
                column: "PermissionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_T_RoleInfos_Permissions_RoleInfosId",
                table: "T_RoleInfos_Permissions",
                column: "RoleInfosId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "T_PermissionApis");

            migrationBuilder.DropTable(
                name: "T_PermissionMenus");

            migrationBuilder.DropTable(
                name: "T_PermissionPoints");

            migrationBuilder.DropTable(
                name: "T_RoleInfos_Permissions");

            migrationBuilder.DropTable(
                name: "T_PermissionInfos");
        }
    }
}
