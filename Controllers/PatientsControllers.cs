using APBD_DatabaseFirst.DTOs;
using APBD_DatabaseFirst.Exceptions;
using APBD_DatabaseFirst.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_DatabaseFirst.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PatientsController(IDbService dbService) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> GetPatients([FromQuery] string? search)
    {
        try
        {
            var patients = await dbService.GetAllPatients(search);
            return Ok(patients);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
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
            return Content(e.Message, "text/plain");
        }
    }
}