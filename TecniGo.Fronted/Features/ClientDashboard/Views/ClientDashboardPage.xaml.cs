using TecniGo.Fronted.Features.ClientDashboard.ViewModels;

namespace TecniGo.Fronted.Features.ClientDashboard.Views;

public partial class ClientDashboardPage : ContentPage
{
    public const string RouteName = "client-dashboard";

    public ClientDashboardPage(ClientDashboardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
