# sendEmail (POC API auth)

Console app que envía correo via Microsoft Graph usando autenticación de aplicación (client credentials).

## Configuración Azure AD / Entra ID
1. Registra una app (tipo: `Accounts in this org directory only`).
2. Crea un **Client secret** y guarda el valor.
3. Permisos de aplicación: agrega **Mail.Send**; concede consentimiento de administrador.
4. Asigna una identidad de remitente permitida: 
   - O bien asigna el rol **Exchange Mailbox:** crear una app con acceso a buzón (Graphed `ApplicationAccessPolicy`).
   - Crea una Application Access Policy para limitar remitente (`New-ApplicationAccessPolicy -AppId <clientId> -PolicyScopeGroupId <group or mailbox> -AccessRight RestrictAccess -Description "App send mail"`).
5. Anota TenantId, ClientId, ClientSecret y el UPN del remitente autorizado.

## Configuración local
Edita `appsettings.json` o usa variables de entorno (prefijo `GRAPH_`).
```json
{
  "Graph": {
    "TenantId": "<tenant-id>",
    "ClientId": "<client-id>",
    "ClientSecret": "<client-secret>",
    "SenderUpn": "<remitente-upn>"
  }
}
```
Variables equivalentes: `GRAPH_Graph__TenantId`, `GRAPH_Graph__ClientId`, `GRAPH_Graph__ClientSecret`, `GRAPH_Graph__SenderUpn`.

## Ejecutar
```powershell
dotnet restore
dotnet run
```
Menú: 1) Enviar correo  0) Salir.

## Notas
- La autenticación es app-only (client credentials) con `ClientSecretCredential` y scope `.default` (recomendado por Microsoft para backends/API).
- Requiere que el remitente esté autorizado mediante Application Access Policy en Exchange Online.
- `SaveToSentItems = true` guarda en enviados si la directiva lo permite.

