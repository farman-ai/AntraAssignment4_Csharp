namespace AIISGNMENT04.Collections {
    public class MyList<T> {
        private List<T> _items = new List<T>();
        public void Add(T element) => _items.Add(element);
        public T Remove(int index) {
            T item = _items[index];
            _items.RemoveAt(index);
            return item;
        }
        public bool Contains(T element) => _items.Contains(element);
        public void Clear() => _items.Clear();
        public void InsertAt(T element, int index) => _items.Insert(index, element);
        public void DeleteAt(int index) => _items.RemoveAt(index);
        public T Find(int index) => _items[index];
    }
}