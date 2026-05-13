using Microsoft.EntityFrameworkCore;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly LibraryContext _context;
        private readonly ILogger<AuthorService> _logger;

        public AuthorService(LibraryContext context, ILogger<AuthorService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            try
            {
                return await _context.Authors
                    .Include(a => a.Books)
                    .OrderBy(a => a.LastName)
                    .ThenBy(a => a.FirstName)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при получении списка авторов");
                throw;
            }
        }

        public async Task<Author?> GetAuthorByIdAsync(int id)
        {
            try
            {
                return await _context.Authors
                    .Include(a => a.Books)
                    .FirstOrDefaultAsync(a => a.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при получении автора с ID {id}");
                throw;
            }
        }

        public async Task<Author> CreateAuthorAsync(Author author)
        {
            try
            {
                author.CreatedAt = DateTime.Now;
                _context.Authors.Add(author);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Создан новый автор: {author.FullName}");
                return author;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании автора");
                throw;
            }
        }

        public async Task<Author?> UpdateAuthorAsync(int id, Author author)
        {
            try
            {
                var existingAuthor = await _context.Authors.FindAsync(id);
                if (existingAuthor == null)
                    return null;

                existingAuthor.FirstName = author.FirstName;
                existingAuthor.LastName = author.LastName;
                existingAuthor.BirthDate = author.BirthDate;
                existingAuthor.Biography = author.Biography;
                existingAuthor.Email = author.Email;
                existingAuthor.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
                _logger.LogInformation($"Обновлен автор: {existingAuthor.FullName}");
                return existingAuthor;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при обновлении автора с ID {id}");
                throw;
            }
        }

        public async Task<bool> DeleteAuthorAsync(int id)
        {
            try
            {
                var author = await _context.Authors
                    .Include(a => a.Books)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (author == null)
                    return false;

                var bookCount = author.Books.Count;
                _context.Authors.Remove(author);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Удален автор: {author.FullName} вместе с {bookCount} книгами");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Ошибка при удалении автора с ID {id}");
                throw;
            }
        }

        public async Task<IEnumerable<Book>> GetAuthorBooksAsync(int authorId)
        {
            try
            {
                return await _context.Books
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

        public async Task<bool> AuthorExistsAsync(int id)
        {
            return await _context.Authors.AnyAsync(a => a.Id == id);
        }

        public async Task<int> GetAuthorBookCountAsync(int authorId)
        {
            return await _context.Books.CountAsync(b => b.AuthorId == authorId);
        }
    }
}