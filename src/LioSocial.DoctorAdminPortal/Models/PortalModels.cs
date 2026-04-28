namespace LioSocial.DoctorAdminPortal.Models;

public sealed record MetricCard(string Title, string Value, string Delta, string Icon, string Tone);
public sealed record DoctorServiceVm(Guid Id, string Name, string Description, decimal Price, string Currency, int DurationMinutes, bool IsActive, string ResponseTime, string[] Includes);
public sealed record AppointmentVm(Guid Id, string Patient, string Avatar, string Service, DateTime ScheduledAt, string Status, decimal Amount, string Channel);
public sealed record ConversationVm(Guid Id, string Patient, string Avatar, string LastMessage, DateTime LastMessageAt, int UnreadCount, string Status, string Mood);
public sealed record SessionReportVm(Guid Id, string Patient, DateTime Date, string MoodChange, string Summary, string Confidentiality, string Status);
public sealed record AvailabilitySlotVm(string Day, string Start, string End, bool Enabled);
public sealed record DoctorProfileVm(string Name, string Specialty, string Bio, string Country, string Languages, decimal Rating, int Reviews, string LicenseNo, string Education);
public sealed record ManagedDoctorVm(Guid Id, string Name, string Specialty, string Status, decimal Rating, int Appointments, decimal Revenue, string Verification);
public sealed record ManagedUserVm(Guid Id, string Name, string Username, string Status, string KycStatus, DateTime JoinedAt, string RiskLevel);
public sealed record ModerationVm(Guid Id, string Type, string Reporter, string Target, string Reason, string Priority, DateTime CreatedAt, string Status);
public sealed record AdminReportVm(string Title, string Value, string Description, string Status);
public sealed record SystemSettingVm(string Key, string Value, string Category, bool IsSensitive, string Description);
public sealed record PermissionVm(string Module, bool Doctor, bool Admin, bool SuperAdmin);
public sealed record AuditLogVm(DateTime Time, string Actor, string Action, string Entity, string Severity, string IpAddress);
