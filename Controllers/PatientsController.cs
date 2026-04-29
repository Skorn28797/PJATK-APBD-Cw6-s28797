using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using MojSystemMedyczny.Repositories;

namespace MojSystemMedyczny.Controllers;


[Route("api/[controller]")]
[ApiController]


public class PatientsController : ControllerBase
{
    
    private readonly IPatientsRepository _repository;
    
    public PatientsController(IPatientsRepository repository) => _repository = repository;

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? lastName)
    {
        var result = await _repository.GetPatientsAsync(lastName);
        return Ok(result);
    }

















}