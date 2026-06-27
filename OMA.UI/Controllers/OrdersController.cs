using Microsoft.AspNetCore.Mvc;
using OMA.BLL.Abstract;
using OMA.BLL.DTOs;

namespace OMA.UI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _orderService.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _orderService.GetByIdAsync(id);
        return order == null ? NotFound() : Ok(order);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId) =>
        Ok(await _orderService.GetByUserAsync(userId));

    [HttpPost("{userId}")]
    public async Task<IActionResult> Create(int userId, [FromBody] OrderCreateDto dto)
    {
        try
        {
            var order = await _orderService.CreateAsync(userId, dto);
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest req)
    {
        var result = await _orderService.UpdateStatusAsync(id, req.Status);
        return result ? NoContent() : NotFound();
    }
}

public record UpdateStatusRequest(string Status);
