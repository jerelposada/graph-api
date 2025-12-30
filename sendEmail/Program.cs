using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables(prefix: "GRAPH_")
    .Build();

var graphSettings = configuration.GetSection("Graph").Get<GraphSettings>();

if (graphSettings is null || string.IsNullOrWhiteSpace(graphSettings.TenantId) ||
    string.IsNullOrWhiteSpace(graphSettings.ClientId) || string.IsNullOrWhiteSpace(graphSettings.ClientSecret) ||
    string.IsNullOrWhiteSpace(graphSettings.SenderUpn))
{
    Console.WriteLine("Configuración incompleta. Revisa appsettings.json o variables de entorno GRAPH_*");
    return;
}

var emailService = new GraphEmailService(graphSettings);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Menú");
    Console.WriteLine("1) Enviar correo");
    Console.WriteLine("0) Salir");
    Console.Write("Selecciona una opción: ");
    var option = Console.ReadLine();

    switch (option)
    {
        case "1":
            await SendEmailAsync(emailService, graphSettings);
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}

static async Task SendEmailAsync(GraphEmailService service, GraphSettings settings)
{
    Console.Write("Para (UPN o correo): ");
    var to = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(to))
    {
        Console.WriteLine("El destinatario es obligatorio.");
        return;
    }

    Console.Write("Asunto (Enter para 'Prueba Graph'): ");
    var subject = Console.ReadLine();
    subject = string.IsNullOrWhiteSpace(subject) ? "Prueba Graph" : subject.Trim();

    Console.Write("Cuerpo:");
    var bodyBuilder = new List<string>();
    while (true)
    {
        var line = Console.ReadLine();
        if (string.IsNullOrEmpty(line)) break;
        bodyBuilder.Add(line);
    }
    var body = bodyBuilder.Count > 0 ? string.Join(Environment.NewLine, bodyBuilder) : "Correo de prueba enviado con Microsoft Graph";

    try
    {
        await service.SendMailAsync(to.Trim(), subject, body);
        Console.WriteLine("Correo enviado correctamente.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error al enviar: {ex.Message}");
    }
}

internal sealed record GraphSettings
{
    public string TenantId { get; init; } = string.Empty;
    public string ClientId { get; init; } = string.Empty;
    public string ClientSecret { get; init; } = string.Empty;
    public string SenderUpn { get; init; } = string.Empty;
}
