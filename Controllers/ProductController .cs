using EcommerceAPI.Model;
using EcommerceAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly DBHelper _db;

        public ProductController(DBHelper db)
        {
            _db = db;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult GetAll()
        {
            return Ok(_db.GetProducts());
        }

        [HttpGet("{id}")]
       
        public IActionResult Get(int id)
        {
            return Ok(_db.GetProductById(id));
        }

        [HttpPost]
        public IActionResult Create(Product p)
        {
            _db.AddProduct(p);
            return Ok();
        }

        [HttpPut]
        public IActionResult Update(Product p)
        {
            _db.UpdateProduct(p);
            return Ok();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _db.DeleteProduct(id);
            return Ok();
        }
    }
}
