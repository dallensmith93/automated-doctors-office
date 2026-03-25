using MedicalOffice.Application.Doctors;
using Microsoft.AspNetCore.Mvc;

namespace MedicalOffice.Api.Controllers;

[ApiController]
[Route("api/doctors")]
public sealed class DoctorsController(
    IDoctorQueryService doctorQueryService,
    IDoctorGenerationService doctorGenerationService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(DoctorListResult), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorListResult>> GetDoctors([FromQuery] DoctorListQuery query, CancellationToken cancellationToken)
    {
        var result = await doctorQueryService.GetDoctorsAsync(query, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(DoctorDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DoctorDetailDto>> GetDoctor([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var doctor = await doctorQueryService.GetDoctorAsync(id, cancellationToken);
        return doctor is null ? NotFound() : Ok(doctor);
    }

    [HttpPost("generate")]
    [ProducesResponseType(typeof(DoctorGenerationResult), StatusCodes.Status200OK)]
    public async Task<ActionResult<DoctorGenerationResult>> GenerateDoctors(
        [FromBody] DoctorGenerationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await doctorGenerationService.GenerateAsync(request, cancellationToken);
        return Ok(result);
    }
}
