using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    public interface IOrdersService
    {
        Task<IReadOnlyCollection<Order>> GetAllOrdersAsync();

        Task<Order> GetOrderByIdAsync(int id);

        Task AddAsync(Order order);

        Task ChangeOrderStatusAsync(int id, OrderStatus newStatus);
        Task RejectOrderAsync(int id, string reason);
    }
}
