using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaintStore.Models;

namespace PaintStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    
    public class OrderController : ControllerBase
    {

        private List<Order> OrdersData;
        public OrderController()
        {
            OrdersData = new List<Order>();
        }


        [HttpGet("{id}")]

        
        public ActionResult GetOrderById(int id)
        {
            Order order = new Order(1,new List<PaintProduct>());
            if(id == order.Id)
            {
                return Ok(order);
            }
            return NotFound();
        }

        

        // Create a new Order
        //key value data --->{} ---->json
        [HttpPost]
        public ActionResult CreateOrder([FromBody] Order order) // auto binding from Json(Http body) to C#
        {
            //database will auto generate Id
            order.Id = 100;
            if (order.PaintProducts.Count <= 0)
            {
                throw new Exception("Cannot create empty order");
            }

            OrdersData.Add(order);

            // return Created();
            return Created($"GetOrderId/{order.Id}",order); //when we return C# model, auto binding to json format
        }
        
        // Query order with 10<price<1000, return all the orders matching
        // Use QueryString to pass multiple parameters

        //rely on URL to pass ---> htto://localhost:5285/api/Order/GetOrderWithPrice?minPrice=10&maxPrice=1000

        [HttpGet("GetOrdersWithPriceRange")]
        public ActionResult GetOrdersWithPriceRange([FromQuery] decimal minPrice, [FromQuery] decimal maxPrice)
        {
            //implement price range checking
            List<Order> orders = OrdersData.Where(o=>o.TotalPrice>minPrice && o.TotalPrice<1000).ToList();
            return Ok(orders);
        }

    }
}
