using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieCatalogApi.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Range(1800, 2100)]
        public int ReleaseYear { get; set; }

  
        public int DirectorId { get; set; }
        public Director? Director { get; set; }
    }
}
