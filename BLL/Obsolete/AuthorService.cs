//using DLL.Obsolete;
//using Domain.Models;

//namespace BLL.Obsolete
//{
//    public class AuthorService
//    {
//        private readonly AuthorRepository _authorRepository;

//        public AuthorService(AuthorRepository authorRepository)
//        {
//            this._authorRepository = authorRepository;
//        }


//        public void AddAuthor(Author author)
//        {
//            _authorRepository.Add(author);
//        }

//        public void Delete(int id)
//        {
//            _authorRepository.Delete(id);
//        }

//        public List<Author> GetAllAuthors()
//        {
//            return _authorRepository.GetAll();
//        }

//        public Author GetById(int id)
//        {
//            return _authorRepository.GetById(id);
//        }
//    }
//}
