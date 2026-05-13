using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly IBookService _bookService;
        private readonly IAuthorService _authorService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(
            IBookService bookService,
            IAuthorService authorService,
            ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _authorService = authorService;
            _logger = logger;
        }

        // GET: Books
        public async Task<IActionResult> Index(string searchString)
        {
            try
            {
                IEnumerable<Book> books;

                if (!string.IsNullOrEmpty(searchString))
                {
                    books = await _bookService.SearchBooksAsync(searchString);
                    ViewBag.SearchString = searchString;
                }
                else
                {
                    books = await _bookService.GetAllBooksAsync();
                }

                var viewModels = books.Select(b => new BookViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear,
                    Description = b.Description,
                    PageCount = b.PageCount,
                    Genre = b.Genre,
                    IsAvailable = b.IsAvailable,
                    Publisher = b.Publisher,
                    Language = b.Language,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author?.FullName
                });

                return View(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка книг");
                TempData["ErrorMessage"] = "Ошибка при загрузке списка книг";
                return View(new List<BookViewModel>());
            }
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Books/Create
        public async Task<IActionResult> Create()
        {
            await PopulateAuthorsDropDownList();
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,ISBN,PublicationYear,Description,PageCount,Genre,IsAvailable,Publisher,Language,AuthorId")] Book book)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _bookService.CreateBookAsync(book);
                    TempData["SuccessMessage"] = $"Книга '{book.Title}' успешно создана!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при создании книги");
                    ModelState.AddModelError("", "Ошибка при создании книги");
                }
            }

            await PopulateAuthorsDropDownList(book.AuthorId);
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
            {
                return NotFound();
            }

            await PopulateAuthorsDropDownList(book.AuthorId);
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ISBN,PublicationYear,Description,PageCount,Genre,IsAvailable,Publisher,Language,AuthorId")] Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var updatedBook = await _bookService.UpdateBookAsync(id, book);
                    if (updatedBook == null)
                    {
                        return NotFound();
                    }
                    TempData["SuccessMessage"] = $"Книга '{updatedBook.Title}' успешно обновлена!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при обновлении книги");
                    ModelState.AddModelError("", "Ошибка при обновлении книги");
                }
            }

            await PopulateAuthorsDropDownList(book.AuthorId);
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _bookService.GetBookByIdAsync(id.Value);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var book = await _bookService.GetBookByIdAsync(id);
                if (book != null)
                {
                    await _bookService.DeleteBookAsync(id);
                    TempData["SuccessMessage"] = $"Книга '{book.Title}' успешно удалена!";
                }
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении книги");
                TempData["ErrorMessage"] = "Ошибка при удалении книги";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Books/Available
        public async Task<IActionResult> Available()
        {
            try
            {
                var books = await _bookService.GetAvailableBooksAsync();
                var viewModels = books.Select(b => new BookViewModel
                {
                    Id = b.Id,
                    Title = b.Title,
                    ISBN = b.ISBN,
                    PublicationYear = b.PublicationYear,
                    Description = b.Description,
                    PageCount = b.PageCount,
                    Genre = b.Genre,
                    IsAvailable = b.IsAvailable,
                    Publisher = b.Publisher,
                    Language = b.Language,
                    AuthorId = b.AuthorId,
                    AuthorName = b.Author?.FullName
                });

                return View(viewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке доступных книг");
                TempData["ErrorMessage"] = "Ошибка при загрузке доступных книг";
                return View(new List<BookViewModel>());
            }
        }

        private async Task PopulateAuthorsDropDownList(object? selectedAuthor = null)
        {
            var authors = await _authorService.GetAllAuthorsAsync();
            ViewBag.Authors = new SelectList(authors, "Id", "FullName", selectedAuthor);
        }
    }
}