using MauiPosAssessment.Views;
using Microsoft.Extensions.DependencyInjection;

namespace MauiPosAssessment;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        PosContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<PosPage>());
        OrderHistoryContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<OrderHistoryPage>());
    }
}