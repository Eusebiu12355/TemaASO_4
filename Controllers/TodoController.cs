using Microsoft.AspNetCore.Mvc;
using TemaASO_4.Models;

namespace TemaASO_4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        // Aceasta este lista noastra "in-memory"
        private static List<TodoItem> _items = new List<TodoItem>();
        private static int _nextId = 1;

        // GET: api/todo (Vezi toate sarcinile)
        [HttpGet]
        public IEnumerable<TodoItem> Get() => _items;

        // POST: api/todo (Adauga o sarcina)
        [HttpPost]
        public IActionResult Post([FromBody] TodoItem newItem)
        {
            newItem.Id = _nextId++;
            _items.Add(newItem);
            return Ok(newItem);
        }

        // DELETE: api/todo/1 (Sterge o sarcina dupa ID)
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
