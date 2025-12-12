using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Models;

public class Post
{
    [HiddenInput]
    public int Id { get; set; }
    
    
    [Required]
    [StringLength(maximumLength: 100, MinimumLength = 2)]
    [Display(Name = "Zawartość postu")]
    public string? Content { get; set; }
    
    [Required]
    [Display(Name = "Autor")]
    public string Author { get; set; }
    
    [DataType(DataType.Date)]
    [Display(Name = "Data publikacji")]
    public DateTime Posted { get; set; }
    
    [Display(Name = "Tagi")]
    public string? Tags { get; set; }
    
    [Display(Name = "Komentarz")]
    public string? Comments { get; set; }
    
    [Display(Name = "Kategoria")]
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz kategorię")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}