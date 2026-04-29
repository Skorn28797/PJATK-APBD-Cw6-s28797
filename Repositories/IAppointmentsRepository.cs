using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public interface IAppointmentsRepository
{
    Task<int> CreateAppointmentAsync(AppointmentRequest request);

    Task<IEnumerable<object>> GetAppointmentsAsync(DateTime? date = null);
    Task<bool> UpdateAppointmentStatusAsync(int id, string status, string? notes);
    Task<bool> DeleteAppointmentAsync(int id);
}