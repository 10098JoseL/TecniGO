using System.Windows.Input;
using TecniGo.Fronted.Services.Presentation;

namespace TecniGo.Fronted.Features.Welcome.ViewModels;

public sealed class WelcomeViewModel
{
    public ICommand StartCommand { get; }
    public ICommand SignInCommand { get; }

    public WelcomeViewModel(IUserDialogService dialogs)
    {
        StartCommand = new Command(async () => await dialogs.ShowComingSoonAsync(
            "Próximamente", "La creación de cuenta estará disponible pronto."));
        SignInCommand = new Command(async () => await dialogs.ShowComingSoonAsync(
            "Próximamente", "El inicio de sesión estará disponible pronto."));
    }
}
