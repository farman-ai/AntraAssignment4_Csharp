using System;
using AIISGNMENT04.Collections;
using Assignment04.Models;
using Assignment04.Repositories;

namespace Assignment04.Services {
    public class MenuService {
        private MyStack<string> _stack = new MyStack<string>();
        private MyList<string> _list = new MyList<string>();
        private GenericRepository<Student> _repo = new GenericRepository<Student>();

        public void MainMenu() {
            while (true) {
                Console.Clear();
                Console.WriteLine("=== ASSIGNMENT 04: MAIN MENU ===");
                Console.WriteLine("1. MyStack Operations (Q1)");
                Console.WriteLine("2. MyList Operations (Q2)");
                Console.WriteLine("3. Repository Operations (Q3)");
                Console.WriteLine("0. Exit");
                Console.Write("\nSelect Choice: ");
                string c = Console.ReadLine();
                if (c == "0") break;
                switch (c) {
                    case "1": StackMenu(); break;
                    case "2": ListMenu(); break;
                    case "3": RepoMenu(); break;
                }
            }
        }

        private void StackMenu() {
            while (true) {
                Console.Clear();
                Console.WriteLine("--- Q1: MyStack (LIFO) ---\n");
                Console.WriteLine("1.Push\n 2.Pop \n 3.Count \n 0.Back");
                Console.Write("\n Select Choice: ");
                string c = Console.ReadLine();
               switch (c) {
                    case "1": 
                        Console.Write("Value to push: "); 
                        _stack.Push(Console.ReadLine()); 
                        break;
                    case "2":
                        var poppedItem = _stack.Pop();
                        if (poppedItem == null || poppedItem.Equals(default(string))) {
                            Console.WriteLine("Stack is empty. Not able to pop.");
                        } else {
                            Console.WriteLine("Popped: " + poppedItem);
                        }
                        Console.ReadKey(); 
                        break;
                    case "3": Console.WriteLine("Count: " + _stack.Count()); Console.ReadKey(); break;
                    default: Console.WriteLine("Invalid choice. Please select 1, 2, 3 or 0."); Console.ReadKey(); break;
                    case "0": return;
                }   
            }
        }

        private void ListMenu() {
            while (true) {
                Console.Clear();
                Console.WriteLine("--- Q2: MyList (Generic) ---");
                Console.WriteLine("1.Add 2.Remove 3.Contains 4.InsertAt 5.Find 0.Back");
                string c = Console.ReadLine();
                if (c == "0") break;
                switch (c) {
                    case "1": Console.Write("Val: "); _list.Add(Console.ReadLine()); break;
                    case "2": Console.Write("Index: "); _list.Remove(int.Parse(Console.ReadLine())); break;
                    case "3": Console.Write("Val: "); Console.WriteLine("Exists: " + _list.Contains(Console.ReadLine())); Console.ReadKey(); break;
                    case "4": Console.Write("Val: "); string v = Console.ReadLine(); Console.Write("Idx: "); _list.InsertAt(v, int.Parse(Console.ReadLine())); break;
                    case "5": Console.Write("Idx: "); Console.WriteLine("Found: " + _list.Find(int.Parse(Console.ReadLine()))); Console.ReadKey(); break;
                        default: Console.WriteLine("Invalid choice. Please select 1, 2, 3, 4, 5 or 0."); Console.ReadKey(); break;
                }
            }
        }

        private void RepoMenu() {
            while (true) {
                Console.Clear();
                Console.WriteLine("--- Q3: Student Repository ---");
                Console.Write("1.Add \n 2.Remove \n 3.ViewAll \n 4.FindById \n 5.Save \n 0.Back");
                Console.Write("\n Select Choice: ");
                string c = Console.ReadLine();
                if (c == "0") break;
                switch (c) {
                    case "1":
                        var s = new Student();
                        Console.Write("ID: "); s.Id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Name: "); s.Name = Console.ReadLine();
                        Console.Write("Dept: "); s.Department = Console.ReadLine();
                        Console.Write("CGPA: "); s.CGPA = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Email: "); s.Email = Console.ReadLine();
                        Console.Write("Phone: "); s.Phone = Console.ReadLine();
                        _repo.Add(s);
                        break;
                    case "2":
                        Console.Write("ID to remove: ");
                        var target = _repo.GetById(int.Parse(Console.ReadLine()));
                        if(target != null) _repo.Remove(target);
                        break;
                    case "3":
                        foreach (var item in _repo.GetAll()) Console.WriteLine(item);
                        Console.WriteLine("\nPress key..."); Console.ReadKey();
                        break;
                    case "4":
                        Console.Write("Search ID: ");
                        var f = _repo.GetById(int.Parse(Console.ReadLine()));
                        Console.WriteLine(f?.ToString() ?? "Not Found");
                        Console.ReadKey();
                        break;
                    case "5": _repo.Save(); Console.ReadKey(); break;
                        default: Console.WriteLine("Invalid choice. Please select 1, 2, 3, 4, 5 or 0."); Console.ReadKey(); break;
                }
            }
        }
    }
}