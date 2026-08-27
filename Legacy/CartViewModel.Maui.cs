using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace MauiPosAssessment.Legacy;
public partial class CartViewModel:ObservableObject{
 decimal discountPercent;
 public ObservableCollection<CartItem> Items{get;}=new();
 public decimal DiscountPercent { get=>discountPercent; set=>SetProperty(ref discountPercent,value); }
 public decimal GetTotal(){var total=Items.Sum(x=>x.Price*x.Quantity);return total-(total*(Math.Clamp(DiscountPercent,0,100)/100m));}
 [RelayCommand] void ApplyDiscount(decimal percent)=>DiscountPercent=Math.Clamp(percent,0,100);
}
public class CartItem{public decimal Price{get;set;}public int Quantity{get;set;}}
