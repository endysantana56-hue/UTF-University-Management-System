using Backend.Module.Role.Dtos;
using Backend.Module.Role.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Module.Role.Controllers;

/// <summary>
/// Expone los roles disponibles para el registro.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
public class RoleController(RoleServices roleServices) : ControllerBase
{
    private readonly RoleServices _roleServices = roleServices;

    [HttpGet("GetAll")]
    [AllowAnonymous]
    public async Task<ActionResult<List<RoleResponseDtos>>> GetAll()
    {
        return Ok(await _roleServices.GetAll());
    }
}
