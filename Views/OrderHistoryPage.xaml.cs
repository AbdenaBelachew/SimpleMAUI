using MauiPosAssessment.ViewModels;
namespace MauiPosAssessment.Views;
public partial class OrderHistoryPage:ContentPage{readonly OrderHistoryViewModel vm;public OrderHistoryPage(OrderHistoryViewModel vm){InitializeComponent();BindingContext=this.vm=vm;}protected override async void OnAppearing(){base.OnAppearing();await vm.LoadCommand.ExecuteAsync(null);}}
