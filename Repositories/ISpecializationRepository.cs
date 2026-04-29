using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public interface ISpecializationRepository
{
    Task<IEnumerable<Specialization>> GetSpecializationsAsync();
}