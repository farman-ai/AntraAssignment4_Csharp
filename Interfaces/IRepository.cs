using System.Collections.Generic;
using Assignment04.Models;

namespace Assignment04.Interfaces {
    public interface IRepository<T> where T : Entity {
        void Add(T item);
        void Remove(T item);
        void Save();
        IEnumerable<T> GetAll();
        T GetById(int id);
    }
}