using System.Linq.Expressions;

namespace SchoolApi.dbModels.persistence.repository;

    public interface IRepository<T> where T : class
    {
        IEnumerable<T> Get(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string? includeProperties = "");
        T? GetEntity(int id);
        void CreateEntity(T model);
        void UpdateEntity(T model);
        void DeleteEntity(int id);

        void CreateListEntity(List<T> model);
        void UpdateListEntity(List<T> model);
        void DeleteListEntity(IEnumerable<T> model);
    }
