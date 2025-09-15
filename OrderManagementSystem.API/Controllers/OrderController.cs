using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Application.RepositoryContracts;
using OrderManagementSystem.Domain.DomainEntities;
using OrderManagementSystem.Domain.DomainModels;

namespace OrderManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepositoryAsync _orderRepositoryAsync;
        private readonly IOrderLineRepositoryAsync _orderLineRepositoryAsync;
        public OrderController(IOrderRepositoryAsync _orderRepositoryAsync, IOrderLineRepositoryAsync _orderLineRepositoryAsync)
        {
            this._orderRepositoryAsync = _orderRepositoryAsync;
            this._orderLineRepositoryAsync = _orderLineRepositoryAsync;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            return Ok(await _orderRepositoryAsync.GetAllOrdersAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] OrderInputModel orderInputModel)
        {
            if (ModelState.IsValid)
            {
                var orderToCreate = new Order()
                {
                    OrderDate = orderInputModel.OrderDate,
                    CustomerName = orderInputModel.CustomerName,
                    IsActive = true
                };
                var createdOrder = await _orderRepositoryAsync.CreateOrderAsync(orderToCreate);

                var blankOrderLineToCreate = new OrderLine()
                {
                    OrderId = createdOrder.Id,
                    ProductName = string.Empty,
                    Quantity = 0,
                    UnitPrice = 0,
                    LineTotal = 0
                };

                await _orderLineRepositoryAsync.CreateOrderLineAsync(blankOrderLineToCreate);

                return Ok(createdOrder);


            }
            else
            {
                return BadRequest("Please make sure to enter all required fields");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOrder([FromBody] OrderUpdateModel orderToUpdate)
        {
            if (ModelState.IsValid)
            {
                var orderUpdate = new Order()
                {
                    Id = orderToUpdate.Id,
                    OrderDate = orderToUpdate.OrderDate,
                    CustomerName = orderToUpdate.CustomerName,
                };
                var updatedOrder = await _orderRepositoryAsync.UpdateOrderAsync(orderUpdate);

                return Ok(updatedOrder);
            }
            else
            {
                return BadRequest("Please make sure to enter all required fields");
            }

        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> DeleteOrder(int orderId)
        {
            var orderToDelete = new Order()
            {
                Id = orderId
            };
            var deletedOrder = await _orderRepositoryAsync.DeleteOrderAsync(orderToDelete);

            return Ok(deletedOrder);
        }
    }
}
