using Lavrova_LR2.Services;
using Lavrova_LR2.Models;
using Lavrova_LR2.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lavrova_LR2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TheatresController : ControllerBase
{
    private readonly TheatreService _theatreService;

    public TheatresController(TheatreService theatreService)
    {
        _theatreService = theatreService;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var theatres = await _theatreService.GetAllAsync();
        return Ok(theatres);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TheatreResponse>> GetById(Guid id)
    {
        var theatre = await _theatreService.GetByIdAsync(id); // возвращает Theatre с Performances
        if (theatre == null)
            return NotFound($"Theatre with ID {id} not found");

        var response = new TheatreResponse(
            theatre.Id,
            theatre.Name,
            theatre.Address,
            theatre.Performances.Select(p => p.Title).ToList(), // список названий
            theatre.Performances.Sum(p => p.RegisteredCount)     // сумма зарегистрировавшихся
        );

        return Ok(response);
    }


    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] TheatreRequest request)
    {
        var theatreId = await _theatreService.CreateTheatre(
            request.Name,
            request.Address
        );

        return Ok(theatreId);
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Guid>> Update(Guid id, [FromBody] TheatreRequest request)
    {
        try
        {
            var theatreId = await _theatreService.UpdateTheatre(
                id,
                request.Name,
                request.Address
            );

            return Ok(theatreId);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            await _theatreService.DeleteTheatre(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // Поиск театров по постановке
    [HttpGet("performance/{title}")]
    public async Task<ActionResult<List<TheatreResponse>>> GetByPerformance(string title)
    {
        var theatres = await _theatreService.GetTheatresByPerformance(title);

        var response = theatres.Select(t => new TheatreResponse(
            t.Id,
            t.Name,
            t.Address,
            t.Performances.Select(p => p.Title).ToList(),
            t.Popularity
        )).ToList();

        return Ok(response);
    }
}
