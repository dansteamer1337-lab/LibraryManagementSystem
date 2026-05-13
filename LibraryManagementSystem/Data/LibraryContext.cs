using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace LibraryManagementSystem.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options)
            : base(options)
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка Author
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Biography)
                    .HasMaxLength(1000);

                entity.Property(e => e.Email)
                    .HasMaxLength(100);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                // Уникальный индекс на полное имя
                entity.HasIndex(e => new { e.FirstName, e.LastName })
                    .IsUnique()
                    .HasDatabaseName("IX_Authors_FullName");

                // Отношение один ко многим с каскадным удалением
                entity.HasMany(e => e.Books)
                    .WithOne(e => e.Author)
                    .HasForeignKey(e => e.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Настройка Book
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(e => e.ISBN)
                    .HasMaxLength(20);

                entity.Property(e => e.Description)
                    .HasMaxLength(1000);

                entity.Property(e => e.Genre)
                    .HasMaxLength(100);

                entity.Property(e => e.Publisher)
                    .HasMaxLength(100);

                entity.Property(e => e.Language)
                    .HasMaxLength(50);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                // Уникальный индекс на ISBN
                entity.HasIndex(e => e.ISBN)
                    .IsUnique()
                    .HasDatabaseName("IX_Books_ISBN")
                    .HasFilter("[ISBN] IS NOT NULL");

                // Индекс для поиска по названию
                entity.HasIndex(e => e.Title)
                    .HasDatabaseName("IX_Books_Title");

                // Индекс для фильтрации по доступности
                entity.HasIndex(e => e.IsAvailable)
                    .HasDatabaseName("IX_Books_IsAvailable");

                // Внешний ключ с каскадным удалением
                entity.HasOne(e => e.Author)
                    .WithMany(e => e.Books)
                    .HasForeignKey(e => e.AuthorId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Добавление тестовых данных
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Добавление тестовых авторов
            modelBuilder.Entity<Author>().HasData(
                new Author
                {
                    Id = 1,
                    FirstName = "Лев",
                    LastName = "Толстой",
                    BirthDate = new DateTime(1828, 9, 9),
                    Biography = "Великий русский писатель и мыслитель",
                    Email = "leo.tolstoy@example.com",
                    CreatedAt = DateTime.Now
                },
                new Author
                {
                    Id = 2,
                    FirstName = "Фёдор",
                    LastName = "Достоевский",
                    BirthDate = new DateTime(1821, 11, 11),
                    Biography = "Русский писатель, мыслитель, философ и публицист",
                    Email = "fedor.dostoevsky@example.com",
                    CreatedAt = DateTime.Now
                }
            );

            // Добавление тестовых книг
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Title = "Война и мир",
                    ISBN = "978-5-17-118560-2",
                    PublicationYear = 1869,
                    Description = "Роман-эпопея о жизни русского общества в эпоху наполеоновских войн",
                    PageCount = 1300,
                    Genre = "Роман-эпопея",
                    IsAvailable = true,
                    Publisher = "АСТ",
                    Language = "Русский",
                    AuthorId = 1,
                    CreatedAt = DateTime.Now
                },
                new Book
                {
                    Id = 2,
                    Title = "Анна Каренина",
                    ISBN = "978-5-17-118561-9",
                    PublicationYear = 1877,
                    Description = "Трагическая история любви замужней женщины",
                    PageCount = 800,
                    Genre = "Роман",
                    IsAvailable = true,
                    Publisher = "АСТ",
                    Language = "Русский",
                    AuthorId = 1,
                    CreatedAt = DateTime.Now
                },
                new Book
                {
                    Id = 3,
                    Title = "Преступление и наказание",
                    ISBN = "978-5-17-118562-6",
                    PublicationYear = 1866,
                    Description = "Роман о моральных дилеммах и искуплении",
                    PageCount = 600,
                    Genre = "Роман",
                    IsAvailable = false,
                    Publisher = "Эксмо",
                    Language = "Русский",
                    AuthorId = 2,
                    CreatedAt = DateTime.Now
                }
            );
        }
    }
}