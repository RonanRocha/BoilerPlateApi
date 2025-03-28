using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoilerPlateApi.Migrations
{
    /// <inheritdoc />
    public partial class seed_user_roles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "86691498-471a-45f9-8ccf-c704a02f916a");

            migrationBuilder.DeleteData(
                table: "role",
                keyColumn: "id",
                keyValue: "a73da6c0-a665-4cbe-9d26-9c555ad50882");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "1acf6426-140e-4387-b5e0-45602a8959b8");

            migrationBuilder.DeleteData(
                table: "user",
                keyColumn: "id",
                keyValue: "bfde555b-91fd-44c9-89d9-5731e894bf5b");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                    { "86691498-471a-45f9-8ccf-c704a02f916a", null, "User", "USER" },
                    { "a73da6c0-a665-4cbe-9d26-9c555ad50882", null, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                table: "user",
                columns: new[] { "id", "accessfailedcount", "concurrencystamp", "email", "emailconfirmed", "lockoutenabled", "lockoutend", "name", "normalizedemail", "normalizedusername", "passwordhash", "phonenumber", "phonenumberconfirmed", "securitystamp", "twofactorenabled", "username" },
                values: new object[,]
                {
                    { "1acf6426-140e-4387-b5e0-45602a8959b8", 0, "86565e2f-e0f1-4ea6-b5ea-c963fbea60bd", "admin@localhost", true, false, null, "Admin User", "ADMIN@LOCALHOST", "ADMIN@LOCALHOST", "AQAAAAIAAYagAAAAECfXcSCjXmi2W/moND1qN2jHAvVcRYNPILhOPaDISS+qLwsr10eMsbYWSBjMScPK0g==", null, false, "8fd25dcf-b636-4f97-b5a0-7dd5212c70b7", false, "admin@localhost" },
                    { "bfde555b-91fd-44c9-89d9-5731e894bf5b", 0, "0467900d-b7fc-4c10-9c6f-dc9d92e0d7f5", "usuario@localhost", true, false, null, "Default User", "USUARIO@LOCALHOST", "USUARIO@LOCALHOST", "AQAAAAIAAYagAAAAEF/w7w13UGx22BZG/n9QnoQO81djjMKQGqJK0tQmmPwjYgOoPf+ab8GNgLldFwKKxg==", null, false, "e2796870-ae30-4b84-8c08-c9f7c6eac332", false, "usuario@localhost" }
                });
        }
    }
}
