using System.ComponentModel.DataAnnotations;
namespace zad5.Models;


public class Room
{
    public int Id{get;set;}
    [Required(ErrorMessage = "Name required")]
    public string Name{get;set;}
    [Required(ErrorMessage = "Building code required")]
    public string BuildingCode{get;set;}
    public int Floor{get;set;}
    [Range(1, int.MaxValue,ErrorMessage = "Capacity must be greater than 0")]
    public int Capacity{get;set;}
    public bool HasProjector{get;set;}
    public bool IsActive{get;set;}
    
    
}