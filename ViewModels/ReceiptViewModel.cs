using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using MauiPosAssessment.Models;
using MauiPosAssessment.Services;
namespace MauiPosAssessment.ViewModels;
[QueryProperty(nameof(OrderId),"orderId")]
public partial class ReceiptViewModel:ObservableObject{
 readonly DatabaseService db; int orderId; CompletedOrder? order;
 public ObservableCollection<CompletedOrderItem> Items{get;}=new();
 public int OrderId { get=>orderId; set { if(SetProperty(ref orderId,value))_ = Load(); } }
 public CompletedOrder? Order { get=>order; set=>SetProperty(ref order,value); }
 public ReceiptViewModel(DatabaseService db)=>this.db=db;
 async Task Load(){Order=(await db.GetOrders()).FirstOrDefault(x=>x.Id==OrderId);Items.Clear();foreach(var x in await db.GetOrderItems(OrderId))Items.Add(x);}
}
