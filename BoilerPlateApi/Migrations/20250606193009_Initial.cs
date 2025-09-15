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
                    { "819a0d3a-2fd3-43ed-80c4-3b399853d64d", null, "User", "USER" },
                    { "a067d425-ea05-42f5-b276-51138338b58f", null, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "accessfailedcount", "concurrencystamp", "email", "emailconfirmed", "lockoutenabled", "lockoutend", "normalizedemail", "normalizedusername", "passwordhash", "phonenumber", "phonenumberconfirmed", "securitystamp", "twofactorenabled", "username" },
                values: new object[,]
                {
                    { "7f82f5e8-5a0d-4aad-8300-2026ad0ac1cb", 0, "d9e0ff4b-9ce2-4b37-ab84-b8f00882324e", "user@localhost", true, false, null, "USER@LOCALHOST", "USER@LOCALHOST", "AQAAAAIAAYagAAAAEBwX5kuBlhLvG06ioURcOtI0NGnmTf+hhWQEaEGYR/rvA1jZCQP3Tdos5HzQE5q8ig==", null, false, "cccef8fd-eff8-4b0f-a968-62abf2f81de0", false, "user@localhost" },
                    { "80737bc0-4c1d-45a9-95ee-da624677ecb6", 0, "02628bbd-b26b-4759-9e97-379037498e14", "admin@localhost", true, false, null, "ADMIN@LOCALHOST", "ADMIN@LOCALHOST", "AQAAAAIAAYagAAAAEP5Vl5ornA9O6+QJ4sTsWGUjd2kEPi/lLCwXPOozqBS1WwoPMx8v43bpc5jFoK/CgQ==", null, false, "9184a240-4232-4c84-a439-84880a1440a9", false, "admin@localhost" }
                });

            migrationBuilder.InsertData(
                table: "user_claims",
                columns: new[] { "id", "claimtype", "claimvalue", "userid" },
                values: new object[,]
                {
                    { 1, "Permission", "CanRead", "80737bc0-4c1d-45a9-95ee-da624677ecb6" },
                    { 2, "Permission", "CanWrite", "80737bc0-4c1d-45a9-95ee-da624677ecb6" }
                });

            migrationBuilder.InsertData(
                table: "user_roles",
                columns: new[] { "roleid", "userid" },
                values: new object[,]
                {
                    { "819a0d3a-2fd3-43ed-80c4-3b399853d64d", "7f82f5e8-5a0d-4aad-8300-2026ad0ac1cb" },
                    { "a067d425-ea05-42f5-b276-51138338b58f", "80737bc0-4c1d-45a9-95ee-da624677ecb6" }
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
