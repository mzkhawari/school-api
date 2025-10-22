using System.Linq.Expressions;
using SchoolApi.dbModels.persistence.repository;
using SchoolApi.dbModels.application;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Reflection;
using Microsoft.EntityFrameworkCore.Query;

namespace SchoolApi.dbModels.persistence.dataService
{
    public class CrudEntityService<T> : ICrudEntityService<T> where T : class
    {
        private UnitOfWork<T> UnitOfWork;
        //private async Task<IDbContextTransaction> _BeginTransaction;

        public CrudEntityService(UnitOfWork<T> unitwork)
        {
            UnitOfWork = unitwork;
            
        }

        public bool CreateEntity(T model)
        {
            var createDate = model.GetType().GetProperty("CreateDate");
            if (createDate != null)
                createDate.SetValue(model, DateTime.Now);
            

            UnitOfWork.Repository.CreateEntity(model);
            var result  = UnitOfWork.Save();
            return result;
        }
        
        public bool DeleteEntity(int id)
        {
            // if( isStartWithBegin==true)
            //    _BeginTransaction = UnitOfWork.BeginTransaction();

            UnitOfWork.Repository.DeleteEntity(id);
            return UnitOfWork.Save();
        }

        public T? GetEntity(int id)
        {
            return UnitOfWork.Repository.GetEntity(id);
        }

        public bool UpdateEntity(T model)
        {
            // if( isStartWithBegin==true)
            //    _BeginTransaction = UnitOfWork.BeginTransaction();
               
            UnitOfWork.Repository.UpdateEntity(model);
            var result = UnitOfWork.Save();
            return result;
        }

        public IEnumerable<T> Get(Expression<Func<T, bool>>? filter = null, Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null, string? includeProperties = "")
        {
            var result = UnitOfWork.Repository.Get(filter, orderBy, includeProperties).AsQueryable().AsNoTracking();
            return result;
        }

        public bool CreateListEntity(List<T> model, bool isAddCreateDate = true)
        {
            var modelList = new List<T>();
            PropertyInfo createDate;
            PropertyInfo createUserId;
            foreach (var itemModel in model){
                if(isAddCreateDate){
                    createDate = itemModel.GetType().GetProperty("CreateDate");
                    if (createDate != null){
                        createDate.SetValue(itemModel, DateTime.Now);
                    }
                }
                modelList.Add(itemModel);
            }
            UnitOfWork.Repository.CreateListEntity(modelList);
            var result = UnitOfWork.Save();
            return result;

        }

        public bool CreateListEntity(List<T> model)
        {
            var modelList = new List<T>();
            PropertyInfo createDate;
            PropertyInfo createUserId;
            foreach (var itemModel in model){
                createDate = itemModel.GetType().GetProperty("CreateDate");
                if (createDate != null){
                    createDate.SetValue(itemModel, DateTime.Now);
                }
                modelList.Add(itemModel);
            }
            UnitOfWork.Repository.CreateListEntity(modelList);
            var result = UnitOfWork.Save();
            return result;

        }

        public bool UpdateListEntity(List<T> model)
        {
            // if( isStartWithBegin==true)
            //    _BeginTransaction = UnitOfWork.BeginTransaction();
            
            UnitOfWork.Repository.UpdateListEntity(model);
            var result = UnitOfWork.Save();
            return result;

        }

        public bool DeleteListEntity(IEnumerable<T> model)
        {
            // if( isStartWithBegin==true)
            //    _BeginTransaction = UnitOfWork.BeginTransaction();
               
            UnitOfWork.Repository.DeleteListEntity(model);
            return UnitOfWork.Save();
        }

        public void CommitTransaction(){
            // if(_BeginTransaction !=null)
            //     _BeginTransaction.Commit();
        }

        public void RollBackTransaction(){
            // if(_BeginTransaction !=null)
            //     _BeginTransaction.Rollback();
        }

        public async Task<IDbContextTransaction> GetBeginTransactionAsync(){
           return  await UnitOfWork.BeginTransactionAsync(); // _BeginTransaction;
        }


        public bool UpdateProperty(Expression<Func<T, bool>> filter, Expression<Func<SetPropertyCalls<T>, SetPropertyCalls<T>>> propertyCalls)
        {
            UnitOfWork.Repository.Get(filter, null, "").AsQueryable().ExecuteUpdate(propertyCalls);
            var result = UnitOfWork.Save();
            return result;
        }

    }
}
