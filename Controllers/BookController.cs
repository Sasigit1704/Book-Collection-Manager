using Microsoft.AspNetCore.Mvc;
using BookCollectionManagerApi.Models;
using BookCollectionManagerApi.Services;

namespace BookCollectionManagerApi.Controllers
{
    /// <summary>
    /// Controller for managing books in the collection.
    /// </summary>

    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly IBookService _service;

        public BookController(IBookService service)
        {
            _service = service;
        }

        //  GET ALL BOOKS
        [HttpGet]
        /// <summary>
        /// Retrieves all books in the collection.
        /// </summary>
        /// <returns>A list of all books in the collection.</returns>

        public ActionResult<List<Book>> GetAll()

        {
            var books = _service.GetAll();
            return Ok(books);
        }

        //  GET BOOK BY ID
        [HttpGet("{id}")]
        /// <summary>
        /// Retrieves a book by its ID.
        /// </summary>
        /// <param name="id">The ID of the book to retrieve.</param>
        /// <returns>The requested book if found; otherwise, a 404 Not Found response.</returns>

        public ActionResult<Book> GetById(string id)
        {
            var book = _service.GetById(id);

            if (book == null)
                return NotFound($"Book with ID {id} not found");

            return Ok(book);
        }

        //  CREATE BOOK
        [HttpPost]
        /// <summary>
        /// Creates a new book in the collection.
        /// </summary>
        /// <param name="book">The book to create.</param>
        /// <returns>Book created successfully</returns>

        public IActionResult Create([FromBody] Book book) {
            if (book == null) {
                return BadRequest("Invalid book data");
            }
            try
            {
                _service.Create(book);
                return Ok("Book created successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // handles duplicate
            }
        }

        //  UPDATE BOOK
        [HttpPut("{id}")]
        /// <summary>
        /// Updates an existing book in the collection.
        /// </summary>
        /// <param name="id">The ID of the book to update.</param>
        /// <param name="book">The updated book data.</param>
        /// <returns>Book updated successfully</returns>

        public IActionResult Update(string id, [FromBody] Book book)
        {
            if (book == null)
                return BadRequest("Invalid book data");

            var existingBook = _service.GetById(id);

            if (existingBook == null)
                return NotFound($"Book with ID {id} not found");

            book.Id = id; // ensure correct ID
            _service.Update(id, book);

            return Ok("Book updated successfully");
        }

        //  DELETE BOOK
        [HttpDelete("{id}")]
        /// <summary>
        /// Deletes a book from the collection.
        /// </summary>
        /// <param name="id">The ID of the book to delete.</param>
        /// <returns>Book deleted successfully</returns>

        public IActionResult Delete(string id)
        {
            var existingBook = _service.GetById(id);

            if (existingBook == null)
                return NotFound($"Book with ID {id} not found");

            _service.Delete(id);

            return Ok("Book deleted successfully");
        }

        //  DELETE ALL BOOKS
        [HttpDelete]
        /// <summary>
        /// Deletes all books from the collection.
        /// </summary>
        /// <returns>All books deleted successfully</returns>

        public IActionResult DeleteAll()
        {
            _service.DeleteAll();
            return Ok("All books deleted successfully");
        }
    }
}