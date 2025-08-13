using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BackendMachineCode.Migrations
{
    /// <inheritdoc />
    public partial class uttt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_City_City",
                table: "User");

            migrationBuilder.DropForeignKey(
                name: "FK_User_State_State",
                table: "User");

            migrationBuilder.DeleteData(
                table: "City",
                keyColumn: "Id",
                keyValue: new Guid("a23b7699-6e7a-4ce6-bec0-d4eb1e2b3bbd"));

            migrationBuilder.DeleteData(
                table: "City",
                keyColumn: "Id",
                keyValue: new Guid("f102e165-4f81-4a1f-99d4-f57b25f6fc37"));

            migrationBuilder.DeleteData(
                table: "City",
                keyColumn: "Id",
                keyValue: new Guid("fb7ead7d-c6d3-4902-85b8-34c428c6df06"));

            migrationBuilder.DeleteData(
                table: "State",
                keyColumn: "Id",
                keyValue: new Guid("5477cb18-5cda-4c6a-b3c9-c0f2030082ed"));

            migrationBuilder.DeleteData(
                table: "State",
                keyColumn: "Id",
                keyValue: new Guid("bea8496c-9a3e-4f9e-a36c-92235e721ff8"));

            migrationBuilder.RenameColumn(
                name: "State",
                table: "User",
                newName: "StateId");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "User",
                newName: "CityId");

            migrationBuilder.RenameIndex(
                name: "IX_User_State",
                table: "User",
                newName: "IX_User_StateId");

            migrationBuilder.RenameIndex(
                name: "IX_User_City",
                table: "User",
                newName: "IX_User_CityId");

            migrationBuilder.InsertData(
                table: "State",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("0a4dd120-1d67-4bc0-a8f2-f8f17e4a9f86"), "Uttar Pradesh" },
                    { new Guid("6843aea8-1aa0-4903-819b-7e00c6c3e311"), "Delhi" }
                });

            migrationBuilder.InsertData(
                table: "City",
                columns: new[] { "Id", "Name", "StateId" },
                values: new object[,]
                {
                    { new Guid("1916ad55-75e5-42bf-aa08-22e3d142a6ce"), "New Delhi", new Guid("6843aea8-1aa0-4903-819b-7e00c6c3e311") },
                    { new Guid("5328124f-662a-4a1f-b6f3-74ee02ac9196"), "Noida", new Guid("0a4dd120-1d67-4bc0-a8f2-f8f17e4a9f86") },
                    { new Guid("e4e2c447-ea5d-48ae-9cfe-0a8f7ac746e5"), "Lucknow", new Guid("0a4dd120-1d67-4bc0-a8f2-f8f17e4a9f86") }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "AgreeTerms", "CityId", "DateOfBirth", "Email", "Gender", "Hobbies", "Mobile", "Name", "Phone", "PhotoPath", "StateId" },
                values: new object[] { new Guid("ff348907-979c-45a6-94f7-1daf1d7d9a86"), true, new Guid("1916ad55-75e5-42bf-aa08-22e3d142a6ce"), new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "john@example.com", "Male", "[\"Reading\",\"Traveling\"]", "9999999999", "John Doe", "0112345678", null, new Guid("6843aea8-1aa0-4903-819b-7e00c6c3e311") });

            migrationBuilder.AddForeignKey(
                name: "FK_User_City_CityId",
                table: "User",
                column: "CityId",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_User_State_StateId",
                table: "User",
                column: "StateId",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_City_CityId",
                table: "User");

            migrationBuilder.DropForeignKey(
                name: "FK_User_State_StateId",
                table: "User");

            migrationBuilder.DeleteData(
                table: "City",
                keyColumn: "Id",
                keyValue: new Guid("5328124f-662a-4a1f-b6f3-74ee02ac9196"));

            migrationBuilder.DeleteData(
                table: "City",
                keyColumn: "Id",
                keyValue: new Guid("e4e2c447-ea5d-48ae-9cfe-0a8f7ac746e5"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("ff348907-979c-45a6-94f7-1daf1d7d9a86"));

            migrationBuilder.DeleteData(
                table: "City",
                keyColumn: "Id",
                keyValue: new Guid("1916ad55-75e5-42bf-aa08-22e3d142a6ce"));

            migrationBuilder.DeleteData(
                table: "State",
                keyColumn: "Id",
                keyValue: new Guid("0a4dd120-1d67-4bc0-a8f2-f8f17e4a9f86"));

            migrationBuilder.DeleteData(
                table: "State",
                keyColumn: "Id",
                keyValue: new Guid("6843aea8-1aa0-4903-819b-7e00c6c3e311"));

            migrationBuilder.RenameColumn(
                name: "StateId",
                table: "User",
                newName: "State");

            migrationBuilder.RenameColumn(
                name: "CityId",
                table: "User",
                newName: "City");

            migrationBuilder.RenameIndex(
                name: "IX_User_StateId",
                table: "User",
                newName: "IX_User_State");

            migrationBuilder.RenameIndex(
                name: "IX_User_CityId",
                table: "User",
                newName: "IX_User_City");

            migrationBuilder.InsertData(
                table: "State",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { new Guid("5477cb18-5cda-4c6a-b3c9-c0f2030082ed"), "Delhi" },
                    { new Guid("bea8496c-9a3e-4f9e-a36c-92235e721ff8"), "Uttar Pradesh" }
                });

            migrationBuilder.InsertData(
                table: "City",
                columns: new[] { "Id", "Name", "StateId" },
                values: new object[,]
                {
                    { new Guid("a23b7699-6e7a-4ce6-bec0-d4eb1e2b3bbd"), "New Delhi", new Guid("5477cb18-5cda-4c6a-b3c9-c0f2030082ed") },
                    { new Guid("f102e165-4f81-4a1f-99d4-f57b25f6fc37"), "Noida", new Guid("bea8496c-9a3e-4f9e-a36c-92235e721ff8") },
                    { new Guid("fb7ead7d-c6d3-4902-85b8-34c428c6df06"), "Lucknow", new Guid("bea8496c-9a3e-4f9e-a36c-92235e721ff8") }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_User_City_City",
                table: "User",
                column: "City",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_User_State_State",
                table: "User",
                column: "State",
                principalTable: "State",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
