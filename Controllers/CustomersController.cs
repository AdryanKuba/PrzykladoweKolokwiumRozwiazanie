using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TEMPLATEKOLOKWIUM.DTOs;
using TEMPLATEKOLOKWIUM.Exceptions;
using TEMPLATEKOLOKWIUM.Service;


namespace TEMPLATEKOLOKWIUM.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly IDbService _service;
    public CustomersController(IDbService service)
    {
        _service = service;
    }

    [Route("{id}/rentals")]
    [HttpGet]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var result = await _service.GetClientsAsync(id);
            return Ok(result);
        } catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    [Route("{id}/rentals")]
    [HttpPost]
    public async Task<IActionResult> CreateRental(
        [FromRoute] int id,
        [FromBody] CreateRentalDto dto
    )
    {
        try
        {
            await _service.CreateRental(id, dto);
                    return Created($"api/customers/{id}/rentals", dto);
        } catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}