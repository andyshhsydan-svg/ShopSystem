using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopSystem.Actions;
using ShopSystem.Models;

namespace ShopSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly Methods methods;
        public ProductController(DataContext context, Methods method)
        {
            _context = context;
           methods = method;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _context.products.ToList();
            return Ok(products);
        }
        [HttpPost]
        public IActionResult Create([FromBody]Products products)
        {
            _context.products.Add(products);
            _context.SaveChanges();
            return Ok("محصول اضافه شد");
        }
        [HttpPut("{id}")]
        public IActionResult Update(Guid id,Products products)
        {
            var existing = _context.products.FirstOrDefault(p => p.productId == id);
            if (existing == null)
            {
                return NotFound();
            }
           existing.Name=products.Name;
            existing.Price=products.Price;
            existing.NumberofProduct=products.NumberofProduct;
            _context.SaveChanges();
            return Ok("آپدیت شد");

        }
        [HttpDelete("id")]
        public IActionResult Delete(Guid id) { 
        
        
        
        var product=_context.products.FirstOrDefault(x => x.productId == id);
            if (product == null) {
                return NotFound();
            
            }
            _context.products.Remove(product);
            _context.SaveChanges();
            return Ok("حذف شد");
                
                
                
                }
    }
}
