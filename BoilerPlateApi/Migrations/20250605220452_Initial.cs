using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoilerPlateApi.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "role",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    normalizedname = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    concurrencystamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "user",
                columns: table => new
                {
                    id = table.Column<string>(type: "TEXT", nullable: false),
                    username = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    normalizedusername = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    normalizedemail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    emailconfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    passwordhash = table.Column<string>(type: "TEXT", nullable: true),
                    securitystamp = table.Column<string>(type: "TEXT", nullable: true),
                    concurrencystamp = table.Column<string>(type: "TEXT", nullable: true),
                    phonenumber = table.Column<string>(type: "TEXT", nullable: true),
                    phonenumberconfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    twofactorenabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    lockoutend = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    lockoutenabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    accessfailedcount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "role_claims",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    roleid = table.Column<string>(type: "TEXT", nullable: false),
                    claimtype = table.Column<string>(type: "TEXT", nullable: true),
                    claimvalue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_role_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_role_claims_role_roleid",
                        column: x => x.roleid,
                        principalTable: "role",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_claims",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    userid = table.Column<string>(type: "TEXT", nullable: false),
                    claimtype = table.Column<string>(type: "TEXT", nullable: true),
                    claimvalue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_claims", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_claims_user_userid",
                        column: x => x.userid,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_logins",
                columns: table => new
                {
                    loginprovider = table.Column<string>(type: "TEXT", nullable: false),
                    providerkey = table.Column<string>(type: "TEXT", nullable: false),
                    providerdisplayname = table.Column<string>(type: "TEXT", nullable: true),
                    userid = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_logins", x => new { x.loginprovider, x.providerkey });
                    table.ForeignKey(
                        name: "fk_user_logins_user_userid",
                        column: x => x.userid,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_roles",
                columns: table => new
                {
                    userid = table.Column<string>(type: "TEXT", nullable: false),
                    roleid = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_roles", x => new { x.userid, x.roleid });
                    table.ForeignKey(
                        name: "fk_user_roles_role_roleid",
                        column: x => x.roleid,
                        principalTable: "role",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_user_roles_user_userid",
                        column: x => x.userid,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_tokens",
                columns: table => new
                {
                    userid = table.Column<string>(type: "TEXT", nullable: false),
                    loginprovider = table.Column<string>(type: "TEXT", nullable: false),
                    name = table.Column<string>(type: "TEXT", nullable: false),
                    value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_tokens", x => new { x.userid, x.loginprovider, x.name });
                    table.ForeignKey(
                        name: "fk_user_tokens_user_userid",
                        column: x => x.userid,
                        principalTable: "user",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "id", "concurrencystamp", "name", "normalizedname" },
                values: new object[,]
                {
                    { "434f551b-07c6-4e25-bdab-9ce99b25ea17", null, "Admin", "ADMIN" },
                    { "b5cb7b12-9fa4-43df-ad59-91f26a94acd5", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "accessfailedcount", "concurrencystamp", "email", "emailconfirmed", "lockoutenabled", "lockoutend", "normalizedemail", "normalizedusername", "passwordhash", "phonenumber", "phonenumberconfirmed", "securitystamp", "twofactorenabled", "username" },
                values: new object[,]
                {
                    { "0172303a-aa0c-4d87-8ea9-485d02fc81be", 0, "b6cd9903-18c6-4bf7-8994-8c41c61e24dd", "user@localhost", true, false, null, "USER@LOCALHOST", "USER@LOCALHOST", "AQAAAAIAAYagAAAAEFRGM/Vao/PIMK4vMD8Kdh3q/Ffy5XpyroEu8wwn9LcbDAZepdca4RHmnRcorh42BA==", null, false, "63a2c53e-4f9d-4acb-97d6-73f52e1070ba", false, "user@localhost" },
                    { "a27bbdc3-d39c-4ce8-9701-3f1a025ba1af", 0, "34b10131-3cee-4703-b26c-e5a63ada1d7f", "admin@localhost", true, false, null, "ADMIN@LOCALHOST", "ADMIN@LOCALHOST", "AQAAAAIAAYagAAAAEAiXa0CASHpzjdbnLo+tDjCeiVTVn3687D+wihcb0Qlld8gkdhIJZqRYLiGLdLv+nQ==", null, false, "e1c0814e-e057-4f60-922d-4e4b1645d734", false, "admin@localhost" }
                });

            migrationBuilder.InsertData(
                table: "user_claims",
                columns: new[] { "id", "claimtype", "claimvalue", "userid" },
                values: new object[,]
                {
                    { 1, "Permission", "CanRead", "a27bbdc3-d39c-4ce8-9701-3f1a025ba1af" },
                    { 2, "Permission", "CanWrite", "a27bbdc3-d39c-4ce8-9701-3f1a025ba1af" }
                });

            migrationBuilder.InsertData(
                table: "user_roles",
                columns: new[] { "roleid", "userid" },
                values: new object[,]
                {
                    { "b5cb7b12-9fa4-43df-ad59-91f26a94acd5", "0172303a-aa0c-4d87-8ea9-485d02fc81be" },
                    { "434f551b-07c6-4e25-bdab-9ce99b25ea17", "a27bbdc3-d39c-4ce8-9701-3f1a025ba1af" }
                });

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "role",
                column: "normalizedname",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_role_claims_roleid",
                table: "role_claims",
                column: "roleid");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "user",
                column: "normalizedemail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "user",
                column: "normalizedusername",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_user_claims_userid",
                table: "user_claims",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "ix_user_logins_userid",
                table: "user_logins",
                column: "userid");

            migrationBuilder.CreateIndex(
                name: "ix_user_roles_roleid",
                table: "user_roles",
                column: "roleid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "role_claims");

            migrationBuilder.DropTable(
                name: "user_claims");

            migrationBuilder.DropTable(
                name: "user_logins");

            migrationBuilder.DropTable(
                name: "user_roles");

            migrationBuilder.DropTable(
                name: "user_tokens");

            migrationBuilder.DropTable(
                name: "role");

            migrationBuilder.DropTable(
                name: "user");
        }
    }
}
