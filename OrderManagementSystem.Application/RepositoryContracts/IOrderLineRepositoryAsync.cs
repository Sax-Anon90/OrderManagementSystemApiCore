using OrderManagementSystem.Domain.DomainEntities;
using OrderManagementSystem.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Application.RepositoryContracts
{
    public interface IOrderLineRepositoryAsync
    {
        Task<OrderLineViewModel> GetOrderLineByOrderIdAsync(int orderId);
        Task<OrderLine> UpdateOrderLine(OrderLine orderLine);
        Task<OrderLine> CreateOrderLineAsync(OrderLine orderLine);
        
    }
}
