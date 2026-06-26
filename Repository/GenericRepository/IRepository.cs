namespace ITISystem.Repository.GenericRepository
{
    public interface IRepository<T>
    {
        public List<T> GetAll();
        public T GetById(Guid id);


        // التلاته دول هنخزنهم في الميموري عشان افتح كونيكشن مع الداتا بيز مره واحده واضيف فيها كل الكلام دا مره واحده
        public void Add(T entity);
        public void Update(T entity);
        public void Delete(Guid id);

        public void Save();
    }
}
