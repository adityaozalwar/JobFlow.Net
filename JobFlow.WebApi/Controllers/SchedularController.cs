
using System.ComponentModel.DataAnnotations;
using JobFlow.Application.DTOs;
using JobFlow.Application.Interfaces.IService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobFlow.WebApi.Controllers;

[Authorize]
[ApiController]
[Route("api/schedulejobs")]
public class SchedularController : ControllerBase
{
    private readonly IScheduledJobService _service;

    public SchedularController(IScheduledJobService service)
    {
        _service = service;
    }

    private string? GetUserId()
    {
        return User.FindFirst("sub")?.Value;
    }

    // GET: api/schedulejobs
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        string? userId = GetUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var jobs = await _service.GetAllAsync(userId, ct);

        return Ok(ApiResponse.Ok("Jobs retrieved", jobs));
    }

    // GET: api/schedulejobs/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        string? userId = GetUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var job = await _service.GetByIdAsync(id, userId, ct);

        if (job == null)
        {
            return NotFound(ApiResponse.Fail(404, "Job not found"));
        }

        return Ok(ApiResponse.Ok("Job retrieved", job));
    }

    // POST: api/schedulejobs
    [HttpPost]
    public async Task<IActionResult> Create( CreateScheduleJobRequest request, CancellationToken ct)
    {
        string? userId = GetUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var job = await _service.CreateAsync(request, userId, ct);

            return Ok(ApiResponse.Ok("Job created", job));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse.Fail(400, ex.Message));
        }
    }

    // PUT: api/schedulejobs/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateScheduleJobRequest request, CancellationToken ct)
    {
        string? userId = GetUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var job = await _service.UpdateAsync(id, request, userId, ct);

            if (job == null)
            {
                return NotFound(ApiResponse.Fail(404, "Job not found"));
            }

            return Ok(ApiResponse.Ok("Job updated", job));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse.Fail(400, ex.Message));
        }
    }

    // DELETE: api/schedulejobs/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        string? userId = GetUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        var job = await _service.GetByIdAsync(id, userId, ct);

        if (job == null)
        {
            return NotFound(ApiResponse.Fail(404, "Job not found"));
        }

        await _service.DeleteAsync(id, userId, ct);

        return Ok(ApiResponse.Ok("Job deleted"));
    }

    // PATCH: api/schedulejobs/{id}/activate
    [HttpPatch("{id:int}/activate")]
    public async Task<IActionResult> Activate(int id, CancellationToken ct)
    {
        return await SetActive(id, true, ct);
    }

    // PATCH: api/schedulejobs/{id}/deactivate
    [HttpPatch("{id:int}/deactivate")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
    {
        return await SetActive(id, false, ct);
    }

    // Activate or deactivate job
    private async Task<IActionResult> SetActive(
        int id,
        bool isActive,
        CancellationToken ct)
    {
        string? userId = GetUserId();

        if (string.IsNullOrEmpty(userId))
        {
            return Unauthorized();
        }

        try
        {
            var job = await _service.SetActiveAsync(id, isActive, userId, ct);

            if (job == null)
            {
                return NotFound(ApiResponse.Fail(404, "Job not found"));
            }

            if (isActive)
            {
                return Ok(ApiResponse.Ok("Job activated"));
            }

            return Ok(ApiResponse.Ok("Job deactivated"));
        }
        catch (ValidationException ex)
        {
            return BadRequest(ApiResponse.Fail(400, ex.Message));
        }
    }
}
