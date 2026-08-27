using MauiPosAssessment.ViewModels;
namespace MauiPosAssessment.Views;
public partial class ReceiptPage : ContentPage, IQueryAttributable
{
    readonly ReceiptViewModel vm;

    public ReceiptPage(ReceiptViewModel vm)
    {
        InitializeComponent();
        BindingContext = this.vm = vm;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("orderId", out var value) &&
            int.TryParse(value?.ToString(), out var orderId))
        {
            LoadOrder(orderId);
        }
    }

    public void LoadOrder(int orderId)
    {
        vm.OrderId = orderId;
    }

    async void BackButton_Clicked(object sender, EventArgs e)
    {
        if (Navigation.NavigationStack.Count > 1)
        {
            await Navigation.PopAsync();
            return;
        }

        await Shell.Current.GoToAsync("//checkout");
    }
}
