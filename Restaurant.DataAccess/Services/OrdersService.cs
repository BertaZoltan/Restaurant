using Microsoft.EntityFrameworkCore;
using Restaurant.DataAccess.Exceptions;
using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Schema;

namespace Restaurant.DataAccess.Services
{
    internal class OrdersService : IOrdersService
    {
        private readonly RestaurantDbContext _context;

        public OrdersService(RestaurantDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Order order)
        {
            order.CreatedAt = DateTime.UtcNow;
            order.Status = OrderStatus.Submitted;

            try
            {
                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to create order.", ex);
            }
        }

        public async Task ChangeOrderStatusAsync(int id, OrderStatus newStatus)
        {
            var order = await GetOrderByIdAsync(id);

            order.Status = newStatus;

            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyCollection<Order>> GetAllOrdersAsync()
        {
            var query = _context.Orders;

            return await query.ToListAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id);

            if(order is null)
            {
                throw new EntityNotFoundException(nameof(Order));
            }

            return order;
        }

        public async Task RejectOrderAsync(int id, string reason)
        {
            var order = await GetOrderByIdAsync(id);

            if (order.Status == OrderStatus.Served)
            {
                throw new InvalidOperationException("A már felszolgált rendelést nem lehet elutasítani.");
            }

            order.RejectionReason = reason;

            order.Status = OrderStatus.Rejected;

            await _context.SaveChangesAsync();
        }
    }
}
