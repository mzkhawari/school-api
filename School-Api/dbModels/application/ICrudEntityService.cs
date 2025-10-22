using System.Linq.Expressions;
using SchoolApi.dbModels.persistence.repository;
using System.Reflection;

using SchoolApi.dbModels.application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Query;


namespace SchoolApi.dbModels.application;
public interface ICrudEntityService<T>  where  T :class
    {
        IEnumerable<T> Get(Expression<Func<T, bool>>? filter, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy, string? includeProperties);
        T? GetEntity(int id);
        bool CreateEntity(T model);
        bool UpdateEntity(T model);
        bool DeleteEntity(int id);

        bool CreateListEntity(List<T> model, bool isAddCreateDate);
        bool CreateListEntity(List<T> model);
        bool DeleteListEntity(IEnumerable<T> model);
        bool UpdateListEntity(List<T> model);

        Task<IDbContextTransaction> GetBeginTransactionAsync();

        bool UpdateProperty(Expression<Func<T, bool>> filter, Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> propertyCalls);

        //void CommitTransaction();

    //void RollBackTransaction();
    }
