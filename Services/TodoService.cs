using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoBackend.Data;
using TodoBackend.Models;

namespace TodoBackend.Services
{
    public class TodoService : ITodoService
    {
        private readonly TodoDbContext _todoDbContext;

        public TodoService(TodoDbContext todoDbContext)
        {
            this._todoDbContext = todoDbContext;
        }

        public Todo? GetTodoById(int id)
        {
            var todoexist = _todoDbContext.Todos.FirstOrDefault(t => t.TodoId == id);

            return todoexist;

        } 

        public Todo AddTodo(Todo todo)
        {
            var todoexist = _todoDbContext.Todos.FirstOrDefault(t => t.Description.ToLower() == todo.Description.ToLower());

            if (todoexist != null)
            {
                return null;
            }

            _todoDbContext.Todos.Add(todo);
            _todoDbContext.SaveChanges();
            return todo;
        }

        public Todo EditTodo(Todo todo)
        {
            Todo? todoexist = GetTodoById(todo.TodoId);
            if (todoexist == null) {
                return null;
            }

            todoexist.Description = todo.Description;
            _todoDbContext.Todos.Update(todoexist);
            _todoDbContext.SaveChanges();
            return todoexist;
            
        }

        public async Task<IEnumerable<Todo>> GetAllTodoAsync()
        {
            var todoquery = _todoDbContext.Todos.AsQueryable();
            var result = await todoquery.ToListAsync();
            return result;

        }

        public async Task<Todo> DeleteTodoAsync(int id)
        {
            var getTodo = await _todoDbContext.Todos.FindAsync(id);
            if (getTodo == null)
                throw new KeyNotFoundException("Todo Not Found");
            _todoDbContext.Todos.Remove(getTodo);
            await _todoDbContext.SaveChangesAsync();
            return getTodo;
        }
    }
}
