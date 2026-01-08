using ASPDotNetWebAPIRestorent.DTOs;
using ASPDotNetWebAPIRestorent.Services.IServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASPDotNetWebAPIRestorent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _service;

        public OrdersController(IOrderService service)
        {
            _service = service;
        }
        [HttpPost]
        public IActionResult PlaceOrder(OrderCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _service.PlaceOrder(dto);
            return Ok("Order placed Successfully");
        }
        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var result = _service.GetOrder(id);

            return Ok(result);
        }
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _service.GetAllOrders();
            return Ok(orders);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateOrder(int id, OrderUpdateDto dto)
        {
            _service.UpdateOrder(id, dto);
            return Ok("Order Updated Successfully");
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            _service.DeleteOrder(id);
            return Ok("Order successfully deleted");
        }
    }
}
