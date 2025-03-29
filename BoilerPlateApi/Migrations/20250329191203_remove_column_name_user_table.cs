using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoilerPlateApi.Migrations
{
    /// <inheritdoc />
    public partial class remove_column_name_user_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.DropColumn(
                name: "name",
                table: "user");

            migrationBuilder.InsertData(
                table: "role",
                columns: new[] { "id", "concurrencystamp", "name", "normalizedname" },
                values: new object[,]
                {
                    { "90d7cabb-4e49-4c78-9646-ef0bf04f9f53", null, "Admin", "ADMIN" },
                    { "9db8fa29-ae91-4507-8921-e579482c9921", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "accessfailedcount", "concurrencystamp", "email", "emailconfirmed", "lockoutenabled", "lockoutend", "normalizedemail", "normalizedusername", "passwordhash", "phonenumber", "phonenumberconfirmed", "securitystamp", "twofactorenabled", "username" },
                values: new object[,]
                {
                    { "60fb68db-66e8-4339-a7e2-2aa6e3ff2162", 0, "1c050c2a-e54b-4fc9-b169-43a5e9d79cfd", "admin@localhost", true, false, null, "ADMIN@LOCALHOST", "ADMIN@LOCALHOST", "AQAAAAIAAYagAAAAEJHdIj4BYvsIA8d5XQQfIT8pfCjx3tiUPumIth5Bv240/2lD3Bi1YM/SaRUgDjA+xA==", null, false, "ea2c0ea5-9af0-40ab-9e9d-e81537615593", false, "admin@localhost" },
                    { "8245d38f-a398-429a-a2f1-d59ab9d1f7b3", 0, "8a38718d-9284-4d6b-801e-6873c07507de", "usuario@localhost", true, false, null, "USUARIO@LOCALHOST", "USUARIO@LOCALHOST", "AQAAAAIAAYagAAAAEGxBeit22MBZM0PvmNam2uBLD4iV8lyHeCKPkQu+D0MDLvYP0vw9PV2h1j6XG04vFQ==", null, false, "631c15ae-05b2-4ded-aab3-8065ba4c71e4", false, "usuario@localhost" }
                });

            migrationBuilder.UpdateData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 1,
                column: "userid",
                value: "60fb68db-66e8-4339-a7e2-2aa6e3ff2162");

            migrationBuilder.UpdateData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 2,
                column: "userid",
                value: "60fb68db-66e8-4339-a7e2-2aa6e3ff2162");

            migrationBuilder.UpdateData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 3,
                column: "userid",
                value: "8245d38f-a398-429a-a2f1-d59ab9d1f7b3");

            migrationBuilder.InsertData(
                table: "user_roles",
                columns: new[] { "roleid", "userid" },
                values: new object[,]
                {
                    { "90d7cabb-4e49-4c78-9646-ef0bf04f9f53", "60fb68db-66e8-4339-a7e2-2aa6e3ff2162" },
                    { "9db8fa29-ae91-4507-8921-e579482c9921", "8245d38f-a398-429a-a2f1-d59ab9d1f7b3" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "user_roles",
                keyColumns: new[] { "roleid", "userid" },
                keyValues: new object[] { "90d7cabb-4e49-4c78-9646-ef0bf04f9f53", "60fb68db-66e8-4339-a7e2-2aa6e3ff2162" });

            migrationBuilder.DeleteData(
                table: "user_roles",
                keyColumns: new[] { "roleid", "userid" },
                keyValues: new object[] { "9db8fa29-ae91-4507-8921-e579482c9921", "8245d38f-a398-429a-a2f1-d59ab9d1f7b3" });

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "90d7cabb-4e49-4c78-9646-ef0bf04f9f53");

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "9db8fa29-ae91-4507-8921-e579482c9921");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "60fb68db-66e8-4339-a7e2-2aa6e3ff2162");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "8245d38f-a398-429a-a2f1-d59ab9d1f7b3");

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "user",
                type: "text",
                nullable: false,
                defaultValue: "");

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

            migrationBuilder.UpdateData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 1,
                column: "userid",
                value: "bab6cc5a-645a-434a-8682-42448751f780");

            migrationBuilder.UpdateData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 2,
                column: "userid",
                value: "bab6cc5a-645a-434a-8682-42448751f780");

            migrationBuilder.UpdateData(
                table: "user_claims",
                keyColumn: "id",
                keyValue: 3,
                column: "userid",
                value: "cd703a23-5b94-45dd-bfd9-06ca835baae0");

            migrationBuilder.InsertData(
                table: "user_roles",
                columns: new[] { "roleid", "userid" },
                values: new object[,]
                {
                    { "18c21b5e-5a27-4f8b-8967-4883eff17729", "bab6cc5a-645a-434a-8682-42448751f780" },
                    { "e9291ec8-469b-4cb4-b072-496d21e41db7", "cd703a23-5b94-45dd-bfd9-06ca835baae0" }
                });
        }
    }
}
