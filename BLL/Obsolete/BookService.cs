//using Domain.Models;
//using BLL.DTO;
//using DLL.Obsolete;

//namespace BLL.Obsolete
//{
//    public class BookService
//    {
//        private readonly BookRepository _bookRepository;

//        public BookService(BookRepository bookRepository)
//        {
//            this._bookRepository = bookRepository;
//        }


//        public async Task AddBook(BookCreateDTO book)
//        {
//            if (String.IsNullOrEmpty(book.AuthorName))
//            {
//                return;
//            }
//            if (String.IsNullOrEmpty(book.AuthorSurname))
//            {
//                return;
//            }

//            var newBook = new Book()
//            {
//                Name = book.Name,
//                PageCount = book.PageCount,

//                Author = new Author()
//                {
//                    Name = book.AuthorName,
//                    Surname = book.AuthorSurname,
//                }
//            };

//            await _bookRepository.AddAsync(newBook);
//        }

//        public async Task Delete(int id)
//        {
//            await _bookRepository.Delete(id);
//        }

//        public async Task<List<Book>> GetAllBooks()
//        {
//            return await _bookRepository.GetAllAsync();
//        }

//        public async Task<Book?> GetById(int id)
//        {
//            return await _bookRepository.GetByIdAsync(id);
//        }
//    }
//}
