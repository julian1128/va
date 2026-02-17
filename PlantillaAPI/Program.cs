// ═══════════════════════════════════════════════════════════════════════════
// PROGRAM.CS — Punto de entrada y configuración de la aplicación
// ═══════════════════════════════════════════════════════════════════════════
// 
// ✏️ MODIFICAR:
//    - Línea 15: Reemplaza "{{PROYECTO}}" por el nombre de tu proyecto
//    - Línea 16: Reemplaza "{{SERVICIO}}" y "{{SERVICIO_IMPL}}" 
//
// ⚠️ NO TOCAR:
//    - La estructura general del archivo
//    - Los métodos AddControllers, AddOpenApi, MapControllers
//    - Los middleware UseHttpsRedirection, UseAuthorization
//
// 📖 CONCEPTOS:
//    - builder: objeto que permite configurar servicios ANTES de construir la app
//    - app: la aplicación ya construida, se usa para configurar el pipeline HTTP
//    - AddScoped: crea una instancia nueva del servicio por cada petición HTTP
//
// ═══════════════════════════════════════════════════════════════════════════

using {{PROYECTO}}.Interfaces;      // ✏️ MODIFICAR: Cambia "{{PROYECTO}}"
using {{PROYECTO}}.Services;        // ✏️ MODIFICAR: Cambia "{{PROYECTO}}"
using Scalar.AspNetCore;            // ⚠️ NO TOCAR: Necesario para Scalar

var builder = WebApplication.CreateBuilder(args);

// ──────────────────────────────────────────────────────────────────────────
// INYECCIÓN DE DEPENDENCIAS
// ──────────────────────────────────────────────────────────────────────────
// Registra servicios en el contenedor de inyección de dependencias.
// "AddScoped" crea una instancia nueva por cada petición HTTP.
//
// ✏️ MODIFICAR estas dos líneas con los nombres de tu interfaz e implementación:

builder.Services.AddScoped<{{SERVICIO}}, {{SERVICIO_IMPL}}>();

// ✏️ SI TIENES MÁS SERVICIOS, agrégalos aquí siguiendo el mismo patrón:
// builder.Services.AddScoped<IOtroServicio, OtroServicio>();

// ──────────────────────────────────────────────────────────────────────────
// CONFIGURACIÓN DE CONTROLADORES Y OPENAPI
// ──────────────────────────────────────────────────────────────────────────
// ⚠️ NO TOCAR: Son esenciales para que funcionen los controladores

builder.Services.AddControllers();  // Habilita los controladores de la API
builder.Services.AddOpenApi();      // Genera documentación OpenAPI automáticamente

var app = builder.Build();

// ──────────────────────────────────────────────────────────────────────────
// CONFIGURACIÓN DEL PIPELINE HTTP (solo en desarrollo)
// ──────────────────────────────────────────────────────────────────────────
// Estas líneas solo se ejecutan cuando ASPNETCORE_ENVIRONMENT = Development
// En producción, estas herramientas NO estarán disponibles por seguridad

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();               // Expone el JSON en /openapi/v1.json
    app.MapScalarApiReference();    // Expone la interfaz visual en /scalar
}

// ──────────────────────────────────────────────────────────────────────────
// MIDDLEWARES GLOBALES
// ──────────────────────────────────────────────────────────────────────────
// ⚠️ NO TOCAR: El orden importa. Se ejecutan en el orden en que aparecen aquí.

app.UseHttpsRedirection();          // Redirige HTTP → HTTPS automáticamente
app.UseAuthorization();             // Habilita el middleware de autorización
app.MapControllers();               // Registra las rutas de los controladores

// ──────────────────────────────────────────────────────────────────────────
// ARRANCAR EL SERVIDOR
// ──────────────────────────────────────────────────────────────────────────
// ⚠️ NO TOCAR: Esta línea debe ser siempre la última

app.Run();  // Bloquea el programa aquí y arranca el servidor web
