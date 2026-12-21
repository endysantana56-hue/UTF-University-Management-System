using Backend.Module.Materia.Dtos;
using Backend.Module.Materia.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Backend.Module.Materia.Controllers;

/// <summary>
/// Expone los endpoints HTTP para administrar materias.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class MateriaController(MateriaServices materiaServices) : ControllerBase
{
    private readonly MateriaServices _materiaServices = materiaServices;

    [HttpGet("GetAll")]
    public async Task<ActionResult<List<MateriaResponseDtos>>> GetAll()
    {
        return Ok(await _materiaServices.GetAll());
    }

    [HttpGet("GetById/{id:int}")]
    public async Task<ActionResult<MateriaResponseDtos>> GetById(int id)
    {
        return Ok(await _materiaServices.GetById(id));
    }

    [HttpPost("Create")]
    [Authorize(Roles = "Profesor")]
    public async Task<ActionResult<MateriaResponseDtos>> Create(MateriaRequestDtos request)
    {
        var materia = await _materiaServices.Create(request);
        return CreatedAtAction(nameof(GetById), new { id = materia.Id }, materia);
    }

    [HttpPut("Update/{id:int}")]
    [Authorize(Roles = "Profesor")]
    public async Task<ActionResult<MateriaResponseDtos>> Update(
        int id,
        MateriaRequestDtos request)
    {
        return Ok(await _materiaServices.Update(id, request));
    }

    [HttpDelete("Delete/{id:int}")]
    [Authorize(Roles = "Profesor")]
    public async Task<IActionResult> Delete(int id)
    {
        await _materiaServices.Delete(id);
        return NoContent();
    }

    [HttpPost("Enroll/{id:int}")]
    [Authorize(Roles = "Estudiante")]
    public async Task<IActionResult> Enroll(int id)
    {
        var uuidClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(uuidClaim, out var uuid))
        {
            return Unauthorized();
        }

        await _materiaServices.Enroll(id, uuid);
        return NoContent();
    }
}
