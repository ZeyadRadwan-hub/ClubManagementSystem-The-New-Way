namespace ClubManagementSystem.Repo
{
    public interface IGenericRepo<T> where T : class
    {
        List<T> GetAll();
        T GetById(int id);
        void AddObject(T entity);
        void UpdateObject(T entity);
        void DeleteObject(T entity);
        List<T> Search(Func<T, bool> predicate);
    }
}
