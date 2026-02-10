using Microsoft.AspNetCore.Components;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages
{
    public partial class TodoTaskAddComponent
    {

        [Inject]
        private TodoTaskService todoService { get; set; }

        [Inject]
        private NavigationManager navigationManager { get; set; }

        private TodoTaskModel newTask = new TodoTaskModel();


        public async Task AddTask()
        {
            await todoService.AddTask(newTask);
            navigationManager.NavigateTo("/todolist");
        }

    }
}
