//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Domain.Models;
//using BLL.DTO;
//using BLL.Obsolete;

//namespace EFDIExample.Obsolete
//{
//    [Route("api/Book")]
//    [ApiController]
//    public class BookController : ControllerBase
//    {
//        private readonly BookService _bookService;
//        public BookController(BookService service)
//        {
//            this._bookService = service;
//        }

//        [HttpGet]
//        public async Task<ActionResult<List<Book>>> GetAll()
//        {
//            return Ok(await _bookService.GetAllBooks());
//        }

//        [HttpGet("{id:int:min(1)}")]
//        public async Task<ActionResult<Book?>> Get(int id)
//        {
//            return Ok(await _bookService.GetById(id));
//        }

//        [HttpPost]
//        public async Task<ActionResult> AddBook(BookCreateDTO book)
//        {
//            await _bookService.AddBook(book);
//            return Ok();
//        }
//    }
//}
