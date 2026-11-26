using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FreelanceMarketplaceApi.DTOs;
using FreelanceMarketplaceApi.Exceptions;
using FreelanceMarketplaceApi.Services;

namespace FreelanceMarketplaceApi.Controllers;

[ApiController]
[Route("api/freelancers")]
public class FreelancersController : ControllerBase
{
    private readonly IFreelancerService _freelancerService;

    public FreelancersController(IFreelancerService freelancerService)
    {
        _freelancerService = freelancerService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<FreelancerResponseDto>>> GetAll()
    {
        var freelancers = await _freelancerService.GetAllAsync();
        return Ok(freelancers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FreelancerResponseDto>> GetById(string id)
    {
        try
        {
            var freelancer = await _freelancerService.GetByIdAsync(id);
            return Ok(freelancer);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [HttpGet("verified")]
    public async Task<ActionResult<IEnumerable<FreelancerResponseDto>>> GetVerified()
    {
        var freelancers = await _freelancerService.GetVerifiedAsync();
        return Ok(freelancers);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<FreelancerResponseDto>> Create([FromBody] CreateFreelancerDto dto)
    {
        var created = await _freelancerService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<FreelancerResponseDto>> Update(string id, [FromBody] UpdateFreelancerDto dto)
    {
        try
        {
            var updated = await _freelancerService.UpdateAsync(id, dto);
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
            await _freelancerService.DeleteAsync(id);
            return NoContent();
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }
}
