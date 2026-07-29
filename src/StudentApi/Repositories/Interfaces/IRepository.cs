namespace StudentApi.Repositories.Interfaces
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        bool Update(T entity);
        bool Delete(int id);

    }
} 
