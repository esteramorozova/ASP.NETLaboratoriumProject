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
    [Display(Name = "Zawartość postu")]
    public string? Content { get; set; }
    
    [Required]
    [Display(Name = "Nazwa użytkownika")]
    public string Author { get; set; }
    
    [DataType(DataType.Date)]
    public DateTime Posted { get; set; }
    
    public string? Tags { get; set; }
    
    
    public string? Comments { get; set; }
    
}