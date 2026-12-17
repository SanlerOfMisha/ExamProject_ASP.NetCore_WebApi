//using DLL.Context;
//using DLL.Repository;
//using Domain.Models;
//using System.Linq.Expressions;

//namespace DLL.Obsolete
//{
//    public class AuthorRepository : IRepository<Author,DummyFilter>
//    {
//        private readonly AppDbContext _appContext;

//        public AuthorRepository(AppDbContext appDbontext)
//        {
//            this._appContext = appDbontext;
//        }
//        public void Add(Author data)
//        {
//            _appContext.Add(data);
//            _appContext.SaveChanges();
//        }

//        public Task CreateAsync(Author entity)
//        {
//            throw new NotImplementedException();
//        }

//        public void Delete(int id)
//        {
//            var data = _appContext.Author.Where(x => x.Id == id).First();
//            if (data != null)
//            {
//                _appContext.Author.Remove(data);
//                _appContext.SaveChanges();
//            }
//        }

//        public void Delete(Author entity)
//        {
//            throw new NotImplementedException();
//        }

//        public List<Author> GetAll()
//        {
//            return _appContext.Author.ToList();
//        }

//        public Task<IEnumerable<Author>> GetAllAsync()
//        {
//            throw new NotImplementedException();
//        }

//        public Task<IEnumerable<Author>> GetAllPublishedAsync()
//        {
//            throw new NotImplementedException();
//        }

//        public Author GetById(int id)
//        {
//            return _appContext.Author.Where(x => x.Id == id).First();
//        }

//        public Task<Author?> GetByIdAsync(int id)
//        {
//            throw new NotImplementedException();
//        }

//        public Task SaveChangesAsync()
//        {
//            throw new NotImplementedException();
//        }

//        public Task<IEnumerable<Author>> SearchAsync(DummyFilter Filter)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<IEnumerable<Movie>> SearchByConditionAsync(Expression<Func<Movie, bool>> predicate)
//        {
//            throw new NotImplementedException();
//        }

//        public Task UpdateAsync(Author entity)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
