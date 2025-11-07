# AgenteRRHH (PoC)

Console app .NET 8 para consultar datos de empleados desde Excel y consumir una API pública de clima.

## Requisitos
- .NET SDK 8
- VS Code + extensión GitHub Copilot (free opcional)
- Excel: coloca `Empleados.xlsx` en la misma carpeta del ejecutable

## Instalar dependencias
```bash
dotnet restore
```

## Ejecutar
```bash
dotnet run -- Empleados.xlsx
```

Comandos soportados:
- `vacaciones <Nombre Apellido>`
- `correo <Nombre Apellido>`
- `puesto <Nombre Apellido>`
- `clima <Nombre Apellido>`

## Datasets sugeridos
Usa los provistos en el curso:
- Empleados.xlsx
- FAQ_RRHH.xlsx
- Interacciones_Agente.xlsx

## Notas
- La API de clima usa Open-Meteo (sin API key) y coordenadas fijas de Lima como demo.
- Ajusta `ClimaService` para mapear ciudad → coordenadas si lo necesitas.