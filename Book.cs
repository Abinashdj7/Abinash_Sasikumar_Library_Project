using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Abinash_Sasikumar_Library_Project
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Genre { get; set; }

        public int YearPublished { get; set; }

        
        public int? AuthorId { get; set; }

        
        public Author? Author { get; set; }
    }
}
