//using DLL.Context;
//using DLL.Repository;
//using Domain.Models;
//using Microsoft.EntityFrameworkCore;
//using System.Linq.Expressions;


//namespace DLL.Obsolete
//{
//    public class DummyFilter()
//    {

//    }
//    public class BookRepository : IRepository<Book, DummyFilter>
//    {
//        private readonly AppDbContext _appContext;

//        public BookRepository(AppDbContext appDbontext)
//        {
//            this._appContext = appDbontext;
//        }
//        public async Task AddAsync(Book data)
//        {
//            await _appContext.AddAsync(data);
//            await _appContext.SaveChangesAsync();
//        }

//        public Task CreateAsync(Book entity)
//        {
//            throw new NotImplementedException();
//        }

//        public async Task Delete(int id)
//        {
//            var data = _appContext.Books.Where(x => x.Id == id).First();
//            if(data != null)
//            {
//                _appContext.Books.Remove(data);
//                await _appContext.SaveChangesAsync();
//            }
//        }

//        public void Delete(Book entity)
//        {
//            throw new NotImplementedException();
//        }

//        public async Task<List<Book>> GetAllAsync()
//        {
//            return await _appContext.Books.ToListAsync();
//        }

//        public async Task<Book?> GetByIdAsync(int id)
//        {
//            return await _appContext.Books.Where(x=> x.Id==id).FirstAsync();
//        }

//        public Task SaveChangesAsync()
//        {
//            throw new NotImplementedException();
//        }

//        public Task<IEnumerable<Book>> SearchAsync(DummyFilter Filter)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<IEnumerable<Movie>> SearchByConditionAsync(Expression<Func<Movie, bool>> predicate)
//        {
//            throw new NotImplementedException();
//        }

//        public Task UpdateAsync(Book entity)
//        {
//            throw new NotImplementedException();
//        }

//        Task<IEnumerable<Book>> IRepository<Book, DummyFilter>.GetAllAsync()
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
