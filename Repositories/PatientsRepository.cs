using Microsoft.Data.SqlClient;
using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public class PatientsRepository : IPatientsRepository
{
    private readonly IConfiguration _configuration;

    public PatientsRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }


    public async Task<IEnumerable<Patient>> GetPatientsAsync(string? lastName = null)
    {
        var patients = new List<Patient>();
        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));


        var query = "SELECT IdPatient, FirstName, LastName, Email, PhoneNumber, DateOfBirth, IsActive FROM Patients";
        
        
        //budowansko klauzuli where
        if (!string.IsNullOrWhiteSpace(lastName))
        {
            query += " WHERE LastName LIKE @lastName + '%'";
        }

        using var command = new SqlCommand(query, connection);

        if (!string.IsNullOrWhiteSpace(lastName))
        {
            command.Parameters.AddWithValue("@lastName", lastName);
        }
        
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            patients.Add(new Patient
            {
                IdPatient = reader.GetInt32(0),
                FirstName = reader.GetString(1),
                LastName = reader.GetString(2),
                Email = reader.GetString(3),
                PhoneNumber = reader.GetString(4),
                DateOfBirth = reader.GetDateTime(5),
                IsActive = reader.GetBoolean(6)
            });
            
            
        }
        
        return patients;
        
        
    }
    


}