using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

using System.ComponentModel.DataAnnotations.Schema;

[Table("Book")]
public class Book
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string? Title { get; set; }

    [Required]
    public decimal Price { get; set; }

    [Required]
    public string? Author { get; set; }
    [Required]
    [ForeignKey("Student")]
     public int StudentId{get;set;}

   

     [JsonIgnore]
      public Student? Student {get;set;}
}