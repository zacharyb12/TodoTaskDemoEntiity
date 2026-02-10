using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;
using TodoTask.Models;
using TodoTask.Services;

namespace TodoTask.Components.Pages
{
    public partial class TodoTaskListComponent
    {

        [Inject]
        private TodoTaskService taskService { get; set; }


        [Inject]
        private NavigationManager navigationManager { get; set; }

        private List<TodoTaskModel> todoList = new List<TodoTaskModel>();

        protected override async Task OnInitializedAsync()
        {
            await LoadTasks();
        }

        private async Task LoadTasks()
        {
            todoList = await taskService.GetAllTasks();
        }

        private void NavigateToDetails(int id)
        {
            navigationManager.NavigateTo($"/todoDetails/{id}");
        }

    }
}
