using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public interface IDoctorsRepository
{
    Task<IEnumerable<DoctorDTO>> GetDoctorsAsync(string? specialization = null);
}