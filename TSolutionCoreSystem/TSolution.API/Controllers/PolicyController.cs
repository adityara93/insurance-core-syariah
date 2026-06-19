using Microsoft.AspNetCore.Mvc;
using TSolution.Api.Models;
using TSolution.Application.DTOs;
using TSolution.Application.Interfaces;

namespace TSolution.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolicyController : ControllerBase
{
    private readonly IPolicyService _service;

    public PolicyController(IPolicyService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(PolicyDto dto)
    {
        var id = await _service.CreatePolicyAsync(dto);

        return Ok(ApiResponse<object>.Ok(new { PolicyId = id }, "Policy created"));
    }
}