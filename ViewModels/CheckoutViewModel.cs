using System.Collections.ObjectModel;
using System.Collections.Specialized;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiPosAssessment.Models;
using MauiPosAssessment.Services;
using MauiPosAssessment.Views;

namespace MauiPosAssessment.ViewModels;

public partial class CheckoutViewModel : ObservableObject
{
    readonly DatabaseService database;
    readonly CartService cart;
    readonly NavigationService navigation;
    string selectedPaymentMethod = "Cash";

    public CheckoutViewModel(DatabaseService database, CartService cart, NavigationService navigation)
    {
        this.database = database;
        this.cart = cart;
        this.navigation = navigation;

        cart.Items.CollectionChanged += CartChanged;
        foreach (var item in cart.Items)
        {
            item.PropertyChanged += (_, _) => RefreshTotals();
        }
    }

    public ObservableCollection<CartItem> CartItems => cart.Items;
    public IReadOnlyList<string> PaymentMethods => ["Cash", "Card"];
    public decimal Subtotal => CartLogic.Subtotal(CartItems);
    public decimal Tax => CartLogic.Tax(CartItems);
    public decimal GrandTotal => CartLogic.GrandTotal(CartItems);
    public bool HasItems => CartItems.Any();

    public string SelectedPaymentMethod
    {
        get => selectedPaymentMethod;
        set => SetProperty(ref selectedPaymentMethod, value);
    }

    void CartChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            foreach (CartItem item in e.NewItems)
            {
                item.PropertyChanged += (_, _) => RefreshTotals();
            }
        }

        RefreshTotals();
    }

    void RefreshTotals()
    {
        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(Tax));
        OnPropertyChanged(nameof(GrandTotal));
        OnPropertyChanged(nameof(HasItems));
    }

    [RelayCommand]
    async Task BackToCart()
    {
        await Shell.Current.Navigation.PopAsync();
    }

    [RelayCommand]
    async Task Confirm()
    {
        if (!HasItems)
        {
            await Shell.Current.DisplayAlertAsync("Empty cart", "Add at least one product before checkout.", "OK");
            return;
        }

        var order = new CompletedOrder
        {
            OrderNumber = $"POS-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
            CreatedAtUtc = DateTime.UtcNow,
            PaymentMethod = SelectedPaymentMethod,
            Subtotal = Subtotal,
            Tax = Tax,
            GrandTotal = GrandTotal
        };

        var lines = CartItems
            .Select(item => new CompletedOrderItem
            {
                Sku = item.Product.Sku,
                ProductName = item.Product.Name,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity,
                LineTotal = item.LineTotal
            })
            .ToList();

        if (!await database.SaveCompletedOrder(order, lines))
        {
            await Shell.Current.DisplayAlertAsync("Checkout failed", "The order was not saved. The cart was kept.", "OK");
            return;
        }

        var checkoutPage = Shell.Current.Navigation.NavigationStack.LastOrDefault();
        cart.Clear();
        await navigation.GoToReceipt(order.Id);

        if (checkoutPage is CheckoutPage)
        {
            Shell.Current.Navigation.RemovePage(checkoutPage);
        }
    }
}
