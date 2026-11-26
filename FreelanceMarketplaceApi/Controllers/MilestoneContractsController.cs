using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FreelanceMarketplaceApi.DTOs;
using FreelanceMarketplaceApi.Exceptions;
using FreelanceMarketplaceApi.Services;

namespace FreelanceMarketplaceApi.Controllers;

[ApiController]
[Route("api/milestone-contracts")]
public class MilestoneContractsController : ControllerBase
{
    private readonly IMilestoneService _milestoneService;

    public MilestoneContractsController(IMilestoneService milestoneService)
    {
        _milestoneService = milestoneService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MilestoneResponseDto>>> GetAll()
    {
        var milestones = await _milestoneService.GetAllAsync();
        return Ok(milestones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MilestoneResponseDto>> GetById(string id)
    {
        try
        {
            var milestone = await _milestoneService.GetByIdAsync(id);
            return Ok(milestone);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<IEnumerable<MilestoneResponseDto>>> GetByProject(string projectId)
    {
        var milestones = await _milestoneService.GetByProjectIdAsync(projectId);
        return Ok(milestones);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<MilestoneResponseDto>> Create([FromBody] CreateMilestoneDto dto)
    {
        try
        {
            var created = await _milestoneService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<MilestoneResponseDto>> Update(string id, [FromBody] UpdateMilestoneDto dto)
    {
        try
        {
            var updated = await _milestoneService.UpdateAsync(id, dto);
            return Ok(updated);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            await _milestoneService.DeleteAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    // =========================================================================
    // Бізнес-задача 2: Фінансування етапу та замороження коштів (Escrow)
    // =========================================================================
    [HttpPost("{id}/fund")]
    [Authorize]
    public async Task<ActionResult<MilestoneResponseDto>> Fund(string id)
    {
        try
        {
            var result = await _milestoneService.FundMilestoneAsync(id);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // =========================================================================
    // Здача роботи на перевірку виконавцем
    // =========================================================================
    [HttpPost("{id}/submit-work")]
    [Authorize]
    public async Task<ActionResult<MilestoneResponseDto>> SubmitWork(string id, [FromBody] SubmitWorkDto dto)
    {
        try
        {
            var result = await _milestoneService.SubmitWorkAsync(id, dto.RepositoryUrl);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // =========================================================================
    // Бізнес-задача 3: Прийом результатів роботи та виплата винагороди (-10% комісії)
    // =========================================================================
    [HttpPost("{id}/approve-and-release")]
    [Authorize]
    public async Task<ActionResult<ApproveMilestoneResultDto>> ApproveAndRelease(string id)
    {
        try
        {
            var result = await _milestoneService.ApproveAndReleaseAsync(id);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (BusinessRuleException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
