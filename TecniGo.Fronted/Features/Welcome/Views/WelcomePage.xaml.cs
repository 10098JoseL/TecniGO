using System.Diagnostics;
using TecniGo.Fronted.Features.Welcome.ViewModels;

namespace TecniGo.Fronted.Features.Welcome.Views;

public partial class WelcomePage : ContentPage
{
	public WelcomePage(WelcomeViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	private static void OnLottieAnimationFailed(object? sender, Exception exception)
	{
		Debug.WriteLine($"No se pudo cargar la animación de bienvenida: {exception}");
	}
}
