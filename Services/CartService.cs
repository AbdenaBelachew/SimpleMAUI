using System.Collections.ObjectModel;
using MauiPosAssessment.Models;
namespace MauiPosAssessment.Services;
public class CartService {
 public ObservableCollection<CartItem> Items {get;}=new();
 public void Add(Product product){var item=Items.FirstOrDefault(x=>x.Product.Id==product.Id);if(item==null)Items.Add(new(product));else item.Quantity++;}
 public void Increase(CartItem item)=>item.Quantity++;
 public void Decrease(CartItem item){item.Quantity--;if(item.Quantity<=0)Items.Remove(item);}
 public void Remove(CartItem item)=>Items.Remove(item);
 public void Clear()=>Items.Clear();
}
