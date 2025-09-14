using System.ComponentModel.DataAnnotations;

namespace MovieCatalogApi.Models
{
    public class Director
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        
        public List<Movie> Movies { get; set; } = new();
    }
}
