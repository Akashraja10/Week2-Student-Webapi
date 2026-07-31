using StudentApi.Models;
using StudentApi.Repositories.Interfaces;

namespace StudentApi.Repositories
{
    public class InMemoryRepository<T> : IRepository<T> 
        where T : class, IEntity
    {
        private readonly List<T> _items = new();
        public InMemoryRepository()
        {
            // Seed only when T is Student
            if (typeof(T) == typeof(Student))
            {
                _items.Add((T)(IEntity)new Student
                {
                    Id = 1,
                    Name = "Ahash",
                    Age = 26,
                    Email = "ahash@test.com",
                    Marks = 450,
                    TotalMarks = 500,
                    IsDeleted = false,
                    CreatedOn = DateTime.UtcNow
                });

                _items.Add((T)(IEntity)new Student
                {
                    Id = 2,
                    Name = "Rahul",
                    Age = 24,
                    Email = "rahul@test.com",
                    Marks = 420,
                    TotalMarks = 500,
                    IsDeleted = false,
                    CreatedOn = DateTime.UtcNow
                });

                _items.Add((T)(IEntity)new Student
                {
                    Id = 3,
                    Name = "Priyansh",
                    Age = 22,
                    Email = "priyansh@test.com",
                    Marks = 380,
                    TotalMarks = 500,
                    IsDeleted = false,
                    CreatedOn = DateTime.UtcNow
                });
            }
        }

        public IEnumerable<T> GetAll() 
        { 
            return _items;
        }
        public T? GetById(int id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }
        public void Add(T entity)
        {
            entity.Id = _items.Any() ? _items.Max(x => x.Id) + 1 : 1;
            _items.Add(entity);
        }
        public bool Delete(int id)
        {
            T? entity = GetById(id);

            if (entity == null)
            {
                return false;
            }
            _items.Remove(entity);
            return true;
        }

        public bool Update(T entity)
        {
            int index = _items.FindIndex(x => x.Id == entity.Id);
            if (index == -1)
            {
                return false;
            }
            _items[index] = entity;
            return true;
        }
    }
}
