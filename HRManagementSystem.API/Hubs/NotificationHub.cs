using Microsoft.AspNetCore.SignalR;

namespace HRManagementSystem.API.Hubs;

public class NotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}

public static class NotificationMessages
{
    public const string EmployeeCreated = "EmployeeCreated";
    public const string EmployeeUpdated = "EmployeeUpdated";
    public const string EmployeeDeleted = "EmployeeDeleted";
    public const string CandidateCreated = "CandidateCreated";
    public const string CandidateUpdated = "CandidateUpdated";
    public const string CandidateConverted = "CandidateConverted";
    public const string EquipmentAssigned = "EquipmentAssigned";
    public const string EquipmentReturned = "EquipmentReturned";
    public const string SalaryCreated = "SalaryCreated";
    public const string DepartmentCreated = "DepartmentCreated";
    public const string DepartmentUpdated = "DepartmentUpdated";
    public const string AuditLogCreated = "AuditLogCreated";
    public const string Notification = "Notification";
}
