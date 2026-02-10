using Microsoft.EntityFrameworkCore;
using TodoTask.Data;
using TodoTask.Models;

namespace TodoTask.Services
{
    public class TodoTaskService
    {
        private readonly TodoTaskContext _context;
        public TodoTaskService(TodoTaskContext todoTaskContext)
        {
            _context = todoTaskContext; 
        }

        #region Get All Tasks
        public async Task<List<TodoTaskModel>> GetAllTasks()
        {
            return await _context.TodoTasks.ToListAsync();
        }
        #endregion

        #region Get By Id
        public async Task<TodoTaskModel?> GetTodoById(int id)
        {
            return await _context.TodoTasks.FindAsync(id);
        }
        #endregion

        #region Add Task
        public async Task AddTask(TodoTaskModel newTask)
        {
            _context.TodoTasks.Add(newTask);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Remove Task
        public async Task RemoveTask(TodoTaskModel taskToDelete)
        {
            _context.TodoTasks.Remove(taskToDelete);
            await _context.SaveChangesAsync();

        }
        #endregion

        #region Update Task
        public async Task UpdateTask(TodoTaskModel taskToUpdate)
        {
            _context.TodoTasks.Update(taskToUpdate);
            await _context.SaveChangesAsync();
        }
        #endregion

        #region Update Status Task
        public async Task UpdateStatusTask(int id)
        {
            TodoTaskModel? taskToUpdate = await GetTodoById(id);

            if(taskToUpdate != null)
            {
                taskToUpdate.IsCompleted = !taskToUpdate.IsCompleted;
                _context.TodoTasks.Update(taskToUpdate);
                await _context.SaveChangesAsync();
            }
        }
        #endregion
    }
}
