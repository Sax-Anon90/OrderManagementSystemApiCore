using OrderManagementSystem.Domain.DomainEntities;
using OrderManagementSystem.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Application.RepositoryContracts
{
    public interface IOrderRepositoryAsync
    {
        Task<IEnumerable<OrderViewModel>> GetAllOrdersAsync();
        Task<Order> CreateOrderAsync(Order order);
        Task<Order> UpdateOrderAsync(Order order);
        Task<Order> DeleteOrderAsync(Order order);

    }
}
