using Cms.Entity;
using Cms.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Service
{
    public class BaseService<T> where T : class,new()
    {
        protected IBaseRepository<T> repository { get; set; }  
        public async Task<bool> AddEntity(T entity)
        {
           return await  repository.AddEntity(entity);
        }

        public async Task<bool> DeleteEntity(T entity)
        {
            return await repository.DeleteEntity(entity);
        }

        public IQueryable<T> LoadEntities(Expression<Func<T, bool>> whereLambda)
        {
            return  repository.LoadEntities(whereLambda);
        }

        public IQueryable<T> LoadPagesEntities<S>(int pageIndex, int pageSize, out int totalCount, Expression<Func<T, bool>> whereLambda, Expression<Func<T, S>> orderbyLambda, bool isAsc)
        {
           return repository.LoadPagesEntities(pageIndex,pageSize,out totalCount,whereLambda,orderbyLambda,isAsc);
        }

        public async Task<bool> UpdateEntity(T entity)
        {
           return await repository.UpdateEntity(entity);
        }
    }
}
