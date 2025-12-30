using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;

/// <summary>
/// Servicio para enviar correo usando Microsoft Graph con autenticación de app (client credentials).
/// </summary>
internal sealed class GraphEmailService
{
    private readonly GraphSettings _settings;
    private readonly GraphServiceClient _client;

    public GraphEmailService(GraphSettings settings)
    {
        _settings = settings;
        _client = CreateClient(settings);
    }

    private static GraphServiceClient CreateClient(GraphSettings settings)
    {
        var scopes = new[] { "https://graph.microsoft.com/.default" };
        var credential = new ClientSecretCredential(settings.TenantId, settings.ClientId, settings.ClientSecret);
        return new GraphServiceClient(credential, scopes);
    }

    public async Task SendMailAsync(string to, string subject, string body)
    {
        var message = new Message
        {
            Subject = subject,
            Body = new ItemBody
            {
                ContentType = BodyType.Text,
                Content = body
            },
            ToRecipients = new List<Recipient>
            {
                new()
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = to
                    }
                }
            }
        };

        await _client.Users[_settings.SenderUpn].SendMail.PostAsync(
            new Microsoft.Graph.Users.Item.SendMail.SendMailPostRequestBody
            {
                Message = message,
                SaveToSentItems = true
            });
    }
}
