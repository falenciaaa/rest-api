using Microsoft.AspNetCore.Mvc;
using RestApi.Models;

namespace RestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private static List<Todo> _todos = new();
        private static int _nextId = 1;

        [HttpGet]
        public IActionResult GetAll() => Ok(_todos);

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            return todo is null ? NotFound() : Ok(todo);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Todo todo)
        {
            todo.Id = _nextId++;
            _todos.Add(todo);
            return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Todo updated)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return NotFound();
            todo.Title = updated.Title;
            todo.IsCompleted = updated.IsCompleted;
            return Ok(todo);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo is null) return NotFound();
            _todos.Remove(todo);
            return NoContent();
        }
    }
}
