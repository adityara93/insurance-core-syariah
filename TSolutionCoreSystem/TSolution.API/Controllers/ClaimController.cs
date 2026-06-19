using Microsoft.AspNetCore.Mvc;
using TSolution.Api.Models;
using TSolution.Application.DTOs;
using TSolution.Application.Interfaces;

namespace TSolution.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClaimController : ControllerBase
{
    private readonly IClaimService _service;

    public ClaimController(IClaimService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Submit(ClaimDto dto)
    {
        var id = await _service.SubmitClaimAsync(dto);

        return Ok(ApiResponse<object>.Ok(new { ClaimId = id }, "Claim submitted"));
    }
}