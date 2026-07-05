using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopSystem.Models;

namespace ShopSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        protected readonly DataContext _context;
        public TransactionController(DataContext context)
        {
            _context= context;
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var transaction = _context.transactions.ToList();
            return Ok(transaction);
        }
        [HttpPost]
        public IActionResult Create([FromBody] Transaction transaction)
        {
            transaction.Date= DateTime.Now;
            _context.transactions.Add(transaction);
            _context.SaveChanges();
            return Ok("با موفقیت اضافه شد");

        }
        [HttpPut("{id}")]
        public IActionResult Update(Guid id,[FromBody] Transaction transaction)
        {
            var trans = _context.transactions.FirstOrDefault(p => p.Id == id);
            trans.productId= transaction.productId;
            trans.Id = transaction.Id;
            transaction.Date= DateTime.Now;
            transaction.PersonId= transaction.PersonId;
            _context.SaveChanges();
            return Ok("با موفقیت آپدیت شد");
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
         var transaction=   _context.transactions.FirstOrDefault(p => p.Id == id);
            if(transaction== null)
            {
                return NotFound();
            }
            _context.transactions.Remove(transaction);
            _context.SaveChanges();
            return Ok("با موفقیت حذف شد");

    }
}
}
