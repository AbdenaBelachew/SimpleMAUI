using MauiPosAssessment.Views;
using Microsoft.Extensions.DependencyInjection;

namespace MauiPosAssessment.Services;

public class NavigationService
{
    readonly IServiceProvider services;

    public NavigationService(IServiceProvider services)
    {
        this.services = services;
    }

    public Task GoToCheckout()
    {
        var page = services.GetRequiredService<CheckoutPage>();
        return Shell.Current.Navigation.PushAsync(page);
    }

    public Task GoToReceipt(int orderId)
    {
        var page = services.GetRequiredService<ReceiptPage>();
        page.LoadOrder(orderId);
        return Shell.Current.Navigation.PushAsync(page);
    }
}
