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
    public class OrderLineRepositoryAsync : IOrderLineRepositoryAsync
    {
        private readonly OrderManagementDbContext _orderManagementDbContext;
        public OrderLineRepositoryAsync(OrderManagementDbContext _orderManagementDbContext)
        {
            this._orderManagementDbContext = _orderManagementDbContext;
        }

        public async Task<OrderLine> CreateOrderLineAsync(OrderLine orderLine)
        {
            await _orderManagementDbContext.AddAsync(orderLine);
            await _orderManagementDbContext.SaveChangesAsync();
            return orderLine;
        }

        public async Task<OrderLineViewModel> GetOrderLineByOrderIdAsync(int orderId)
        {
            var orderLine = await _orderManagementDbContext.OrderLines.Select(x => new OrderLineViewModel()
            {
                OrderLineId = x.OrderLineId,
                OrderId = x.OrderId,
                ProductName = x.ProductName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                LineTotal = x.LineTotal
            }).AsNoTracking().SingleOrDefaultAsync(x => x.OrderId == orderId);

            if(orderLine is null)
            {
                return new OrderLineViewModel() { OrderId = 0, OrderLineId = 0 };
            }

            return orderLine;
        }

        public async Task<OrderLine> UpdateOrderLine(OrderLine orderLine)
        {
            var orderToUpdate = await _orderManagementDbContext.OrderLines.AsNoTracking()
                 .SingleOrDefaultAsync(x => x.OrderLineId == orderLine.OrderLineId);

            if(orderToUpdate is null)
            {
                return new OrderLine() { OrderId=0, OrderLineId = 0 };
            }

            orderToUpdate.ProductName = orderLine.ProductName;
            orderToUpdate.Quantity = orderLine.Quantity;
            orderToUpdate.UnitPrice = orderLine.UnitPrice;
            orderToUpdate.LineTotal = orderLine.Quantity * orderLine.UnitPrice;

            _orderManagementDbContext.OrderLines.Update(orderToUpdate);
            await _orderManagementDbContext.SaveChangesAsync();
            return orderLine;
        }
    }
}
