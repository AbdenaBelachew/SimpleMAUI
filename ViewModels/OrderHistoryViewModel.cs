using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiPosAssessment.Models;
using MauiPosAssessment.Services;
namespace MauiPosAssessment.ViewModels;
public partial class OrderHistoryViewModel:ObservableObject{
 readonly DatabaseService db; readonly NavigationService navigation; public ObservableCollection<CompletedOrder> Orders{get;}=new();
 public OrderHistoryViewModel(DatabaseService db,NavigationService navigation){this.db=db;this.navigation=navigation;}
 [RelayCommand] async Task Load(){Orders.Clear();foreach(var o in await db.GetOrders())Orders.Add(o);}
 [RelayCommand] Task BackToCheckout()=>navigation.GoToCashierCheckout();
 [RelayCommand] Task Open(CompletedOrder order)=>navigation.GoToReceipt(order.Id);
}
