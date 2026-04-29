namespace MojSystemMedyczny.Models;

public class DoctorDTO
{
    public int IdDoctor { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string LicenceNumber { get; set; } = string.Empty;
    public string SpecializationName { get; set; } = string.Empty;
}