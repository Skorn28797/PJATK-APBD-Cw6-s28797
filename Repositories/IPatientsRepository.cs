using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public interface IPatientsRepository
{
    Task<IEnumerable<Patient>> GetPatientsAsync(string? lastName = null);
}