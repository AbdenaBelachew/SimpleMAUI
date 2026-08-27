using MauiPosAssessment.ViewModels;
namespace MauiPosAssessment.Views;
public partial class PosPage:ContentPage{
 readonly PosViewModel vm; public PosPage(PosViewModel vm){InitializeComponent();BindingContext=this.vm=vm;}
 protected override async void OnAppearing(){base.OnAppearing();await vm.LoadCommand.ExecuteAsync(null);}
}
