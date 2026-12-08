using System.Diagnostics;
using TecniGo.Fronted.Features.Welcome.ViewModels;
#if WINDOWS
using SkiaSharp.Extended.UI.Controls;
#else
using MPowerKit.Lottie;
#endif

namespace TecniGo.Fronted.Features.Welcome.Views;

public partial class WelcomePage : ContentPage
{
	public WelcomePage(WelcomeViewModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
		ConfigureSupportAnimation();
	}

	private void ConfigureSupportAnimation()
	{
#if WINDOWS
		var animation = new SKLottieView
		{
			Source = new SKFileLottieImageSource { File = "welcome-support.json" },
			WidthRequest = 300,
			HeightRequest = 228,
			RepeatCount = -1,
			IsAnimationEnabled = true
		};
		animation.AnimationFailed += OnSkiaAnimationFailed;
#else
		var animation = new LottieView
		{
			Source = "welcome-support.json",
			WidthRequest = 300,
			HeightRequest = 228,
			RepeatMode = RepeatMode.Infinite
		};
		animation.AnimationFailed += OnMpowerKitAnimationFailed;
#endif
		SupportAnimationHost.Content = animation;
	}

	private void OnMpowerKitAnimationFailed(object? sender, Exception exception)
	{
		Debug.WriteLine($"No se pudo cargar la animación de bienvenida: {exception}");
	}

#if WINDOWS
	private void OnSkiaAnimationFailed(object? sender, SKLottieAnimationFailedEventArgs e)
	{
		Debug.WriteLine($"No se pudo cargar la animación de bienvenida: {e.Exception}");
	}
#endif
}
