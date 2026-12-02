# Indicadores de Chile Web
## Realizado en
Este proyecto se está realizando con el lenguaje de programación `C#` con `ASP.NET`.
Además de lo anterior se utiliza `Docker` para empaquetar la aplicación y todas las dependencias.


## `launchSettings.json`
Ejemplo de lo que debería tener el documento `launchSettings.json`
```json
{
  "profiles": {
    "Container (Dockerfile)": {
      "commandName": "Docker",
      "launchBrowser": true,
      "launchUrl": "{Scheme}://{ServiceHost}:{ServicePort}",
      "environmentVariables": {
        "ASPNETCORE_HTTPS_PORTS": "8081",
        "ASPNETCORE_HTTP_PORTS": "8080"
      },
      "publishAllPorts": true,
      "useSSL": true
      
      "apiUrl": "{Scheme}://{ServiceHost}:32771"
    }
  }
}
```
