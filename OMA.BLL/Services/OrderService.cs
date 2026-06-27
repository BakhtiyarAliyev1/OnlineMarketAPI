using Microsoft.EntityFrameworkCore;
using OMA.BLL.Abstract;
using OMA.BLL.DTOs;
using OMA.DAL.Context;
using OMA.DAL.Entities;

namespace OMA.BLL.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<IEnumerable<OrderDto>> GetByUserAsync(int userId)
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Where(o => o.UserId == userId)
            .Select(o => MapToDto(o))
            .ToListAsync();
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _context.Orders
            .Include(o => o.User)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? null : MapToDto(order);
    }

    public async Task<OrderDto> CreateAsync(int userId, OrderCreateDto dto)
    {
        decimal total = 0;
        var items = new List<OrderItem>();

        foreach (var itemDto in dto.Items)
        {
            var product = await _context.Products.FindAsync(itemDto.ProductId)
                ?? throw new Exception($"Product {itemDto.ProductId} not found");

            if (product.Stock < itemDto.Quantity)
                throw new Exception($"Insufficient stock for {product.Name}");

            product.Stock -= itemDto.Quantity;
            var price = product.Price;
            total += price * itemDto.Quantity;

            items.Add(new OrderItem
            {
                ProductId = itemDto.ProductId,
                Quantity = itemDto.Quantity,
                UnitPrice = price
            });
        }

        var order = new Order
        {
            UserId = userId,
            Address = dto.Address,
            TotalAmount = total,
            OrderItems = items
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(order.Id))!;
    }

    public async Task<bool> UpdateStatusAsync(int id, string status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return false;
        order.Status = status;
        await _context.SaveChangesAsync();
        return true;
    }

    private static OrderDto MapToDto(Order o) => new()
    {
        Id = o.Id,
        OrderDate = o.OrderDate,
        Status = o.Status,
        TotalAmount = o.TotalAmount,
        Address = o.Address,
        UserId = o.UserId,
        UserFullName = o.User?.FullName,
        Items = o.OrderItems.Select(oi => new OrderItemDto
        {
            ProductId = oi.ProductId,
            ProductName = oi.Product?.Name,
            Quantity = oi.Quantity,
            UnitPrice = oi.UnitPrice
        }).ToList()
    };
}
