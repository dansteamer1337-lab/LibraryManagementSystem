using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class BookService : IBookService
    {
        private readonly LibraryContext _context;
        private readonly ILogger<BookService> _logger;

        public BookService(LibraryContext context, ILogger<BookService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            try
            {
                return await _context.Books
                    .Include(b => b.Author)
                    .OrderBy(b => b.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка книг");
                throw;
            }
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            try
            {
                return await _context.Books
                    .Include(b => b.Author)
                    .FirstOrDefaultAsync(b => b.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при получении книги с ID {id}");
                throw;
            }
        }

        public async Task<Book> CreateBookAsync(Book book)
        {
            try
            {
                book.CreatedAt = DateTime.Now;
                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Создана новая книга: {book.Title}");
                return book;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании книги");
                throw;
            }
        }

        public async Task<Book?> UpdateBookAsync(int id, Book book)
        {
            try
            {
                var existingBook = await _context.Books.FindAsync(id);
                if (existingBook == null)
                    return null;

                existingBook.Title = book.Title;
                existingBook.ISBN = book.ISBN;
                existingBook.PublicationYear = book.PublicationYear;
                existingBook.Description = book.Description;
                existingBook.PageCount = book.PageCount;
                existingBook.Genre = book.Genre;
                existingBook.IsAvailable = book.IsAvailable;
                existingBook.Publisher = book.Publisher;
                existingBook.Language = book.Language;
                existingBook.AuthorId = book.AuthorId;
                existingBook.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                _logger.LogInformation($"Обновлена книга: {existingBook.Title}");
                return existingBook;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при обновлении книги с ID {id}");
                throw;
            }
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            try
            {
                var book = await _context.Books.FindAsync(id);
                if (book == null)
                    return false;

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Удалена книга: {book.Title}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при удалении книги с ID {id}");
                throw;
            }
        }

        public async Task<IEnumerable<Book>> GetBooksByAuthorAsync(int authorId)
        {
            try
            {
                return await _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.AuthorId == authorId)
                    .OrderBy(b => b.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при получении книг автора с ID {authorId}");
                throw;
            }
        }

        public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
        {
            try
            {
                return await _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.IsAvailable)
                    .OrderBy(b => b.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении доступных книг");
                throw;
            }
        }

        public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return await GetAllBooksAsync();

                searchTerm = searchTerm.ToLower();
                return await _context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.ToLower().Contains(searchTerm) ||
                                (b.ISBN != null && b.ISBN.Contains(searchTerm)) ||
                                (b.Genre != null && b.Genre.ToLower().Contains(searchTerm)) ||
                                (b.Author != null && (b.Author.FirstName.ToLower().Contains(searchTerm) ||
                                                     b.Author.LastName.ToLower().Contains(searchTerm))))
                    .OrderBy(b => b.Title)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при поиске книг");
                throw;
            }
        }
    }
}