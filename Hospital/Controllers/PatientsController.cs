using Microsoft.AspNetCore.Mvc;
using Hospital.Services;
using Hospital.Exceptions;
using Hospital.DTOs;

namespace Hospital.Controllers;

[ApiController]
[Route("[controller]")]
public class PatientsController(IDbService dbService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllPatients([FromQuery] string? search = null)
    {
        return Ok(await dbService.GetAllPatients(search));
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed([FromRoute] string pesel, [FromBody] AssignBedDto dto)
    {
        try
        {
            await dbService.AssignBed(pesel, dto);
            return Created();
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}