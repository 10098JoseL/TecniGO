using TecniGo.Fronted.Features.Welcome.ViewModels;

namespace TecniGo.Fronted.Features.Welcome.Views;

public partial class ProfileSelectionPage : ContentPage
{
    public const string RouteName = "profile-selection";

    public ProfileSelectionPage(ProfileSelectionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
