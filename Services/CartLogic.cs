using MauiPosAssessment.Models;
namespace MauiPosAssessment.Services;
public static class CartLogic {
 public const decimal TaxRate = 0.085m;
 public static decimal Subtotal(IEnumerable<CartItem> items) =>
   items.Where(x=>x.Quantity>0).Sum(x=>x.Product.Price*x.Quantity);
 public static decimal Tax(IEnumerable<CartItem> items) =>
   Math.Round(Subtotal(items)*TaxRate,2,MidpointRounding.AwayFromZero);
 public static decimal GrandTotal(IEnumerable<CartItem> items) => Subtotal(items)+Tax(items);
}
