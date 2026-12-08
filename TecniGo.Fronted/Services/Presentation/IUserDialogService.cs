namespace TecniGo.Fronted.Services.Presentation;

public interface IUserDialogService
{
    Task ShowComingSoonAsync(string title, string message);
}
