using System.Windows.Input;
using TecniGo.Fronted.Features.ClientDashboard.Views;
using TecniGo.Fronted.Services.Presentation;

namespace TecniGo.Fronted.Features.Welcome.ViewModels;

public sealed class ProfileSelectionViewModel
{
    private readonly IUserDialogService _dialogs;

    public ICommand BackCommand { get; }
    public ICommand SelectClientCommand { get; }
    public ICommand SelectTechnicianCommand { get; }

    public ProfileSelectionViewModel(IUserDialogService dialogs)
    {
        _dialogs = dialogs;
        BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        SelectClientCommand = new Command(async () => await Shell.Current.GoToAsync(ClientDashboardPage.RouteName));
        SelectTechnicianCommand = new Command(async () => await _dialogs.ShowComingSoonAsync(
            "Próximamente", "El dashboard para técnicos estará disponible pronto."));
    }
}
