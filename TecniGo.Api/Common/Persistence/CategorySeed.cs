using TecniGo.Api.Domain.Entities;

namespace TecniGo.Api.Common.Persistence;

internal static class CategorySeed
{
    private static Guid Id(int number) => Guid.Parse($"00000000-0000-0000-0000-{number:000000000000}");

    public static readonly ServiceCategory[] All =
    [
        new() { Id = Id(1), Name = "Electricidad domiciliaria", IconName = "bolt", Slug = "electricidad-domiciliaria" },
        new() { Id = Id(2), Name = "Mantenimiento de PC", IconName = "computer", Slug = "mantenimiento-de-pc" },
        new() { Id = Id(3), Name = "Formateo e instalación de Windows", IconName = "windows", Slug = "formateo-instalacion-windows" },
        new() { Id = Id(4), Name = "Instalación de software", IconName = "software", Slug = "instalacion-de-software" },
        new() { Id = Id(5), Name = "Reparación de laptops", IconName = "laptop", Slug = "reparacion-de-laptops" },
        new() { Id = Id(6), Name = "Instalación de impresoras", IconName = "printer", Slug = "instalacion-de-impresoras" },
        new() { Id = Id(7), Name = "Redes y WiFi", IconName = "wifi", Slug = "redes-y-wifi" },
        new() { Id = Id(8), Name = "Configuración de routers", IconName = "router", Slug = "configuracion-de-routers" },
        new() { Id = Id(9), Name = "Mantenimiento electrónico", IconName = "circuit", Slug = "mantenimiento-electronico" },
        new() { Id = Id(10), Name = "Cámaras de seguridad", IconName = "camera", Slug = "camaras-de-seguridad" },
        new() { Id = Id(11), Name = "Soporte técnico general", IconName = "support", Slug = "soporte-tecnico-general" },
        new() { Id = Id(12), Name = "Otros", IconName = "tools", Slug = "otros" }
    ];
}
