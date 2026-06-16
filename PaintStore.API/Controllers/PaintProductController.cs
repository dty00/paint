using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaintStore.API.DataAccess;
using PaintStore.Models;
namespace PaintStore.API.Controllers
{
    [Route("api/[controller]")]
    //[Route("api/PaintProduct")]
    [ApiController]
    public class PaintProductController : ControllerBase
    {
        private PaintStoreDbContext _dbContext;
        public PaintProductController(PaintStoreDbContext paintStoreDb)
        {
            _dbContext = paintStoreDb;
        }

        // http://localhost:5285/api/PaintProduct/GetPaintProduct/1
        //controller 里每个接口都是一个method
        [HttpGet("GetPaintProduct/{id}")]
        //ActionResult
        //methods in controller ---> endpoint, action
        // Http response --> 2xx, 4xx, 5xx
        public ActionResult GetPaintProductById(int id)
        {
            //可空类型 -- nullable
            var paintProduct = _dbContext.PaintProducts.FirstOrDefault(p=>p.Id == id);

            if (paintProduct == null)
            {
                return NotFound($"PaintProduct with ID:{id} can not be found");
            }
            return Ok(paintProduct);
        }

        public ActionResult CreatePaintProduct([FromBody] PaintProduct paintProduct)
        {
            _dbContext.Add(paintProduct);

            _dbContext.SaveChanges();

            return Created($"GetPaintProductById/{paintProduct.Id}",paintProduct);
        }
    }
}
