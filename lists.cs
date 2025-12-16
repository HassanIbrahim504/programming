using System;
using System.Collections.Generic;
using System.IO;

namespace ToDoApp
{
    public class TaskItem
    {
        public string Description { get; set; }
        public bool IsDone { get; set; }
        public DateTime? DueDate { get; set; }

        public override string ToString()
        {
            string check = IsDone ? "[Done]" : "[ ]";
            string dueStr = DueDate.HasValue ? DueDate.Value.ToString("MM/dd/yyyy") : "No due date";
            return $"{check} {Description} (Due: {dueStr})";
        }
    }

    class Program
    {
        private static List<TaskItem> tasks = new List<TaskItem>();
        private const string FilePath = "todo.txt";

        static void Main(string[] args)
        {
            LoadTasks();
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("My To-Do List");
                Console.WriteLine("=============");
                DisplayTasks();
                Console.WriteLine("\nOptions:");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Toggle Done");
                Console.WriteLine("3. Delete Task");
                Console.WriteLine("4. Quit");
                Console.Write("Enter choice: ");

                string choice = Console.ReadLine()?.Trim();
                switch (choice)
                {
                    case "1":
                        AddTask();
                        break;
                    case "2":
                        ToggleDone();
                        break;
                    case "3":
                        DeleteTask();
                        break;
                    case "4":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private static void DisplayTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet.");
                return;
            }

            for (int i = 0; i < tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tasks[i]}");
            }
        }

        private static void AddTask()
        {
            Console.Write("Enter task description: ");
            string desc = Console.ReadLine()?.Trim();
            if (string.IsNullOrWhiteSpace(desc))
            {
                Console.WriteLine("Description cannot be empty. Press any key...");
                Console.ReadKey();
                return;
            }

            Console.Write("Enter due date (MM/dd/yyyy) or leave blank: ");
            string dueInput = Console.ReadLine()?.Trim();
            DateTime? dueDate = null;
            if (!string.IsNullOrWhiteSpace(dueInput))
            {
                if (DateTime.TryParse(dueInput, out DateTime parsedDate))
                {
                    dueDate = parsedDate.Date;
                }
                else
                {
                    Console.WriteLine("Invalid date format. Press any key...");
                    Console.ReadKey();
                    return;
                }
            }

            tasks.Add(new TaskItem
            {
                Description = desc,
                IsDone = false,
                DueDate = dueDate
            });
            SaveTasks();
            Console.WriteLine("Task added. Press any key...");
            Console.ReadKey();
        }

        private static void ToggleDone()
        {
            Console.Write("Enter task number to toggle: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= tasks.Count)
            {
                tasks[index - 1].IsDone = !tasks[index - 1].IsDone;
                SaveTasks();
                Console.WriteLine("Task toggled. Press any key...");
            }
            else
            {
                Console.WriteLine("Invalid task number. Press any key...");
            }
            Console.ReadKey();
        }

        private static void DeleteTask()
        {
            Console.Write("Enter task number to delete: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= tasks.Count)
            {
                Console.Write("Confirm delete (y/n)? ");
                string confirm = Console.ReadLine()?.Trim().ToLower();
                if (confirm == "y")
                {
                    tasks.RemoveAt(index - 1);
                    SaveTasks();
                    Console.WriteLine("Task deleted. Press any key...");
                }
                else
                {
                    Console.WriteLine("Deletion canceled. Press any key...");
                }
            }
            else
            {
                Console.WriteLine("Invalid task number. Press any key...");
            }
            Console.ReadKey();
        }

        private static void LoadTasks()
        {
            if (File.Exists(FilePath))
            {
                string[] lines = File.ReadAllLines(FilePath);
                for (int i = 0; i < lines.Length; i += 3)
                {
                    if (i + 2 < lines.Length)
                    {
                        string desc = lines[i].Trim();
                        bool isDone = bool.Parse(lines[i + 1].Trim());
                        string dueStr = lines[i + 2].Trim();
                        DateTime? dueDate = string.IsNullOrWhiteSpace(dueStr) ? (DateTime?)null : DateTime.Parse(dueStr);

                        tasks.Add(new TaskItem
                        {
                            Description = desc,
                            IsDone = isDone,
                            DueDate = dueDate
                        });
                    }
                }
            }
        }

        private static void SaveTasks()
        {
            using (StreamWriter writer = new StreamWriter(FilePath))
            {
                foreach (var task in tasks)
                {
                    writer.WriteLine(task.Description);
                    writer.WriteLine(task.IsDone);
                    writer.WriteLine(task.DueDate.HasValue ? task.DueDate.Value.ToString() : string.Empty);
                }
            }
        }
    }
}
