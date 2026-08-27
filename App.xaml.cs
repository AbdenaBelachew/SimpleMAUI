namespace MauiPosAssessment;

public partial class App : Application
{
    readonly AppShell shell;

    public App(AppShell shell)
    {
        InitializeComponent();
        this.shell = shell;
    }

    protected override Window CreateWindow(IActivationState? state) => new(shell);
}