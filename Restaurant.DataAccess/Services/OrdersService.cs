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

            foreach(var orderItem in order.OrderItems)
            {
                if (orderItem.Quantity < 1 || orderItem.Quantity > 20)
                {
                    throw new InvalidOperationException("Quantity must be between 1 and 20.");
                }

                var menuItem = await _context.MenuItems.FirstOrDefaultAsync(m => m.Id == orderItem.MenuItemId);

                if (menuItem is null)
                {
                    throw new EntityNotFoundException($"MenuItem with id {orderItem.MenuItemId} was not found.");
                }

                orderItem.UnitPrice = menuItem.Price;
            }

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

            var isValidTransition = (order.Status, newStatus) switch
            {
                (OrderStatus.Submitted, OrderStatus.Accepted) => true,
                (OrderStatus.Accepted, OrderStatus.Ready) => true,
                (OrderStatus.Ready, OrderStatus.Served) => true,
                _ => false
            };

            if (!isValidTransition)
            {
                throw new InvalidOperationException($"Cannot transition order status from '{order.Status}' to '{newStatus}'.");
            }

            order.Status = newStatus;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to modify order status.", ex);
            }


        }

        public async Task<IReadOnlyCollection<Order>> GetAllOrdersAsync()
        {
            var query = _context.Orders;

            return await query.ToListAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders.Include(o => o.TableSession).ThenInclude(ts => ts.Table)
                                                .Include(o => o.OrderItems).ThenInclude(oi => oi.MenuItem).FirstOrDefaultAsync(o => o.Id == id);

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
