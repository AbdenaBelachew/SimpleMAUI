using SQLite;
namespace MauiPosAssessment.Models;
public class CompletedOrderItem {
 [PrimaryKey,AutoIncrement] public int Id {get;set;}
 [Indexed] public int OrderId {get;set;}
 public string Sku {get;set;}="";
 public string ProductName {get;set;}="";
 public decimal UnitPrice {get;set;}
 public int Quantity {get;set;}
 public decimal LineTotal {get;set;}
}
