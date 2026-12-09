using System.Collections.ObjectModel;

namespace TecniGo.Fronted.Services.Presentation;

public sealed class PrototypeDemoStore
{
    public ObservableCollection<DemoServiceRequest> Requests { get; } =
    [
        new DemoServiceRequest(
            "req-101",
            "Laptop Dell no enciende tras corte de luz",
            5,
            "Reparación de laptops y PC",
            "Anoche hubo un bajón de voltaje y mi laptop Dell Inspiron dejó de dar imagen.",
            "Av. Los Laureles 450, Dpto 302",
            45,
            "Hoy, 3:00 PM",
            "En camino",
            3,
            "1.2 km"),
        new DemoServiceRequest(
            "req-102",
            "Instalación de repetidor WiFi y cableado en 2do piso",
            7,
            "Instalación de redes y WiFi",
            "La señal del router principal no llega bien al estudio del segundo piso.",
            "Calle Las Begonias 189",
            55,
            "Hoy, 5:30 PM",
            "Abierta",
            2,
            "1.8 km"),
        new DemoServiceRequest(
            "req-103",
            "Cortocircuito en llave térmica de cocina",
            1,
            "Electricidad domiciliaria",
            "Al conectar el horno microondas salta la llave diferencial del tablero general.",
            "Jr. San Martín 820",
            60,
            "Mañana, 10:00 AM",
            "Abierta",
            4,
            "3.4 km"),
        new DemoServiceRequest(
            "req-104",
            "Formateo Windows 11 Pro + Office y respaldo",
            3,
            "Formateo e instalación de Windows",
            "Mi PC está muy lenta. Necesito respaldar documentos, formatear e instalar Windows.",
            "Urb. El Bosque Mz C Lt 12",
            35,
            "Mañana, 2:00 PM",
            "Abierta",
            1,
            "4.1 km")
    ];

    public IReadOnlyList<DemoCategory> Categories { get; } =
    [
        new(1, "Electricidad domiciliaria"),
        new(2, "Mantenimiento de computadoras"),
        new(3, "Formateo e instalación de Windows"),
        new(4, "Instalación de programas y software"),
        new(5, "Reparación de laptops y PC"),
        new(6, "Instalación de impresoras"),
        new(7, "Instalación de redes y WiFi"),
        new(8, "Configuración de routers"),
        new(9, "Mantenimiento de equipos electrónicos"),
        new(10, "Instalación de cámaras de seguridad"),
        new(11, "Soporte técnico general"),
        new(12, "Otros servicios técnicos")
    ];

    public IReadOnlyList<DemoTechnician> Technicians { get; } =
    [
        new("tech-1", "Ing. Marcos Mendoza", "Especialista en Redes, Laptops y Soporte IT", 4.9, 142, "850 m", "7 años de experiencia",
            "Ingeniero de Sistemas con experiencia brindando soporte técnico presencial a hogares y oficinas.",
            ["Reparación de laptops y PC", "Instalación de redes y WiFi", "Configuración de routers"]),
        new("tech-2", "Téc. Sofía Paredes", "Electricidad Domiciliaria y Cámaras CCTV", 4.95, 110, "1.4 km", "6 años de experiencia",
            "Técnica electricista especializada en instalaciones residenciales y sistemas de videovigilancia.",
            ["Electricidad domiciliaria", "Instalación de cámaras de seguridad"]),
        new("tech-3", "Diego Villalobos", "Soporte PC, Impresoras y Software", 4.8, 89, "2.1 km", "5 años de experiencia",
            "Especialista en mantenimiento de computadoras, impresoras y software.",
            ["Mantenimiento de computadoras", "Instalación de impresoras", "Instalación de programas y software"])
    ];

    public ObservableCollection<DemoChatMessage> Messages { get; } =
    [
        new("tech", "¡Hola Carlos! Ya revisé los detalles de tu laptop Dell. Llevo herramientas de diagnóstico.", "14:42"),
        new("client", "Genial, te espero en portería.", "14:44"),
        new("tech", "Perfecto, estoy a 4 minutos de tu domicilio.", "14:46")
    ];

    public DemoServiceRequest? SelectedRequest { get; set; }
    public DemoTechnician? SelectedTechnician { get; set; }
    public int SelectedCategoryId { get; set; } = 5;
    public bool TechnicianAvailable { get; set; } = true;
    public int TrackingStep { get; set; } = 2;
    public int RatingStars { get; set; } = 5;
    public string PunctualityRating { get; set; } = "Excelente";
    public string QualityRating { get; set; } = "Impecable";

    public DemoServiceRequest AddRequest(
        string title,
        string description,
        int categoryId,
        string address,
        decimal? budget,
        string schedule)
    {
        var category = Categories.FirstOrDefault(x => x.Id == categoryId) ?? Categories[4];
        var request = new DemoServiceRequest(
            $"demo-{Requests.Count + 1}",
            title,
            category.Id,
            category.Name,
            description,
            address,
            budget ?? 50,
            schedule,
            "Abierta",
            0,
            "0.9 km");

        Requests.Insert(0, request);
        SelectedRequest = request;
        return request;
    }

    public void AddProposal(DemoServiceRequest request, decimal amount, string message, int arrivalMinutes)
    {
        request.ProposalsCount++;
        request.LastDemoProposal = $"{amount:C} · {arrivalMinutes} min · {message}";
    }

    public void SendMessage(string sender, string text)
    {
        Messages.Add(new DemoChatMessage(sender, text, DateTime.Now.ToString("HH:mm")));
    }
}

public sealed class DemoServiceRequest(
    string id,
    string title,
    int categoryId,
    string category,
    string description,
    string address,
    decimal budget,
    string schedule,
    string status,
    int proposalsCount,
    string distance)
{
    public string Id { get; } = id;
    public string Title { get; } = title;
    public int CategoryId { get; } = categoryId;
    public string Category { get; } = category;
    public string Description { get; } = description;
    public string Address { get; } = address;
    public decimal Budget { get; } = budget;
    public string Schedule { get; } = schedule;
    public string Status { get; set; } = status;
    public int ProposalsCount { get; set; } = proposalsCount;
    public string Distance { get; } = distance;
    public string LastDemoProposal { get; set; } = string.Empty;
}

public sealed record DemoCategory(int Id, string Name);

public sealed record DemoTechnician(
    string Id,
    string Name,
    string Specialty,
    double Rating,
    int CompletedJobs,
    string Distance,
    string Experience,
    string Bio,
    IReadOnlyList<string> Specialties);

public sealed record DemoChatMessage(string Sender, string Text, string Time);
