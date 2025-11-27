using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Todo.API.Data;
using Todo.API.Models;

namespace Todo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {

        private AppDbContext _context = new AppDbContext();

        [HttpGet]
        public List<TodoModel> GetTodos()
        {
            return _context.Todos.ToList();
        }

        [HttpPost]
        public ActionResult addTodo([FromBody] TodoModel todo)
        {
            _context.Todos.Add(todo);
            _context.SaveChanges();
            return Created();
        }

        [HttpPut("{id}")]
        public TodoModel UpdateTodo(Guid id)
        {
            var todo = _context.Todos.Find(id);
            if (todo == null)
            {
                return null;
            }
            todo.IsCompleted = !todo.IsCompleted;
            _context.SaveChanges();
            return todo;
        }

        [HttpDelete("{id}")]
        public ActionResult deleteTodo(Guid id) {
            var todo = _context.Todos.Find(id);
            if (todo == null)
            {
                return NotFound();
            }
            _context.Todos.Remove(todo);
            _context.SaveChanges();
            return NoContent();
        }

        //[HttpGet]
        //public List<TodoModel> GetTodos()
        //{
        //    return todos;
        //}

        //[HttpPost]
        //public ActionResult addTodo([FromBody]TodoModel todo)
        //{
        //    return Created();
        //}

        //[HttpDelete("{id}")]
        //public ActionResult DeleteTodo(Guid id)
        //{
        //    return NoContent();
        //}

        //[HttpPut("{id}")]
        //public TodoModel UpdateTodo(Guid id)
        //{
        //    todo.IsCompleted = !todo.IsCompleted;
        //    return todo;
        //}
    }
}
