namespace TecniGo.Fronted;

using TecniGo.Fronted.Features.Welcome.Views;

public partial class AppShell : Shell
{
	public AppShell(WelcomePage welcomePage)
	{
		InitializeComponent();
		Items.Add(new ShellContent { Title = "Inicio", Route = "welcome", Content = welcomePage });
	}
}
