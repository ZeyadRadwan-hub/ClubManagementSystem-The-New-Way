using ClubManagementSystem.DataBase_Context;
using ClubManagementSystem.Models;

namespace ClubManagementSystem.Repo.Implement
{
    public class GenericRepo<T> : IGenericRepo<T>
    where T : class
    {
        private readonly Context _context;
        public GenericRepo(Context context)
        {
            _context = context;
        }
        public void AddObject(T entity)
        {
            _context.Set<T>().Add(entity);
             _context.SaveChanges();
        }

        public void DeleteObject(T entity)
        {
            _context.Set<T>().Remove(entity);
             _context.SaveChanges();
        }

        public List<T> GetAll()
        {
           var a =  _context.Set<T>().ToList();
            return a;
        }

        public T GetById(int id)
        {
            var a = _context.Set<T>().Find(id);
            return a;
        }

        public List<T> Search(Func<T, bool> search)
        {
            var result = _context.Set<T>().Where(search).ToList();
            return result;
        }

        public void UpdateObject(T entity)
        {
            _context.Set<T>().Update(entity);
             _context.SaveChanges();
        }
    }
}
