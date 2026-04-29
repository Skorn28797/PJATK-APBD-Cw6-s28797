using Microsoft.AspNetCore.Mvc;
using MojSystemMedyczny.Repositories;

namespace MojSystemMedyczny.Controllers;

[Route("api/[controller]")]
[ApiController]

public class DoctorsController : ControllerBase
{
    private readonly IDoctorsRepository _repository;
    
    //wstrzykniecie repo przez kontruktora
    public DoctorsController(IDoctorsRepository repository)
    {
        _repository = repository;
    }


    [HttpGet]
    public async Task<IActionResult> GetDoctors([FromQuery] string? specialization)
    {
        
        //logika z joinem
        var doctors = await _repository.GetDoctorsAsync(specialization);
        return Ok(doctors);
    }
    
}