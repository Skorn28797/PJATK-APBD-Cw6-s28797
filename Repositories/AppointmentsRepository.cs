using Microsoft.Data.SqlClient;
using MojSystemMedyczny.Models;

namespace MojSystemMedyczny.Repositories;

public class AppointmentsRepository : IAppointmentsRepository
{
    private readonly IConfiguration _configuration;

    public AppointmentsRepository(IConfiguration configuration)
    {
        _configuration = configuration;
    }


    public async Task<int> CreateAppointmentAsync(AppointmentRequest request)
    {
        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));


        const string sql = """
                           INSERT INTO Appointments (IdPatient, IdDoctor, AppointmentDate, Status, Reason)
                           OUTPUT INSERTED.IdAppointment
                           VALUES (@IdPatient, @IdDoctor, @AppointmentDate, 'Scheduled', @Reason)
                           """;

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@IdPatient", request.IdPatient);
        command.Parameters.AddWithValue("@IdDoctor", request.IdDoctor);
        command.Parameters.AddWithValue("@AppointmentDate", request.AppointmentDate);
        command.Parameters.AddWithValue("@Reason", request.Reason);
        
        await connection.OpenAsync();
        
        
        //exek skalar zwroci pierwsaz kolumen poierwszego wiersza wiec id z outputa

        var result = await command.ExecuteScalarAsync();
        return Convert.ToInt32(result);

    }



    public async Task<IEnumerable<object>> GetAppointmentsAsync(DateTime? date = null)
    {
        var appointments = new List<object>();
        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));


        var query = """
                    SELECT a.IdAppointment, a.AppointmentDate, a.Status, a.Reason, p.FirstName + ' ' + p.LastName as PatientName,
                    d.FirstName + ' ' + d.LastName as DoctorName
                    FROM Appointments a
                    JOIN Patients p ON a.IdPatient = p.IdPatient
                    JOIN Doctors d ON a.IdDoctor = d.IdDoctor
                    """;

        if (date.HasValue) query += " WHERE CAST(a.AppointmentDate AS DATE) = @date";

        using var command = new SqlCommand(query, connection);

        if (date.HasValue) command.Parameters.AddWithValue("@date", date.Value.Date);
        
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            appointments.Add(new
            {
                Id =  reader.GetInt32(0),
                Date = reader.GetDateTime(1),
                Status = reader.GetString(2),
                Reason = reader.GetString(3),
                Patient = reader.GetString(4),
                Doctor = reader.GetString(5)
            });
        }
        return appointments;

        
    }


    public async Task<bool> UpdateAppointmentStatusAsync(int id, string status, string? notes)
    {
        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        const string sql = "UPDATE Appointments SET Status = @status, InternalNotes = @notes WHERE IdAppointment = @id";
        
        using var command = new SqlCommand(sql, connection);
        
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@status", status);
        command.Parameters.AddWithValue("@notes", (object?)notes ?? DBNull.Value);
        
        
        await connection.OpenAsync();
        return await command.ExecuteNonQueryAsync() > 0;
        
        
    }


    public async Task<bool> DeleteAppointmentAsync(int id)
    {
        using var connection = new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

        //nie usuwanie tych co juz sie odbyly wizyt
        const string sql = "DELETE FROM Appointments WHERE IdAppointment = @id AND Status != 'Completed'";
        using var comamnd = new SqlCommand(sql, connection);
        
        comamnd.Parameters.AddWithValue("@id", id);
        
        await connection.OpenAsync();
        return await comamnd.ExecuteNonQueryAsync() > 0;
        
        
    }
    
    
    
    
    
    
    
    
    
    



}