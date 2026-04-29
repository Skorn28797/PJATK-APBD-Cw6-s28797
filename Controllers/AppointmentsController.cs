using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MojSystemMedyczny.Models;
using MojSystemMedyczny.Repositories;

namespace MojSystemMedyczny.Controllers;

[Route("api/[controller]")]
[ApiController]

public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentsRepository _repository;
    
    public AppointmentsController(IAppointmentsRepository repository)
    {
        _repository = repository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAppointment([FromBody] AppointmentRequest request)
    {

        if (request.AppointmentDate < DateTime.Now)
        {
            return BadRequest("Data wizyty nie może być z przeszłosći.");
        }

        try
        {
            var id = await _repository.CreateAppointmentAsync(request);

            return CreatedAtAction(nameof(CreateAppointment), new { id = id }, new { id, request });

        }
        catch (SqlException ex) when (ex.Number == 547) //error z klcuzem obcym w sql serwer
        {
            return BadRequest("Błąd: Poprawny IdPatient lub IdDoctor nie istnieje w bazie.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Błąd serwera: {ex.Message}");
        }
        
        
    }



    [HttpGet]
    public async Task<IActionResult> GetAppointments([FromQuery] DateTime? date) =>
        Ok(await _repository.GetAppointmentsAsync(date));


    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status, [FromQuery] string? notes)
    {
        var success = await _repository.UpdateAppointmentStatusAsync(id, status, notes);
        return success ? NoContent() : NotFound("Wizyta nie istnieje");
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _repository.DeleteAppointmentAsync(id);
        return success ? NoContent() : BadRequest("Nie można usunąć wizyty (nie istnieje lub nie jest zakończona).");
    }
    
}