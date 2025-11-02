using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStoreApi.Models
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Publisher { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; }

        [Required, MaxLength(100)]
        public string AuthorLastName { get; set; }

        [Required, MaxLength(100)]
        public string AuthorFirstName { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }

        public int? PublicationYear { get; set; }

        [NotMapped]
        public string MlaCitation => $"{AuthorLastName}, {AuthorFirstName}. {Title}. {Publisher}{(PublicationYear.HasValue ? $", {PublicationYear}" : ".")}";

        [NotMapped]
        public string ChicagoCitation => $"{AuthorLastName}, {AuthorFirstName}. {Title}. {Publisher}{(PublicationYear.HasValue ? $", {PublicationYear}" : ".")}";
    }
}
