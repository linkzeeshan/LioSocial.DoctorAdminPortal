using LioSocial.DoctorAdminPortal.Models;
namespace LioSocial.DoctorAdminPortal.Services;
public interface IPortalMockDataService
{
    IReadOnlyList<MetricCard> DoctorMetrics(); IReadOnlyList<DoctorServiceVm> Services(); IReadOnlyList<AppointmentVm> Appointments(); IReadOnlyList<ConversationVm> Conversations(); IReadOnlyList<SessionReportVm> SessionReports(); IReadOnlyList<AvailabilitySlotVm> Availability(); DoctorProfileVm DoctorProfile();
    IReadOnlyList<MetricCard> AdminMetrics(); IReadOnlyList<ManagedDoctorVm> Doctors(); IReadOnlyList<ManagedUserVm> Users(); IReadOnlyList<ModerationVm> Moderation(); IReadOnlyList<AdminReportVm> AdminReports();
    IReadOnlyList<MetricCard> SuperAdminMetrics(); IReadOnlyList<SystemSettingVm> Settings(); IReadOnlyList<PermissionVm> Permissions(); IReadOnlyList<AuditLogVm> AuditLogs();
}
