using MauiPosAssessment.ViewModels;

namespace MauiPosAssessment.Views;

public partial class CheckoutPage : ContentPage
{
    public CheckoutPage(CheckoutViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
