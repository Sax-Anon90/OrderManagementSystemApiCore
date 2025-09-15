using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderManagementSystem.Application.RepositoryContracts;
using OrderManagementSystem.Domain.DomainEntities;
using OrderManagementSystem.Domain.DomainModels;

namespace OrderManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderLineController : ControllerBase
    {
        private readonly IOrderLineRepositoryAsync _orderLineRepositoryAsync;
        public OrderLineController(IOrderLineRepositoryAsync _orderLineRepositoryAsync)
        {
            this._orderLineRepositoryAsync = _orderLineRepositoryAsync;
        }
        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderLineByOrderId(int orderId)
        {
            var orderLine = await _orderLineRepositoryAsync.GetOrderLineByOrderIdAsync(orderId);

            if (orderLine.OrderLineId == 0)
            {
                return BadRequest("Record not found");
            }

            return Ok(orderLine);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrderLine([FromBody] OrderLineInputModel orderLineToAdd)
        {
            if (ModelState.IsValid)
            {
                var orderLine = new OrderLine()
                {
                    OrderId = orderLineToAdd.OrderId,
                    ProductName = orderLineToAdd.ProductName,
                    Quantity = orderLineToAdd.Quantity,
                    UnitPrice = orderLineToAdd.UnitPrice,

                };
                var createdOrderLine = await _orderLineRepositoryAsync.CreateOrderLineAsync(orderLine);

                return Ok(createdOrderLine);

            }
            else
            {
                return BadRequest("Please ensure that all fields are entered");
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateOrderLine([FromBody] OrderLineUpdateModel orderLineToUpdate)
        {
            if (ModelState.IsValid)
            {
                var orderLine = new OrderLine()
                {
                    OrderLineId = orderLineToUpdate.OrderLineId,
                    OrderId = orderLineToUpdate.OrderId,
                    ProductName = orderLineToUpdate.ProductName,
                    Quantity = orderLineToUpdate.Quantity,
                    UnitPrice = orderLineToUpdate.UnitPrice,

                };
                var UpdateOrderLine = await _orderLineRepositoryAsync.UpdateOrderLine(orderLine);

                return Ok(UpdateOrderLine);

            }
            else
            {
                return BadRequest("Please ensure that all fields are entered");
            }
        }

    }
}
