using Microsoft.Data.SqlClient;
using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public class DoctorsRepository : IDoctorsRepository
{
    private readonly IConfiguration _configuration;

    public DoctorsRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<IEnumerable<DoctorDTO>> GetDoctorsAsync(string? specialization = null)
    {
        var doctors = new List<DoctorDTO>();
        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        
        //join sqlowy zlaczneie doktora ze specjalizacja

        var query = @"
            SELECT d.IdDoctor, d.FirstName, d.LastName, d.LicenseNumber, s.Name
            FROM Doctors d
            JOIN Specializations s ON d.IdSpecialization = s.IdSpecialization";


        if (!string.IsNullOrWhiteSpace(specialization))
        {
            query += " WHERE s.Name = @spec";
        }


        using var command = new SqlCommand(query, connection);

        if (!string.IsNullOrWhiteSpace(specialization))
        {
            command.Parameters.AddWithValue("@spec", specialization);
        }
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            doctors.Add(new DoctorDTO
            {
                IdDoctor = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                LicenceNumber =  reader.GetString(3),
                SpecializationName = reader.GetString(4)
            });
        }
        
        return doctors;
        

    }
    
}