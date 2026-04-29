using Microsoft.AspNetCore.Mvc;
using MojSystemMedyczny.Repositories;

namespace MojSystemMedyczny.Controllers;

[Route("api/[controller]")]
[ApiController]

public class SpecializationsController : ControllerBase
{
    private readonly ISpecializationRepository _specializationRepository;

    public SpecializationsController(ISpecializationRepository specializationRepository)
    {
        _specializationRepository = specializationRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetSpecializations()
    {
        var specializations = await _specializationRepository.GetSpecializationsAsync();
        return Ok(specializations);
    }
    
    
    
    
    
    
}