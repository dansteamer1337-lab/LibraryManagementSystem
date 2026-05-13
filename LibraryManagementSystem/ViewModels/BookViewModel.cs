using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название книги обязательно")]
        [Display(Name = "Название")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "ISBN")]
        [StringLength(20)]
        public string? ISBN { get; set; }

        [Display(Name = "Год издания")]
        [Range(1000, 2024)]
        public int? PublicationYear { get; set; }

        [Display(Name = "Описание")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Количество страниц")]
        [Range(1, 10000)]
        public int? PageCount { get; set; }

        [Display(Name = "Жанр")]
        [StringLength(100)]
        public string? Genre { get; set; }

        [Display(Name = "Доступна")]
        public bool IsAvailable { get; set; }

        [Display(Name = "Издательство")]
        [StringLength(100)]
        public string? Publisher { get; set; }

        [Display(Name = "Язык")]
        [StringLength(50)]
        public string? Language { get; set; }

        [Required(ErrorMessage = "Автор обязателен")]
        [Display(Name = "Автор")]
        public int AuthorId { get; set; }

        [Display(Name = "Автор")]
        public string? AuthorName { get; set; }
    }
}