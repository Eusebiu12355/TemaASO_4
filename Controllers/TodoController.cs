using Microsoft.AspNetCore.Mvc;
using TemaASO_4.Models;

namespace TemaASO_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        
        private static List<TodoItem> _items = new List<TodoItem>();
        private static int _nextId = 1;

        
        [HttpGet]
        public IEnumerable<TodoItem> Get() => _items;

        
        [HttpPost]
        public IActionResult Post([FromBody] TodoItem newItem)
        {
            newItem.Id = _nextId++;
            _items.Add(newItem);
            return Ok(newItem);
        }

        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            _items.Remove(item);
            return NoContent();
        }
    }
}
