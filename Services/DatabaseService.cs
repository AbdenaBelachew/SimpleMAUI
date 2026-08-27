using SQLite;
using MauiPosAssessment.Models;
namespace MauiPosAssessment.Services;
public class DatabaseService {
 SQLiteAsyncConnection? connection;
 async Task Db(){
  if(connection!=null)return;
  var path=Path.Combine(FileSystem.AppDataDirectory,"maui_pos_assessment.db3");
  connection=new(path,SQLiteOpenFlags.ReadWrite|SQLiteOpenFlags.Create|SQLiteOpenFlags.SharedCache);
  await connection.CreateTableAsync<Product>();
  await connection.CreateTableAsync<CompletedOrder>();
  await connection.CreateTableAsync<CompletedOrderItem>();
  if(await connection.Table<Product>().CountAsync()==0) await connection.InsertAllAsync(new[]{
   new Product{Sku="SKU-001",Name="Espresso",Price=2.50m,Category="Beverages"},
   new Product{Sku="SKU-002",Name="Croissant",Price=3.25m,Category="Bakery"},
   new Product{Sku="SKU-003",Name="Iced Tea",Price=3.00m,Category="Beverages"},
   new Product{Sku="SKU-004",Name="Blueberry Muffin",Price=3.75m,Category="Bakery"},
   new Product{Sku="SKU-005",Name="Bottled Water",Price=1.50m,Category="Beverages"},
   new Product{Sku="SKU-006",Name="Turkey Sandwich",Price=6.95m,Category="Food"}});
 }
 public async Task<List<Product>> GetProducts(){await Db();return await connection!.Table<Product>().ToListAsync();}
 public async Task<bool> SaveCompletedOrder(CompletedOrder order,IEnumerable<CompletedOrderItem> lines){
  await Db();
  try { await connection!.RunInTransactionAsync(c=>{c.Insert(order);foreach(var line in lines){line.OrderId=order.Id;c.Insert(line);}}); return true; } catch { return false; }
 }
 public async Task<List<CompletedOrder>> GetOrders(){await Db();return await connection!.Table<CompletedOrder>().OrderByDescending(x=>x.CreatedAtUtc).ToListAsync();}
 public async Task<List<CompletedOrderItem>> GetOrderItems(int id){await Db();return await connection!.Table<CompletedOrderItem>().Where(x=>x.OrderId==id).ToListAsync();}
}
