using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Multi_user_Task_App.Models;

namespace Multi_user_Task_App.Controllers
{
    [Authorize]
    public class TasksController : Controller
    {
        // GET: /tasks
        [HttpGet("/tasks")]
        public IActionResult Index()
        {
            var username = User.Identity!.Name;
            var isAdmin = User.IsInRole("Admin");

            var tasks = isAdmin
                ? TaskStore.Tasks
                : TaskStore.Tasks.Where(t => t.Owner == username).ToList();

            return View(tasks);
        }

        // GET: /tasks/my
        [HttpGet("/tasks/my")]
        public IActionResult My()
        {
            var username = User.Identity!.Name;
            var tasks = TaskStore.Tasks.Where(t => t.Owner == username).ToList();
            return View(tasks);
        }

        // GET: /tasks/create
        [HttpGet("/tasks/create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        // POST: /tasks/create
        [HttpPost("/tasks/create")]
        [Authorize(Roles = "Admin")]
        public IActionResult Create(string title, string owner, string status)
        {
            var newTask = new TaskItem
            {
                Id = TaskStore.Tasks.Count > 0 ? TaskStore.Tasks.Max(t => t.Id) + 1 : 1,
                Title = title,
                Owner = owner,
                Status = status
            };
            TaskStore.Tasks.Add(newTask);
            return RedirectToAction("Index");
        }

        // GET: /tasks/edit/5
        [HttpGet("/tasks/edit/{id}")]
        public IActionResult Edit(int id)
        {
            var username = User.Identity!.Name;
            var isAdmin = User.IsInRole("Admin");
            var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null) return NotFound();
            if (!isAdmin && task.Owner != username) return Forbid();

            return View(task);
        }

        // POST: /tasks/edit/5
        [HttpPost("/tasks/edit/{id}")]
        public IActionResult Edit(int id, string title, string status)
        {
            var username = User.Identity!.Name;
            var isAdmin = User.IsInRole("Admin");
            var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null) return NotFound();
            if (!isAdmin && task.Owner != username) return Forbid();

            task.Title = title;
            task.Status = status;
            return RedirectToAction("Index");
        }

        // GET: /tasks/delete/5
        [HttpGet("/tasks/delete/{id}")]
        public IActionResult Delete(int id)
        {
            var username = User.Identity!.Name;
            var isAdmin = User.IsInRole("Admin");
            var task = TaskStore.Tasks.FirstOrDefault(t => t.Id == id);

            if (task == null) return NotFound();
            if (!isAdmin && task.Owner != username) return Forbid();

            TaskStore.Tasks.Remove(task);
            return RedirectToAction("Index");
        }
    }
}