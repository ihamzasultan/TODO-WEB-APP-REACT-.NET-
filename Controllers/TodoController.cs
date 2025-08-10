using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TodoBackend.Models;
using TodoBackend.Services;

namespace TodoBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController : ControllerBase
    {
        public readonly ITodoService _todoService;

        public TodoController(ITodoService todoService) {
            _todoService = todoService;
        }

        [HttpPost("CreateTodo")]
        public IActionResult CreateTodo(Todo todo)
        {
            var _todo = _todoService.AddTodo(todo);
            if (_todo == null) {
                return BadRequest("Already Exist");
            }

            return Ok(_todo);
        }

        [HttpPut("EditTodo")]
        public IActionResult EditTodo(Todo todo)
        {
            var editedTodo = _todoService.EditTodo(todo);
            if (editedTodo == null)
            {
                return BadRequest("Something Went Wrong");
            }

            return Ok(editedTodo);

        }

        [HttpGet("GetAllTodo")]
        public async Task<ActionResult<Todo>> GetAllTodos()
        {
            var todos = await _todoService.GetAllTodoAsync();
            return Ok(todos);
        }

        [HttpDelete("DeleteTodo{id}")]
        public async Task<ActionResult<Todo>> DeleteTodoAsync(int id)
        {
            var todo = await _todoService.DeleteTodoAsync(id);
            if (todo == null) return NotFound("Todo Not Found");
            return Ok(todo);
        }


    }
}
