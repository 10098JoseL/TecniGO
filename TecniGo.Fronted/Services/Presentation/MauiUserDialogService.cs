namespace TecniGo.Fronted.Services.Presentation;

public sealed class MauiUserDialogService : IUserDialogService
{
    public Task ShowComingSoonAsync(string title, string message)
    {
        var page = Shell.Current;
        return page is null
            ? Task.CompletedTask
            : page.DisplayAlertAsync(title, message, "Entendido");
    }
}
