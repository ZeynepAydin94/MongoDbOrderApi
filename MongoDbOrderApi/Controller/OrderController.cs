
using MongoDbOrderApi.Models;
using MongoDbOrderApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MongoDbOrderApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrdersController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll()
    {
        var orders = await _orderService.GetAllAsync();
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetById(string id)
    {
        var order = await _orderService.GetByIdAsync(id);

        if (order is null)
            return NotFound();

        return Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult> Create(Order order)
    {
        await _orderService.CreateAsync(order);
        return Ok(order);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(string id, Order order)
    {
        var existingOrder = await _orderService.GetByIdAsync(id);

        if (existingOrder is null)
            return NotFound();

        await _orderService.UpdateAsync(id, order);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id)
    {
        var existingOrder = await _orderService.GetByIdAsync(id);

        if (existingOrder is null)
            return NotFound();

        await _orderService.DeleteAsync(id);
        return NoContent();
    }
}