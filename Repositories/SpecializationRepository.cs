using Microsoft.Data.SqlClient;
using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public class SpecializationRepository : ISpecializationRepository
{
    private readonly IConfiguration _configuration;

    public SpecializationRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }


    public async Task<IEnumerable<Specialization>> GetSpecializationsAsync()
    {
        var result = new List<Specialization>();
        
        //wziecie connection stringa
        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        using var command = new SqlCommand("SELECT IdSpecialization, Name FROM Specializations", connection);
        
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();


        while (await reader.ReadAsync())
        {
            result.Add(new Specialization
            {
                IdSpecialization = reader.GetInt32(reader.GetOrdinal("IdSpecialization")),
                Name = reader.GetString(reader.GetOrdinal("Name"))
            });
            
            
        }
        
        return result;




    }




}