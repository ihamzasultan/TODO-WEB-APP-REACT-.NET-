using System.Threading.Tasks;
using TodoBackend.Models;

namespace TodoBackend.Services
{
    public interface ITodoService
    {
        Todo GetTodoById(int id);
        Task<IEnumerable<Todo>> GetAllTodoAsync();
        Todo AddTodo(Todo todo);
        Todo EditTodo(Todo todo);
        Task<Todo> DeleteTodoAsync(int id);

    }
}