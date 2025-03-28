using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoilerPlateApi.Migrations
{
    /// <inheritdoc />
    public partial class seed_user_claims : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "user_roles",
                keyColumns: new[] { "roleid", "userid" },
                keyValues: new object[] { "9247e759-354d-4bea-89b5-b629226bbb27", "ac2d2453-5858-4b03-a086-14b86048d105" });

            migrationBuilder.DeleteData(
                table: "user_roles",
                keyColumns: new[] { "roleid", "userid" },
                keyValues: new object[] { "b451f2ea-4f1a-4249-8a80-bda54337c432", "f3f731e2-d773-46e8-9ed5-a4ed763a7952" });

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "9247e759-354d-4bea-89b5-b629226bbb27");

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "b451f2ea-4f1a-4249-8a80-bda54337c432");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "ac2d2453-5858-4b03-a086-14b86048d105");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "f3f731e2-d773-46e8-9ed5-a4ed763a7952");

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "id", "concurrencystamp", "name", "normalizedname" },
                values: new object[,]
                {
                    { "18c21b5e-5a27-4f8b-8967-4883eff17729", null, "Admin", "ADMIN" },
                    { "e9291ec8-469b-4cb4-b072-496d21e41db7", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "accessfailedcount", "concurrencystamp", "email", "emailconfirmed", "lockoutenabled", "lockoutend", "name", "normalizedemail", "normalizedusername", "passwordhash", "phonenumber", "phonenumberconfirmed", "securitystamp", "twofactorenabled", "username" },
                values: new object[,]
                {
                    { "bab6cc5a-645a-434a-8682-42448751f780", 0, "97743d27-fd54-41f7-9ad2-aaa2f67f7a93", "admin@localhost", true, false, null, "Admin User", "ADMIN@LOCALHOST", "ADMIN@LOCALHOST", "AQAAAAIAAYagAAAAEH6BvuCgo2it3eplX8fmUYAsy9UtZ1sBReXVIyY+p13AR0tRAT0Xx69p8pwNtCuWmA==", null, false, "111165f1-9fc0-46e7-8701-422b50160d03", false, "admin@localhost" },
                    { "cd703a23-5b94-45dd-bfd9-06ca835baae0", 0, "e32673c9-9d2b-4bb7-8385-bd1e5a0309d4", "usuario@localhost", true, false, null, "Default User", "USUARIO@LOCALHOST", "USUARIO@LOCALHOST", "AQAAAAIAAYagAAAAEM6esS307MdRRbgV3KlYQnXEiMVZmoO0kqhoBSb54Ii3tL35X4YYJWFXHX1K6WxuVw==", null, false, "62b3c213-dc60-4fda-83ac-96f72f694f14", false, "usuario@localhost" }
                });

            migrationBuilder.InsertData(
                table: "user_claims",
                columns: new[] { "id", "claimtype", "claimvalue", "userid" },
                values: new object[,]
                {
                    { 1, "Permission", "CanRead", "bab6cc5a-645a-434a-8682-42448751f780" },
                    { 2, "Permission", "CanWrite", "bab6cc5a-645a-434a-8682-42448751f780" },
                    { 3, "Permission", "CanRead", "cd703a23-5b94-45dd-bfd9-06ca835baae0" }
                });

            migrationBuilder.InsertData(
                table: "user_roles",
                columns: new[] { "roleid", "userid" },
                values: new object[,]
                {
                    { "18c21b5e-5a27-4f8b-8967-4883eff17729", "bab6cc5a-645a-434a-8682-42448751f780" },
                    { "e9291ec8-469b-4cb4-b072-496d21e41db7", "cd703a23-5b94-45dd-bfd9-06ca835baae0" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "user_roles",
                keyColumns: new[] { "roleid", "userid" },
                keyValues: new object[] { "18c21b5e-5a27-4f8b-8967-4883eff17729", "bab6cc5a-645a-434a-8682-42448751f780" });

            migrationBuilder.DeleteData(
                table: "user_roles",
                keyColumns: new[] { "roleid", "userid" },
                keyValues: new object[] { "e9291ec8-469b-4cb4-b072-496d21e41db7", "cd703a23-5b94-45dd-bfd9-06ca835baae0" });

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "18c21b5e-5a27-4f8b-8967-4883eff17729");

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "e9291ec8-469b-4cb4-b072-496d21e41db7");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "bab6cc5a-645a-434a-8682-42448751f780");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "cd703a23-5b94-45dd-bfd9-06ca835baae0");

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "id", "concurrencystamp", "name", "normalizedname" },
                values: new object[,]
                {
                    { "9247e759-354d-4bea-89b5-b629226bbb27", null, "User", "USER" },
                    { "b451f2ea-4f1a-4249-8a80-bda54337c432", null, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "accessfailedcount", "concurrencystamp", "email", "emailconfirmed", "lockoutenabled", "lockoutend", "name", "normalizedemail", "normalizedusername", "passwordhash", "phonenumber", "phonenumberconfirmed", "securitystamp", "twofactorenabled", "username" },
                values: new object[,]
                {
                    { "ac2d2453-5858-4b03-a086-14b86048d105", 0, "dd6606d8-cbf6-418b-8e2b-5ce6f4e6edb1", "usuario@localhost", true, false, null, "Default User", "USUARIO@LOCALHOST", "USUARIO@LOCALHOST", "AQAAAAIAAYagAAAAECknkI4mHenfHb7BAucvQl+esfCYOJ1+gGmJastxbMCLVgi3z9Ij5UhS17IztRpX+g==", null, false, "b584d281-87b6-40fe-b6d1-ebf0aea9a978", false, "usuario@localhost" },
                    { "f3f731e2-d773-46e8-9ed5-a4ed763a7952", 0, "3afcd644-ddde-4284-9538-2915da60fdcc", "admin@localhost", true, false, null, "Admin User", "ADMIN@LOCALHOST", "ADMIN@LOCALHOST", "AQAAAAIAAYagAAAAEG9qrPTFXcpeEK+cQcV/4s5wdUzOgDucNZ7WADPQmB9e0uEdDqJbIydl6WMBtZXfdg==", null, false, "dd902218-2076-4d87-88ca-4ed0927d035a", false, "admin@localhost" }
                });

            migrationBuilder.InsertData(
                table: "user_roles",
                columns: new[] { "roleid", "userid" },
                values: new object[,]
                {
                    { "9247e759-354d-4bea-89b5-b629226bbb27", "ac2d2453-5858-4b03-a086-14b86048d105" },
                    { "b451f2ea-4f1a-4249-8a80-bda54337c432", "f3f731e2-d773-46e8-9ed5-a4ed763a7952" }
                });
        }
    }
}
