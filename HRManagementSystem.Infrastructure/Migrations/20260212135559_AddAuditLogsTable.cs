using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditLogsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EntityType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EntityId = table.Column<int>(type: "INTEGER", nullable: false),
                    Action = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Changes = table.Column<string>(type: "TEXT", nullable: true),
                    PerformedBy = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ApplicationDate", "CreatedAt", "InterviewDate" },
                values: new object[] { new DateTime(2026, 1, 28, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8399), new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8417), new DateTime(2026, 2, 7, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8409) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ApplicationDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 2, 5, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8420), new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8420) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ApplicationDate", "CreatedAt", "InterviewDate" },
                values: new object[] { new DateTime(2026, 1, 13, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8439), new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8442), new DateTime(2026, 2, 2, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8440) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ApplicationDate", "CreatedAt" },
                values: new object[] { new DateTime(2026, 2, 9, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8443), new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8444) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ApplicationDate", "CreatedAt", "InterviewDate" },
                values: new object[] { new DateTime(2025, 12, 29, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8446), new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8448), new DateTime(2026, 1, 23, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8447) });

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 201, DateTimeKind.Utc).AddTicks(9122));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 201, DateTimeKind.Utc).AddTicks(9126));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 201, DateTimeKind.Utc).AddTicks(9128));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 201, DateTimeKind.Utc).AddTicks(9129));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8309));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8314));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8317));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8321));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8325));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8327));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8330));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8333));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8612));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8616));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8634));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8636));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8639));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8642));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8732));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8734));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8522));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8525));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8528));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8535));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8538));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8540));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8542));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(8545));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 2, 12, 13, 55, 58, 367, DateTimeKind.Utc).AddTicks(7961), "$2a$11$n8tVdUd8LAubJ.DEs84bv.W3x6Hn50ud1RPPMwM877VxgAgOtmjly" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2026, 2, 12, 13, 55, 58, 529, DateTimeKind.Utc).AddTicks(7542), "$2a$11$KGZdr6Qz8IHfbiD3qxzWqOA9i4mP8WuuIRZfbkZt7LIkQBh5BVI/2" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityType_EntityId",
                table: "AuditLogs",
                columns: new[] { "EntityType", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ApplicationDate", "CreatedAt", "InterviewDate" },
                values: new object[] { new DateTime(2025, 12, 1, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9670), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 11, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ApplicationDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 12, 9, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ApplicationDate", "CreatedAt", "InterviewDate" },
                values: new object[] { new DateTime(2025, 11, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 6, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "ApplicationDate", "CreatedAt" },
                values: new object[] { new DateTime(2025, 12, 13, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690) });

            migrationBuilder.UpdateData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "ApplicationDate", "CreatedAt", "InterviewDate" },
                values: new object[] { new DateTime(2025, 11, 1, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690), new DateTime(2025, 11, 26, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690) });

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 200, DateTimeKind.Utc).AddTicks(1980));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 200, DateTimeKind.Utc).AddTicks(1980));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 200, DateTimeKind.Utc).AddTicks(1980));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 200, DateTimeKind.Utc).AddTicks(1980));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9570));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9570));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9590));

            migrationBuilder.UpdateData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9620));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9760));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9760));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770));

            migrationBuilder.UpdateData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9780));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9720));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9720));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 16, 18, 36, 54, 309, DateTimeKind.Utc).AddTicks(2750), "$2a$11$9MY3lLRkweNhoQISex6oVuemOSXbOM.nBtA6C0ks/oZ/8J8Io0G7e" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9270), "$2a$11$rZqvOH5Y/utvS2YTRDgmGOB1yVZ2viaLXRlCVVBX0Fnr4MjHxVdRi" });
        }
    }
}
