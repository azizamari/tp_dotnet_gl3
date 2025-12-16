using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HRManagementSystem.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Candidates",
                columns: new[] { "Id", "ApplicationDate", "CreatedAt", "Email", "FirstName", "InterviewDate", "InterviewScore", "LastName", "Notes", "Phone", "Position", "Resume", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 12, 1, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9670), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), "alex.thompson@email.com", "Alex", new DateTime(2025, 12, 11, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), 85, "Thompson", "Strong technical background", "555-1001", "Software Engineer", null, 2, null },
                    { 2, new DateTime(2025, 12, 9, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), "maria.garcia@email.com", "Maria", null, null, "Garcia", "Excellent communication skills", "555-1002", "Marketing Specialist", null, 0, null },
                    { 3, new DateTime(2025, 11, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), "james.lee@email.com", "James", new DateTime(2025, 12, 6, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), 92, "Lee", "PhD in Statistics", "555-1003", "Data Analyst", null, 3, null },
                    { 4, new DateTime(2025, 12, 13, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9680), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690), "lisa.white@email.com", "Lisa", null, null, "White", "Portfolio looks promising", "555-1004", "UX Designer", null, 1, null },
                    { 5, new DateTime(2025, 11, 1, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690), "kevin.harris@email.com", "Kevin", new DateTime(2025, 11, 26, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9690), 88, "Harris", "10 years experience", "555-1005", "Project Manager", null, 4, null }
                });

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

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "Address", "CreatedAt", "DateOfBirth", "DepartmentId", "Email", "EmergencyContact", "EmergencyPhone", "FirstName", "HireDate", "LastName", "Phone", "Position", "ProfilePicture", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "123 Main St", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9570), new DateTime(1985, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "john.smith@company.com", "Jane Smith", "555-0102", "John", new DateTime(2020, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Smith", "555-0101", "Senior Developer", null, 0, null },
                    { 2, "456 Oak Ave", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9570), new DateTime(1990, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "sarah.johnson@company.com", "Mike Johnson", "555-0202", "Sarah", new DateTime(2019, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Johnson", "555-0201", "HR Manager", null, 0, null },
                    { 3, "789 Pine Rd", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580), new DateTime(1988, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "michael.brown@company.com", "Lisa Brown", "555-0302", "Michael", new DateTime(2021, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Brown", "555-0301", "Financial Analyst", null, 0, null },
                    { 4, "321 Elm St", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580), new DateTime(1992, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "emily.davis@company.com", "Tom Davis", "555-0402", "Emily", new DateTime(2022, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Davis", "555-0401", "Sales Representative", null, 0, null },
                    { 5, "654 Maple Dr", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580), new DateTime(1987, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "david.wilson@company.com", "Anna Wilson", "555-0502", "David", new DateTime(2020, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Wilson", "555-0501", "DevOps Engineer", null, 0, null },
                    { 6, "987 Cedar Ln", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9580), new DateTime(1991, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "jessica.martinez@company.com", "Carlos Martinez", "555-0602", "Jessica", new DateTime(2021, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Martinez", "555-0601", "Accountant", null, 1, null },
                    { 7, "147 Birch St", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9590), new DateTime(1989, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "robert.taylor@company.com", "Mary Taylor", "555-0702", "Robert", new DateTime(2018, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Taylor", "555-0701", "Sales Manager", null, 0, null },
                    { 8, "258 Spruce Ave", new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9620), new DateTime(1993, 8, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "amanda.anderson@company.com", "James Anderson", "555-0802", "Amanda", new DateTime(2023, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Anderson", "555-0801", "Junior Developer", null, 0, null }
                });

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "Id", "AssignedDate", "CreatedAt", "EmployeeId", "Name", "Notes", "PurchaseDate", "PurchasePrice", "ReturnDate", "SerialNumber", "Status", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { 4, null, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770), null, "LG UltraWide Monitor", "34 inch, 5K resolution", new DateTime(2024, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 599m, null, "LGM2024001", 0, "Monitor", null },
                    { 6, null, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770), null, "iPad Air", null, new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 599m, null, "IPA2024001", 0, "Tablet", null },
                    { 8, null, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9780), null, "HP Printer", "Color LaserJet", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 299m, null, "HPP2024001", 0, "Printer", null }
                });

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

            migrationBuilder.InsertData(
                table: "Equipments",
                columns: new[] { "Id", "AssignedDate", "CreatedAt", "EmployeeId", "Name", "Notes", "PurchaseDate", "PurchasePrice", "ReturnDate", "SerialNumber", "Status", "Type", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9760), 1, "MacBook Pro 16\"", "M3 Max, 32GB RAM", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 2499m, null, "MBP2024001", 1, "Laptop", null },
                    { 2, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9760), 3, "Dell XPS 15", "i7, 16GB RAM", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1899m, null, "DXPS2024001", 1, "Laptop", null },
                    { 3, new DateTime(2024, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770), 2, "iPhone 15 Pro", null, new DateTime(2024, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 999m, null, "IP152024001", 1, "Mobile", null },
                    { 5, new DateTime(2024, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770), 5, "Lenovo ThinkPad", null, new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1599m, null, "LTP2024001", 1, "Laptop", null },
                    { 7, new DateTime(2024, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9770), 8, "Dell Monitor 27\"", null, new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 349m, null, "DM272024001", 1, "Monitor", null }
                });

            migrationBuilder.InsertData(
                table: "Salaries",
                columns: new[] { "Id", "Amount", "Benefits", "Bonus", "CreatedAt", "Currency", "EffectiveDate", "EmployeeId", "EndDate", "Reason" },
                values: new object[,]
                {
                    { 1, 95000m, "Health, Dental, 401k", 5000m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9720), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, "Annual raise" },
                    { 2, 75000m, "Health, Dental, Vision", 3000m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9720), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, "Annual raise" },
                    { 3, 82000m, "Health, 401k", 4000m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, "Performance bonus" },
                    { 4, 65000m, "Health, Dental", 2000m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, "Starting salary" },
                    { 5, 98000m, "Health, Dental, Vision, 401k", 6000m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, "Promotion" },
                    { 6, 70000m, "Health, Dental", 3500m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, null, "Annual raise" },
                    { 7, 88000m, "Health, Dental, Vision, 401k", 5500m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, null, "Annual raise" },
                    { 8, 62000m, "Health", 1500m, new DateTime(2025, 12, 16, 18, 36, 54, 419, DateTimeKind.Utc).AddTicks(9730), "USD", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, null, "Starting salary" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Candidates",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Equipments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Salaries",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Employees",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 17, 18, 39, 818, DateTimeKind.Utc).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 17, 18, 39, 818, DateTimeKind.Utc).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 17, 18, 39, 818, DateTimeKind.Utc).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 16, 17, 18, 39, 818, DateTimeKind.Utc).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 16, 17, 18, 39, 923, DateTimeKind.Utc).AddTicks(5350), "$2a$11$h4ANhGa53Al6kVYhOUY0KeA5iOzZ8szSvf2fQxqr9zI.TuHdWi0Q6" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedAt", "PasswordHash" },
                values: new object[] { new DateTime(2025, 12, 16, 17, 18, 40, 34, DateTimeKind.Utc).AddTicks(440), "$2a$11$Gcz5SObcW63DZWepb4Sb6O2J5NTC7AG9Ny7wZKa7IWurKueo/IwO." });
        }
    }
}
