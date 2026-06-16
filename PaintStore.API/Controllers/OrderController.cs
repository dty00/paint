using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaintStore.API.DataAccess;
using PaintStore.Models;
using PaintStore.Models.DTOs;

namespace PaintStore.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    
    public class OrderController : ControllerBase
    {
        private PaintStoreDbContext _dbContext;
        private List<Order> OrdersData;
        public OrderController(PaintStoreDbContext paintStoreDb)
        {
            _dbContext = paintStoreDb;
        }


        [HttpGet("{id}")]

        
        public ActionResult GetOrderById(int id)
        {
            Order? order = _dbContext.Orders.Include(o=>o.User).Include(o=>o.PaintProducts).FirstOrDefault(o=>o.Id == id);
            if(order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }


        // Create a new Order
        //key value data --->{} ---->json
        [HttpPost]

        //我们在直接的使用数据库模型来传递 Http Post请求
        public ActionResult CreateOrder([FromBody] OrderCreateDto orderCreateDto) // auto binding from Json(Http body) to C#
        {
            // if (order.PaintProducts.Count <= 0)
            // {
            //     throw new Exception("Cannot create empty order");
            // }
            Order order = new Order();
            order.UserId = orderCreateDto.UserId;
            
            List<PaintProduct> paintProducts = _dbContext.PaintProducts.Where(p=>orderCreateDto.PaintProductIds.Contains(p.Id)).ToList();

            order.PaintProducts = paintProducts;

            _dbContext.Orders.Add(order);
            _dbContext.SaveChanges();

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
