using SQLite;
namespace MauiPosAssessment.Models;
public class CompletedOrder {
 [PrimaryKey,AutoIncrement] public int Id {get;set;}
 [Indexed] public string OrderNumber {get;set;}="";
 public DateTime CreatedAtUtc {get;set;}
 public string PaymentMethod {get;set;}="";
 public decimal Subtotal {get;set;}
 public decimal Tax {get;set;}
 public decimal GrandTotal {get;set;}
}
