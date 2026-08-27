using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiPosAssessment.Models;
using MauiPosAssessment.Services;
namespace MauiPosAssessment.ViewModels;
public partial class PosViewModel:ObservableObject {
 readonly DatabaseService database; readonly CartService cart; readonly NavigationService navigation; List<Product> allProducts=[]; string searchText=""; string selectedCategory="All"; string emptyCartMessage="Your cart is empty.";
 public ObservableCollection<Product> Products {get;}=new();
 public ObservableCollection<CartItem> CartItems=>cart.Items;
 public IReadOnlyList<string> Categories=>["All","Beverages","Bakery","Food"];
 public string SearchText { get=>searchText; set { if(SetProperty(ref searchText,value))Filter(); } }
 public string SelectedCategory { get=>selectedCategory; set { if(SetProperty(ref selectedCategory,value))Filter(); } }
 public string EmptyCartMessage { get=>emptyCartMessage; set=>SetProperty(ref emptyCartMessage,value); }
 public decimal Subtotal=>CartLogic.Subtotal(CartItems);
 public decimal Tax=>CartLogic.Tax(CartItems);
 public decimal GrandTotal=>CartLogic.GrandTotal(CartItems);
 public bool HasItems=>CartItems.Any();
 public PosViewModel(DatabaseService database,CartService cart,NavigationService navigation){
  this.database=database;this.cart=cart;this.navigation=navigation;cart.Items.CollectionChanged+=CartChanged;
 }
 void CartChanged(object? s,NotifyCollectionChangedEventArgs e){if(e.NewItems!=null)foreach(CartItem x in e.NewItems)x.PropertyChanged+=(_,__)=>Refresh();Refresh();}
 void Refresh(){OnPropertyChanged(nameof(Subtotal));OnPropertyChanged(nameof(Tax));OnPropertyChanged(nameof(GrandTotal));OnPropertyChanged(nameof(HasItems));}
 [RelayCommand] async Task Load(){allProducts=await database.GetProducts();Filter();}
 void Filter(){Products.Clear();foreach(var p in allProducts.Where(p=>(SelectedCategory=="All"||p.Category==SelectedCategory)&&(string.IsNullOrWhiteSpace(SearchText)||p.Name.Contains(SearchText,StringComparison.OrdinalIgnoreCase)||p.Sku.Contains(SearchText,StringComparison.OrdinalIgnoreCase))))Products.Add(p);}
 [RelayCommand] void Add(Product product)=>cart.Add(product);
 [RelayCommand] void Increase(CartItem item)=>cart.Increase(item);
 [RelayCommand] void Decrease(CartItem item)=>cart.Decrease(item);
 [RelayCommand] void Remove(CartItem item)=>cart.Remove(item);
 [RelayCommand] Task OpenOrderHistory()=>navigation.GoToOrderHistory();
 [RelayCommand] async Task ReviewCheckout(){
  if(!HasItems){await Shell.Current.DisplayAlertAsync("Empty cart","Add at least one product before checkout.","OK");return;}
  await navigation.GoToCheckout();
 }
}
