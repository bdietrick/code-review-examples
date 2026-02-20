using System;
using System.Linq;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            using var db = new TodoContext();
            db.Database.EnsureCreated();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("Todo App - choose an option:");
                Console.WriteLine("1) List tasks");
                Console.WriteLine("2) Add task");
                Console.WriteLine("3) Edit task");
                Console.WriteLine("4) Toggle complete");
                Console.WriteLine("5) Delete task");
                Console.WriteLine("6) Exit");
                Console.Write("Choice: ");
                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ListTasks(db);
                        break;
                    case "2":
                        AddTask(db);
                        break;
                    case "3":
                        EditTask(db);
                        break;
                    case "4":
                        ToggleComplete(db);
                        break;
                    case "5":
                        DeleteTask(db);
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Unknown choice.");
                        break;
                }
            }
        }

        static void ListTasks(TodoContext db)
        {
            var tasks = db.Tasks.OrderBy(t => t.Id).ToList();
            if (!tasks.Any())
            {
                Console.WriteLine("No tasks.");
                return;
            }
            foreach (var t in tasks)
            {
                Console.WriteLine($"{t.Id}: {(t.IsCompleted ? "[x]" : "[ ]")} {t.Title} (Created: {t.CreatedAt:u})");
            }
        }

        static void AddTask(TodoContext db)
        {
            Console.Write("Title: ");
            var title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title)) { Console.WriteLine("Title required."); return; }
            var task = new TaskItem { Title = title.Trim(), CreatedAt = DateTime.UtcNow };
            db.Tasks.Add(task);
            db.SaveChanges();
            Console.WriteLine($"Added task {task.Id}.");
        }

        static void EditTask(TodoContext db)
        {
            Console.Write("Task ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Invalid ID."); return; }
            var task = db.Tasks.Find(id);
            if (task == null) { Console.WriteLine("Not found."); return; }
            Console.Write($"New title (empty to cancel) [{task.Title}]: ");
            var title = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(title)) { Console.WriteLine("Edit cancelled."); return; }
            task.Title = title.Trim();
            task.UpdatedAt = DateTime.UtcNow;
            db.SaveChanges();
            Console.WriteLine("Task updated.");
        }

        static void ToggleComplete(TodoContext db)
        {
            Console.Write("Task ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Invalid ID."); return; }
            var task = db.Tasks.Find(id);
            if (task == null) { Console.WriteLine("Not found."); return; }
            task.IsCompleted = !task.IsCompleted;
            task.UpdatedAt = DateTime.UtcNow;
            db.SaveChanges();
            Console.WriteLine($"Task {(task.IsCompleted ? "completed" : "marked incomplete")}.");
        }

        static void DeleteTask(TodoContext db)
        {
            Console.Write("Task ID: ");
            if (!int.TryParse(Console.ReadLine(), out var id)) { Console.WriteLine("Invalid ID."); return; }
            var task = db.Tasks.Find(id);
            if (task == null) { Console.WriteLine("Not found."); return; }
            db.Tasks.Remove(task);
            db.SaveChanges();
            Console.WriteLine("Task deleted.");
        }
    }
}
