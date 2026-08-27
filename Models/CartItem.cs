using CommunityToolkit.Mvvm.ComponentModel;
namespace MauiPosAssessment.Models;
public partial class CartItem : ObservableObject {
 public Product Product {get;}
 int quantity;
 public int Quantity { get=>quantity; set { if(SetProperty(ref quantity,value))OnPropertyChanged(nameof(LineTotal)); } }
 public decimal LineTotal => Product.Price * Quantity;
 public CartItem(Product product,int quantity=1){Product=product;Quantity=quantity;}
}
