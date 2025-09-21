using System.Collections;
using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;

namespace Lab05_ValeskaCondori.Repositories.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private Hashtable? repositories;
        private readonly AcademicoDbContext _context;

        public UnitOfWork(AcademicoDbContext context)
        {
            _context = context;
            repositories = new Hashtable();
        }

        public Task<int> Complete()
        {
            return _context.SaveChangesAsync();
        }

        public void Dispose() => _context.Dispose();

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            var type = typeof(TEntity).Name;

            if (repositories.ContainsKey(type))
                return (IGenericRepository<TEntity>)repositories[type];

            var repositoryType = typeof(GenericRepository<>);
            var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context);

            if (repositoryInstance != null)
            {
                repositories.Add(type, repositoryInstance);
                return (IGenericRepository<TEntity>)repositoryInstance;
            }

            throw new Exception($"Could not create repository instance for type {type}");
        }
    }
}