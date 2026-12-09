namespace TecniGo.Fronted;

using TecniGo.Fronted.Features.ClientDashboard.Views;
using TecniGo.Fronted.Features.Welcome.Views;

public partial class AppShell : Shell
{
	public AppShell(WelcomePage welcomePage)
	{
		InitializeComponent();
		Items.Add(new ShellContent { Title = "Inicio", Route = "welcome", Content = welcomePage });
		Routing.RegisterRoute(ProfileSelectionPage.RouteName, typeof(ProfileSelectionPage));
		Routing.RegisterRoute(ClientDashboardPage.RouteName, typeof(ClientDashboardPage));
	}
}
