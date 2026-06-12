using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaintStore.Models;
namespace PaintStore.API.Controllers
{
    [Route("api/[controller]")]
    //[Route("api/PaintProduct")]
    [ApiController]
    public class PaintProductController : ControllerBase
    {

        // http://localhost:5285/api/PaintProduct/GetPaintProduct/1
        //controller 里每个接口都是一个method
        [HttpGet("GetPaintProduct/{id}")]
        //ActionResult
        //methods in controller ---> endpoint, action
        // Http response --> 2xx, 4xx, 5xx
        public ActionResult GetPaintProductById(int id)
        {
            PaintProduct paintProduct = new PaintProduct(1,"Dulux", 100);

            if(id == paintProduct.Id)
            {
                return Ok(paintProduct);
                
            }
            return NotFound();
        }
    }
}
