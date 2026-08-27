using SQLite;
namespace MauiPosAssessment.Models;
public class Product {
 [PrimaryKey, AutoIncrement] public int Id {get;set;}
 [Indexed(Unique=true)] public string Sku {get;set;}="";
 public string Name {get;set;}="";
 public decimal Price {get;set;}
 public string Category {get;set;}="";
}
