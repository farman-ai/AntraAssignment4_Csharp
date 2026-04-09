using System;
using System.Collections.Generic;
using System.Linq;
using Assignment04.Interfaces;
using Assignment04.Models;

namespace Assignment04.Repositories {
    public class GenericRepository<T> : IRepository<T> where T : Entity {
        private readonly List<T> _data = new List<T>();
        public void Add(T item) => _data.Add(item);
        public void Remove(T item) => _data.Remove(item);
        public void Save() => Console.WriteLine("\n[System]: Data saved to source.");
        public IEnumerable<T> GetAll() => _data;
        public T GetById(int id) => _data.FirstOrDefault(x => x.Id == id);
    }
}