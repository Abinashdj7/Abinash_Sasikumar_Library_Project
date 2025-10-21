using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Abinash_Sasikumar_Library_Project
{
    public class Author
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Bio { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string Nationality { get; set; }

        
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
