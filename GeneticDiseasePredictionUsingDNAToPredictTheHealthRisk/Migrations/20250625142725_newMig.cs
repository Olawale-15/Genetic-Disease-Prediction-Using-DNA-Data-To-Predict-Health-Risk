using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GeneticDiseasePredictionUsingDNAToPredictTheHealthRisk.Migrations
{
    /// <inheritdoc />
    public partial class newMig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("a510c584-99ab-4316-aeb8-2be96f71ee5d"));

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: new Guid("c98d1513-fabe-4a00-a2a4-d87a32ade1c4"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("a2c98ec6-dfdc-429e-b64c-29592383e284"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("f086bd30-037c-4d9c-9b54-d162c203aad7"));

            migrationBuilder.AlterColumn<string>(
                name: "Probability",
                table: "PredictionResults",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(float),
                oldType: "float");

            migrationBuilder.AddColumn<string>(
                name: "PredictedLabel",
                table: "PredictionResults",
                type: "longtext",
                nullable: false);

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "RoleName" },
                values: new object[,]
                {
                    { new Guid("4ccd7579-549c-4059-a61f-8c01e871d1e5"), "Admin" },
                    { new Guid("f48b13dd-ff66-4c58-8db8-7ca294706111"), "Patient" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "PasswordSalt", "Username" },
                values: new object[] { new Guid("a5d5bd41-ddac-4780-9fa1-fadcc1b35a7c"), "pakorichie@gmail.com", "$2a$11$1Vqsj96rhQ6CPKgza5y0bevK1p9Fw.vpHk2RTfR3K10hvKWZoxm/i", "$2a$11$1Vqsj96rhQ6CPKgza5y0be", "Abdul-Qayyum" });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "RoleId", "UserId" },
                values: new object[] { new Guid("68f6921f-1678-44bb-917b-6483cd8ff21d"), new Guid("4ccd7579-549c-4059-a61f-8c01e871d1e5"), new Guid("a5d5bd41-ddac-4780-9fa1-fadcc1b35a7c") });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("f48b13dd-ff66-4c58-8db8-7ca294706111"));

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumn: "Id",
                keyValue: new Guid("68f6921f-1678-44bb-917b-6483cd8ff21d"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("4ccd7579-549c-4059-a61f-8c01e871d1e5"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("a5d5bd41-ddac-4780-9fa1-fadcc1b35a7c"));

            migrationBuilder.DropColumn(
                name: "PredictedLabel",
                table: "PredictionResults");

            migrationBuilder.AlterColumn<float>(
                name: "Probability",
                table: "PredictionResults",
                type: "float",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "RoleName" },
                values: new object[,]
                {
                    { new Guid("a2c98ec6-dfdc-429e-b64c-29592383e284"), "Admin" },
                    { new Guid("a510c584-99ab-4316-aeb8-2be96f71ee5d"), "Patient" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "PasswordHash", "PasswordSalt", "Username" },
                values: new object[] { new Guid("f086bd30-037c-4d9c-9b54-d162c203aad7"), "pakorichie@gmail.com", "$2a$11$/FwRq/UaxieZd4arF3VQD.5rqSh6fuq0m39Pa4ns1vdY9i/y341f6", "$2a$11$/FwRq/UaxieZd4arF3VQD.", "Abdul-Qayyum" });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "Id", "RoleId", "UserId" },
                values: new object[] { new Guid("c98d1513-fabe-4a00-a2a4-d87a32ade1c4"), new Guid("a2c98ec6-dfdc-429e-b64c-29592383e284"), new Guid("f086bd30-037c-4d9c-9b54-d162c203aad7") });
        }
    }
}
