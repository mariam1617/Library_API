using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Title is required")]
        public string Title { get; set; }

        [Range(0,int.MaxValue, ErrorMessage = "Published year must be integer")]
        public int PublishedYear { get; set; }
    }
}
