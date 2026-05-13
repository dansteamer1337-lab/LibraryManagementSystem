using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название книги обязательно")]
        [Display(Name = "Название")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "Название должно содержать от 1 до 200 символов")]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "ISBN")]
        [StringLength(20, ErrorMessage = "ISBN не может превышать 20 символов")]
        [RegularExpression(@"^(97(8|9))?\d{9}(\d|X)$", ErrorMessage = "Неверный формат ISBN")]
        public string? ISBN { get; set; }

        [Display(Name = "Год издания")]
        [Range(1000, 2024, ErrorMessage = "Год издания должен быть между 1000 и 2024")]
        public int? PublicationYear { get; set; }

        [Display(Name = "Описание")]
        [StringLength(1000, ErrorMessage = "Описание не может превышать 1000 символов")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Количество страниц")]
        [Range(1, 10000, ErrorMessage = "Количество страниц должно быть от 1 до 10000")]
        public int? PageCount { get; set; }

        [Display(Name = "Жанр")]
        [StringLength(100, ErrorMessage = "Жанр не может превышать 100 символов")]
        public string? Genre { get; set; }

        [Display(Name = "Доступна")]
        public bool IsAvailable { get; set; } = true;

        [Display(Name = "Издательство")]
        [StringLength(100)]
        public string? Publisher { get; set; }

        [Display(Name = "Язык")]
        [StringLength(50)]
        public string? Language { get; set; }

        [Display(Name = "Дата создания")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Дата обновления")]
        public DateTime? UpdatedAt { get; set; }

        // Foreign key
        [Required(ErrorMessage = "Автор обязателен")]
        [Display(Name = "Автор")]
        public int AuthorId { get; set; }

        // Navigation property
        [Display(Name = "Автор")]
        public virtual Author? Author { get; set; }
    }
}