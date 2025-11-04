using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Models;

public class Post
{
    [HiddenInput]
    public int Id { get; set; }
    
    /*
    [Required]
    [StringLength(maximumLength: 100, MinimumLength = 2)]
    public string? Name { get; set; }

    
    [EmailAddress]
    public string? Email { get; set; }
    
    [Phone]
    public string? Phone { get; set; }
    */
    
    [Required]
    [StringLength(maximumLength: 100, MinimumLength = 2)]
    [Display(Name = "Imię i nazwisko")]
    public string? Content { get; set; }
    [Display(Name = "Zawartość postu")]
    
    [Required]
    public string Author { get; set; }
    [Display(Name = "nazwa użytkownika")]
    
    [DataType(DataType.Date)]
    public DateTime Posted { get; set; }
    
    public string Tags { get; set; }
    
    
    public string Comments { get; set; }
    
}