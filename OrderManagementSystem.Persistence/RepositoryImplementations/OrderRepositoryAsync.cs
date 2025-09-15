using Microsoft.EntityFrameworkCore;
using OrderManagementSystem.Application.RepositoryContracts;
using OrderManagementSystem.Domain.DomainEntities;
using OrderManagementSystem.Domain.DomainModels;
using OrderManagementSystem.Persistence.OrderManDbContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderManagementSystem.Persistence.RepositoryImplementations
{
    public class OrderRepositoryAsync : IOrderRepositoryAsync
    {
        private readonly OrderManagementDbContext _orderManagementDbContext;
        public OrderRepositoryAsync(OrderManagementDbContext _orderManagementDbContext)
        {
            this._orderManagementDbContext = _orderManagementDbContext;
        }
        public async Task<Order> CreateOrderAsync(Order order)
        {
            await _orderManagementDbContext.AddAsync(order);
            await _orderManagementDbContext.SaveChangesAsync();
            return order;
        }

        public async Task<Order> DeleteOrderAsync(Order order)
        {
            var orderToDelete = await _orderManagementDbContext.Orders.AsNoTracking()
                 .SingleOrDefaultAsync(x => x.Id == order.Id);

            if (orderToDelete is null)
            {
                return new Order() { Id = 0 };
            }

            orderToDelete.IsActive = false;
            _orderManagementDbContext.Orders.Update(orderToDelete);
            return order;

        }

        public async Task<IEnumerable<OrderViewModel>> GetAllOrdersAsync()
        {
            return await _orderManagementDbContext.Orders.Select(x => new OrderViewModel()
            {
                Id = x.Id,
                OrderDate = x.OrderDate,
                CustomerName = x.CustomerName
            }).AsNoTracking().ToListAsync();
        }

        public async Task<Order> UpdateOrderAsync(Order order)
        {
            var orderToDelete = await _orderManagementDbContext.Orders.AsNoTracking()
                 .SingleOrDefaultAsync(x => x.Id == order.Id);

            orderToDelete.OrderDate = order.OrderDate;
            orderToDelete.CustomerName = order.CustomerName;
            orderToDelete.IsActive = true;

            _orderManagementDbContext.Orders.Update(order);
            await _orderManagementDbContext.SaveChangesAsync();
            return order;
        }
    }
}
