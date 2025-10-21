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
    public string? Content { get; set; }
    
    [Required]
    public string Author { get; set; }
    
    [DataType(DataType.Date)]
    public DateTime Posted { get; set; }
    
    [Required]
    public string Tags { get; set; }
    
    [Required]
    public string Comments { get; set; }
    
}