using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BoilerPlateApi.Migrations
{
    /// <inheritdoc />
    public partial class seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
