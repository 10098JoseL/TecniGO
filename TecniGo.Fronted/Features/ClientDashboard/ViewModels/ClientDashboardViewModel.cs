using System.Windows.Input;
using IconFont.Maui.FluentIcons;
using Microsoft.Maui.Graphics;
using TecniGo.Fronted.Services.Presentation;

namespace TecniGo.Fronted.Features.ClientDashboard.ViewModels;

public sealed class ClientDashboardViewModel
{
    private readonly IUserDialogService _dialogs;

    public string Location => "Av. Los Laureles 450";
    public string CustomerName => "Carlos";
    public string ActiveRequestCategory => "REPARACIÓN DE LAPTOPS Y PC";
    public string ActiveRequestTitle => "Laptop Dell no enciende tras corte de luz";
    public string AssignedTechnician => "Ing. Marcos Mendoza";
    public string TechnicianStatus => "En camino a tu domicilio";
    public string SearchText { get; set; } = string.Empty;

    public IReadOnlyList<ServiceCategory> Categories { get; }
    public IReadOnlyList<TechnicianSummary> TopTechnicians { get; }

    public ICommand SearchCommand { get; }
    public ICommand PublishProblemCommand { get; }
    public ICommand ViewMapCommand { get; }
    public ICommand ViewAllTechniciansCommand { get; }

    public ClientDashboardViewModel(IUserDialogService dialogs)
    {
        _dialogs = dialogs;

        SearchCommand = new Command(async () => await ShowComingSoonAsync(
            "Búsqueda", "La búsqueda de servicios estará disponible pronto."));
        PublishProblemCommand = new Command(async () => await ShowComingSoonAsync(
            "Publicar un problema", "La creación de solicitudes estará disponible pronto."));
        ViewMapCommand = new Command(async () => await ShowComingSoonAsync(
            "Mapa", "El seguimiento en el mapa estará disponible pronto."));
        ViewAllTechniciansCommand = new Command(async () => await ShowComingSoonAsync(
            "Técnicos", "La lista completa de técnicos estará disponible pronto."));

        Categories =
        [
            CreateCategory("Electricidad domiciliaria", FluentIconsRegular.Flash24, "#F59E0B", "#FFF8E8"),
            CreateCategory("Mantenimiento de equipos", FluentIconsRegular.Desktop24, "#2563EB", "#EEF5FF"),
            CreateCategory("Formateo e instalación de sistemas", FluentIconsRegular.ArrowCounterclockwise24, "#6366F1", "#F0F0FF"),
            CreateCategory("Instalación de programas y sistemas", FluentIconsRegular.Apps24, "#0EA5E9", "#EDF9FF"),
            CreateCategory("Reparación de laptops y PC", FluentIconsRegular.Laptop24, "#7C3AED", "#F5F0FF"),
            CreateCategory("Instalación de impresoras", FluentIconsRegular.Print24, "#0F9F8F", "#EDFCF8"),
            CreateCategory("Instalación de redes y WiFi", FluentIconsRegular.Wifi124, "#16A34A", "#EFFBF2"),
            CreateCategory("Configuración de routers", FluentIconsRegular.Router24, "#0891B2", "#EBFAFC"),
            CreateCategory("Mantenimiento de equipos técnicos", FluentIconsRegular.Wrench24, "#EA580C", "#FFF4EC"),
            CreateCategory("Instalación de cámaras de seguridad", FluentIconsRegular.ScanCamera24, "#EF4444", "#FFF0F1"),
            CreateCategory("Soporte técnico general", FluentIconsRegular.Headset24, "#2563EB", "#EEF5FF"),
            CreateCategory("Otros servicios técnicos", FluentIconsRegular.Wrench24, "#475569", "#F1F4F8")
        ];

        TopTechnicians =
        [
            new TechnicianSummary(
                "Ing. Marcos Mendoza",
                "Especialista en Redes, Laptops y Soporte IT",
                "142 trabajos",
                "A 850 m",
                "4.9",
                "MM",
                Color.FromArgb("#DDEBFF")),
            new TechnicianSummary(
                "Téc. Sofía Paredes",
                "Electricidad Domiciliaria y Cámaras CCTV",
                "110 trabajos",
                "A 1.4 km",
                "4.95",
                "SP",
                Color.FromArgb("#FFE8D6")),
            new TechnicianSummary(
                "Diego Villalobos",
                "Soporte PC, Impresoras y Software",
                "89 trabajos",
                "A 2.1 km",
                "4.8",
                "DV",
                Color.FromArgb("#D9F3EC"))
        ];
    }

    private ServiceCategory CreateCategory(string name, string glyph, string iconColor, string iconBackground)
    {
        var command = new Command(async () => await ShowComingSoonAsync(
            name, $"Las solicitudes de {name.ToLowerInvariant()} estarán disponibles pronto."));

        return new ServiceCategory(
            name,
            glyph,
            Color.FromArgb(iconColor),
            Color.FromArgb(iconBackground),
            command);
    }

    private Task ShowComingSoonAsync(string title, string message) =>
        _dialogs.ShowComingSoonAsync(title, message);
}

public sealed record ServiceCategory(
    string Name,
    string Glyph,
    Color IconColor,
    Color IconBackground,
    ICommand SelectCommand);

public sealed record TechnicianSummary(
    string Name,
    string Specialty,
    string JobCount,
    string Distance,
    string Rating,
    string Initials,
    Color AvatarColor);