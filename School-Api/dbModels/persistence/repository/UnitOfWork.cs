using Microsoft.EntityFrameworkCore.Storage;
namespace SchoolApi.dbModels.persistence.repository
{
    public class UnitOfWork<TEntity> : IUnitOfWork<TEntity>, IDisposable where TEntity : class
    {
        private bool _disposed;

        private readonly dbContext _dbContext;
        #region Repositories        
        public IRepository<TEntity> Repository => new Repository<TEntity>(_dbContext);
        #endregion
        public UnitOfWork(dbContext dbContext)
        {
            
            _dbContext = dbContext;
        }
        public bool Save()
        {
            var result = _dbContext.SaveChanges();

            if (result > 0)
                return true;
            return false;
        }
        public void Dispose()
        {
            _dbContext.Dispose();
            GC.SuppressFinalize(this);
        }

        // public int SaveChanges()
        // {
        //     return _dbContext.SaveChanges();
        // }

        // public async Task<int> SaveChangesAsync()
        // {
        //     return await _dbContext.SaveChangesAsync();
        // }

        public IDbContextTransaction BeginTransaction()
        {
            return _dbContext.Database.BeginTransaction();
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _dbContext.Database.BeginTransactionAsync();
        }

        protected void Dispose(bool disposing)
        {
            if (!this._disposed)
            {
                if (disposing)
                {
                    _dbContext.Dispose();
                }
            }
            this._disposed = true;
        }
    }
}