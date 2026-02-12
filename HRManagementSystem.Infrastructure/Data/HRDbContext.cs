using Microsoft.EntityFrameworkCore;
using HRManagementSystem.Domain.Entities;

namespace HRManagementSystem.Infrastructure.Data;

public class HRDbContext : DbContext
{
    public HRDbContext(DbContextOptions<HRDbContext> options) : base(options)
    {
    }

    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Candidate> Candidates { get; set; }
    public DbSet<Salary> Salaries { get; set; }
    public DbSet<Equipment> Equipments { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Employee configuration
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Position).IsRequired().HasMaxLength(100);

            entity.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Department configuration
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(d => d.Name).IsUnique();

            entity.HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Candidate configuration
        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.LastName).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Email).IsRequired().HasMaxLength(200);
            entity.Property(c => c.Phone).HasMaxLength(20);
            entity.Property(c => c.Position).IsRequired().HasMaxLength(100);
        });

        // Salary configuration
        modelBuilder.Entity<Salary>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Amount).HasPrecision(18, 2);
            entity.Property(s => s.Bonus).HasPrecision(18, 2);
            entity.Property(s => s.Currency).HasMaxLength(10);

            entity.HasOne(s => s.Employee)
                .WithMany(e => e.Salaries)
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Equipment configuration
        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.SerialNumber).HasMaxLength(100);
            entity.Property(e => e.PurchasePrice).HasPrecision(18, 2);

            entity.HasOne(e => e.Employee)
                .WithMany(emp => emp.Equipments)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // AuditLog configuration
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.EntityType).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Action).IsRequired().HasMaxLength(50);
            entity.Property(a => a.PerformedBy).HasMaxLength(100);
            entity.HasIndex(a => a.Timestamp);
            entity.HasIndex(a => new { a.EntityType, a.EntityId });
        });

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.PasswordHash).IsRequired();
        });

        // Seed data
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "IT", Description = "Information Technology", CreatedAt = DateTime.UtcNow },
            new Department { Id = 2, Name = "HR", Description = "Human Resources", CreatedAt = DateTime.UtcNow },
            new Department { Id = 3, Name = "Finance", Description = "Finance Department", CreatedAt = DateTime.UtcNow },
            new Department { Id = 4, Name = "Sales", Description = "Sales Department", CreatedAt = DateTime.UtcNow }
        );

        // Seed users (password for both: "password123")
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@hrms.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = UserRole.Admin,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = 2,
                Username = "user",
                Email = "user@hrms.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow
            }
        );

        // Seed employees
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, FirstName = "John", LastName = "Smith", Email = "john.smith@company.com", Phone = "555-0101", DateOfBirth = new DateTime(1985, 3, 15), Address = "123 Main St", Position = "Senior Developer", DepartmentId = 1, HireDate = new DateTime(2020, 1, 15), Status = EmploymentStatus.Active, EmergencyContact = "Jane Smith", EmergencyPhone = "555-0102", CreatedAt = DateTime.UtcNow },
            new Employee { Id = 2, FirstName = "Sarah", LastName = "Johnson", Email = "sarah.johnson@company.com", Phone = "555-0201", DateOfBirth = new DateTime(1990, 7, 22), Address = "456 Oak Ave", Position = "HR Manager", DepartmentId = 2, HireDate = new DateTime(2019, 6, 1), Status = EmploymentStatus.Active, EmergencyContact = "Mike Johnson", EmergencyPhone = "555-0202", CreatedAt = DateTime.UtcNow },
            new Employee { Id = 3, FirstName = "Michael", LastName = "Brown", Email = "michael.brown@company.com", Phone = "555-0301", DateOfBirth = new DateTime(1988, 11, 8), Address = "789 Pine Rd", Position = "Financial Analyst", DepartmentId = 3, HireDate = new DateTime(2021, 3, 10), Status = EmploymentStatus.Active, EmergencyContact = "Lisa Brown", EmergencyPhone = "555-0302", CreatedAt = DateTime.UtcNow },
            new Employee { Id = 4, FirstName = "Emily", LastName = "Davis", Email = "emily.davis@company.com", Phone = "555-0401", DateOfBirth = new DateTime(1992, 5, 18), Address = "321 Elm St", Position = "Sales Representative", DepartmentId = 4, HireDate = new DateTime(2022, 2, 1), Status = EmploymentStatus.Active, EmergencyContact = "Tom Davis", EmergencyPhone = "555-0402", CreatedAt = DateTime.UtcNow },
            new Employee { Id = 5, FirstName = "David", LastName = "Wilson", Email = "david.wilson@company.com", Phone = "555-0501", DateOfBirth = new DateTime(1987, 9, 25), Address = "654 Maple Dr", Position = "DevOps Engineer", DepartmentId = 1, HireDate = new DateTime(2020, 8, 15), Status = EmploymentStatus.Active, EmergencyContact = "Anna Wilson", EmergencyPhone = "555-0502", CreatedAt = DateTime.UtcNow },
            new Employee { Id = 6, FirstName = "Jessica", LastName = "Martinez", Email = "jessica.martinez@company.com", Phone = "555-0601", DateOfBirth = new DateTime(1991, 4, 12), Address = "987 Cedar Ln", Position = "Accountant", DepartmentId = 3, HireDate = new DateTime(2021, 9, 1), Status = EmploymentStatus.OnLeave, EmergencyContact = "Carlos Martinez", EmergencyPhone = "555-0602", CreatedAt = DateTime.UtcNow },
            new Employee { Id = 7, FirstName = "Robert", LastName = "Taylor", Email = "robert.taylor@company.com", Phone = "555-0701", DateOfBirth = new DateTime(1989, 12, 3), Address = "147 Birch St", Position = "Sales Manager", DepartmentId = 4, HireDate = new DateTime(2018, 5, 20), Status = EmploymentStatus.Active, EmergencyContact = "Mary Taylor", EmergencyPhone = "555-0702", CreatedAt = DateTime.UtcNow },
            new Employee { Id = 8, FirstName = "Amanda", LastName = "Anderson", Email = "amanda.anderson@company.com", Phone = "555-0801", DateOfBirth = new DateTime(1993, 8, 7), Address = "258 Spruce Ave", Position = "Junior Developer", DepartmentId = 1, HireDate = new DateTime(2023, 1, 10), Status = EmploymentStatus.Active, EmergencyContact = "James Anderson", EmergencyPhone = "555-0802", CreatedAt = DateTime.UtcNow }
        );

        // Seed candidates
        modelBuilder.Entity<Candidate>().HasData(
            new Candidate { Id = 1, FirstName = "Alex", LastName = "Thompson", Email = "alex.thompson@email.com", Phone = "555-1001", Position = "Software Engineer", Status = CandidateStatus.Interview, ApplicationDate = DateTime.UtcNow.AddDays(-15), Notes = "Strong technical background", InterviewScore = 85, InterviewDate = DateTime.UtcNow.AddDays(-5), CreatedAt = DateTime.UtcNow },
            new Candidate { Id = 2, FirstName = "Maria", LastName = "Garcia", Email = "maria.garcia@email.com", Phone = "555-1002", Position = "Marketing Specialist", Status = CandidateStatus.Applied, ApplicationDate = DateTime.UtcNow.AddDays(-7), Notes = "Excellent communication skills", CreatedAt = DateTime.UtcNow },
            new Candidate { Id = 3, FirstName = "James", LastName = "Lee", Email = "james.lee@email.com", Phone = "555-1003", Position = "Data Analyst", Status = CandidateStatus.Offered, ApplicationDate = DateTime.UtcNow.AddDays(-30), Notes = "PhD in Statistics", InterviewScore = 92, InterviewDate = DateTime.UtcNow.AddDays(-10), CreatedAt = DateTime.UtcNow },
            new Candidate { Id = 4, FirstName = "Lisa", LastName = "White", Email = "lisa.white@email.com", Phone = "555-1004", Position = "UX Designer", Status = CandidateStatus.Screening, ApplicationDate = DateTime.UtcNow.AddDays(-3), Notes = "Portfolio looks promising", CreatedAt = DateTime.UtcNow },
            new Candidate { Id = 5, FirstName = "Kevin", LastName = "Harris", Email = "kevin.harris@email.com", Phone = "555-1005", Position = "Project Manager", Status = CandidateStatus.Hired, ApplicationDate = DateTime.UtcNow.AddDays(-45), Notes = "10 years experience", InterviewScore = 88, InterviewDate = DateTime.UtcNow.AddDays(-20), CreatedAt = DateTime.UtcNow }
        );

        // Seed salaries
        modelBuilder.Entity<Salary>().HasData(
            new Salary { Id = 1, EmployeeId = 1, Amount = 95000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Annual raise", Bonus = 5000, Benefits = "Health, Dental, 401k", CreatedAt = DateTime.UtcNow },
            new Salary { Id = 2, EmployeeId = 2, Amount = 75000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Annual raise", Bonus = 3000, Benefits = "Health, Dental, Vision", CreatedAt = DateTime.UtcNow },
            new Salary { Id = 3, EmployeeId = 3, Amount = 82000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Performance bonus", Bonus = 4000, Benefits = "Health, 401k", CreatedAt = DateTime.UtcNow },
            new Salary { Id = 4, EmployeeId = 4, Amount = 65000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Starting salary", Bonus = 2000, Benefits = "Health, Dental", CreatedAt = DateTime.UtcNow },
            new Salary { Id = 5, EmployeeId = 5, Amount = 98000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Promotion", Bonus = 6000, Benefits = "Health, Dental, Vision, 401k", CreatedAt = DateTime.UtcNow },
            new Salary { Id = 6, EmployeeId = 6, Amount = 70000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Annual raise", Bonus = 3500, Benefits = "Health, Dental", CreatedAt = DateTime.UtcNow },
            new Salary { Id = 7, EmployeeId = 7, Amount = 88000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Annual raise", Bonus = 5500, Benefits = "Health, Dental, Vision, 401k", CreatedAt = DateTime.UtcNow },
            new Salary { Id = 8, EmployeeId = 8, Amount = 62000, Currency = "USD", EffectiveDate = new DateTime(2024, 1, 1), Reason = "Starting salary", Bonus = 1500, Benefits = "Health", CreatedAt = DateTime.UtcNow }
        );

        // Seed equipment
        modelBuilder.Entity<Equipment>().HasData(
            new Equipment { Id = 1, Name = "MacBook Pro 16\"", Type = "Laptop", SerialNumber = "MBP2024001", EmployeeId = 1, Status = EquipmentStatus.Assigned, AssignedDate = new DateTime(2024, 1, 15), PurchasePrice = 2499, PurchaseDate = new DateTime(2024, 1, 10), Notes = "M3 Max, 32GB RAM", CreatedAt = DateTime.UtcNow },
            new Equipment { Id = 2, Name = "Dell XPS 15", Type = "Laptop", SerialNumber = "DXPS2024001", EmployeeId = 3, Status = EquipmentStatus.Assigned, AssignedDate = new DateTime(2024, 1, 20), PurchasePrice = 1899, PurchaseDate = new DateTime(2024, 1, 15), Notes = "i7, 16GB RAM", CreatedAt = DateTime.UtcNow },
            new Equipment { Id = 3, Name = "iPhone 15 Pro", Type = "Mobile", SerialNumber = "IP152024001", EmployeeId = 2, Status = EquipmentStatus.Assigned, AssignedDate = new DateTime(2024, 2, 1), PurchasePrice = 999, PurchaseDate = new DateTime(2024, 1, 25), CreatedAt = DateTime.UtcNow },
            new Equipment { Id = 4, Name = "LG UltraWide Monitor", Type = "Monitor", SerialNumber = "LGM2024001", Status = EquipmentStatus.Available, PurchasePrice = 599, PurchaseDate = new DateTime(2024, 2, 10), Notes = "34 inch, 5K resolution", CreatedAt = DateTime.UtcNow },
            new Equipment { Id = 5, Name = "Lenovo ThinkPad", Type = "Laptop", SerialNumber = "LTP2024001", EmployeeId = 5, Status = EquipmentStatus.Assigned, AssignedDate = new DateTime(2024, 1, 18), PurchasePrice = 1599, PurchaseDate = new DateTime(2024, 1, 12), CreatedAt = DateTime.UtcNow },
            new Equipment { Id = 6, Name = "iPad Air", Type = "Tablet", SerialNumber = "IPA2024001", Status = EquipmentStatus.Available, PurchasePrice = 599, PurchaseDate = new DateTime(2024, 3, 1), CreatedAt = DateTime.UtcNow },
            new Equipment { Id = 7, Name = "Dell Monitor 27\"", Type = "Monitor", SerialNumber = "DM272024001", EmployeeId = 8, Status = EquipmentStatus.Assigned, AssignedDate = new DateTime(2024, 1, 25), PurchasePrice = 349, PurchaseDate = new DateTime(2024, 1, 20), CreatedAt = DateTime.UtcNow },
            new Equipment { Id = 8, Name = "HP Printer", Type = "Printer", SerialNumber = "HPP2024001", Status = EquipmentStatus.Available, PurchasePrice = 299, PurchaseDate = new DateTime(2024, 2, 15), Notes = "Color LaserJet", CreatedAt = DateTime.UtcNow }
        );
    }
}
