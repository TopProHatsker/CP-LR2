using Lavrova_LR2.Services;
using Lavrova_LR2.Models;
using Lavrova_LR2.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Lavrova_LR2.Controllers;


[ApiController]
[Route("api/[controller]")]
public class PerformancesController : ControllerBase
{
    private readonly PerformanceService _performanceService;

    public PerformancesController(PerformanceService performanceService)
    {
        _performanceService = performanceService;
    }

    // ---------------------------------------------------------
    // GET ALL
    // ---------------------------------------------------------
    [HttpGet]
    public async Task<ActionResult<List<PerformanceResponse>>> GetAll()
    {
        var performances = await _performanceService.GetAllPerformances();

        var response = performances
            .Select(p => new PerformanceResponse(
                p.Id,
                p.Title,
                p.Description,
                p.Genre,
                p.RegisteredCount,    // ← теперь RegisteredCount выводится
                p.Theatre.Name,
                p.Contact,
                p.StartTime,
                p.DurationMinutes
            ))
            .ToList();

        return Ok(response);
    }

    // ---------------------------------------------------------
    // GET BY ID
    // ---------------------------------------------------------
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PerformanceResponse>> GetById(Guid id)
    {
        var perf = await _performanceService.GetPerformanceById(id);
        if (perf == null)
            return NotFound($"Performance with ID {id} not found.");

        var response = new PerformanceResponse(
            perf.Id,
            perf.Title,
            perf.Description,
            perf.Genre,
            perf.RegisteredCount,  // ← RegisteredCount
            perf.Theatre.Name,
            perf.Contact,
            perf.StartTime,
            perf.DurationMinutes
        );

        return Ok(response);
    }

    // ---------------------------------------------------------
    // CREATE
    // ---------------------------------------------------------
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] PerformanceRequest request)
    {
        var perfId = await _performanceService.CreatePerformance(
            request.Title,
            request.Description,
            request.Genre,
            request.TheatreId,
            request.Contact,
            request.StartTime,
            request.DurationMinutes
        );

        return Ok(perfId);
    }

    // ---------------------------------------------------------
    // UPDATE (для редактирования основных данных)
    // ---------------------------------------------------------
    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Guid>> Update(Guid id, [FromBody] DateTime startTime)
    {
        try
        {
            var perfId = await _performanceService.UpdatePerformance(
                id,
                startTime
            );

            return Ok(perfId);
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

    // ---------------------------------------------------------
    // UPDATE RegisteredCount (только для авторизованных пользователей)
    // ---------------------------------------------------------
    [Authorize]
    [HttpPut("{id:guid}/register")]
    public async Task<ActionResult> UpdateRegisteredCount(Guid id, [FromBody] UpdateRegisteredCountRequest request)
    {
        if (request.RegisteredCount < 0)
            return BadRequest("Количество зарегистрировавшихся не может быть отрицательным.");

        var success = await _performanceService.UpdateRegisteredCountAsync(id, request.RegisteredCount);
        if (!success) return NotFound("Выступление не найдено.");

        return Ok("Количество зарегистрировавшихся обновлено.");
    }

    // ---------------------------------------------------------
    // DELETE
    // ---------------------------------------------------------
    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        try
        {
            await _performanceService.DeletePerformance(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // ---------------------------------------------------------
    // FIND BY THEATRE NAME
    // ---------------------------------------------------------
    [HttpGet("theatre/{theatreName}")]
    public async Task<ActionResult<List<PerformanceResponse>>> GetByTheatre(string theatreName)
    {
        var performances = await _performanceService.GetPerformancesByTheatre(theatreName);

        var response = performances.Select(p => new PerformanceResponse(
            p.Id,
            p.Title,
            p.Description,
            p.Genre,
            p.RegisteredCount,   // ← RegisteredCount
            p.Theatre.Name,
            p.Contact,
            p.StartTime,
            p.DurationMinutes
        )).ToList();

        return Ok(response);
    }
}
