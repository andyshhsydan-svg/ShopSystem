using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopSystem.Actions;
using ShopSystem.Models;

namespace ShopSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        protected readonly DataContext _context;
        protected readonly Methods methods;

        public PersonController(DataContext context,Methods method) { 
        _context = context;
            methods = method;
        
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var persons=_context.Persons.ToList();
            return Ok(persons);
        }
        [HttpPost]
        public IActionResult Create([FromBody] Persons persons) {
            var password = methods.CreatePassword();
            persons.PasswordHash = password;
        _context.Persons.Add(persons);
            _context.SaveChanges();
            return Ok("شخص مورد نظر اضافه شد");
        
        
        
        }
        [HttpPut("{id}")]
        public IActionResult Update(Guid id, Persons persons) { 
        var person=_context.Persons.FirstOrDefault(p=>p.PersonId==id);
            if (person == null) {
                return NotFound();
           
            }
            var password = methods.CreatePassword();

            person.Name = persons.Name;
            person.Email = persons.Email;
            person.Address = persons.Address;
            person.City = persons.City;
            person.LastName = persons.LastName;
            person.PasswordHash = password;
            _context.SaveChanges();

            return Ok("آپدیت شد");
        
        
        }
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id) { 
        var person = _context.Persons.FirstOrDefault(p=>p.PersonId == id);
            if (person == null) {

                return NotFound();
            }
            _context.Persons.Remove(person);
            _context.SaveChanges();
            return Ok("حذف شد");
        
        
        }
    }
}
