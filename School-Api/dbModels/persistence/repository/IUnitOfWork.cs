using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Storage;

namespace SchoolApi.dbModels.persistence.repository;

    public interface IUnitOfWork<TEntity> where TEntity : class
    {

        IDbContextTransaction BeginTransaction();
        Task<IDbContextTransaction> BeginTransactionAsync();

        IRepository<TEntity> Repository { get; }

        /// <summary>
        /// Commits all changes
        /// </summary>
        bool Save();
        /// <summary>
        /// Discards all changes that has not been commited
        /// </summary>
        void Dispose();
    }

