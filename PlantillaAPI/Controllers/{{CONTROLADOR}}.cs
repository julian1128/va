// ═══════════════════════════════════════════════════════════════════════════
// CONTROLADOR — Maneja las peticiones HTTP y las respuestas
// ═══════════════════════════════════════════════════════════════════════════
//
// ✏️ MODIFICAR:
//    - Línea 17-18: "{{PROYECTO}}" por el nombre de tu proyecto
//    - Línea 23: "{{RUTA}}" por el segmento de URL (ej: "productos", "eventos")
//    - Línea 24: "{{CONTROLADOR}}" por el nombre de tu controlador
//    - Línea 26: "{{SERVICIO}}" por el nombre de tu interfaz de servicio
//    - Todas las apariciones de "{{ENTIDAD}}" por tu modelo
//
// ⚠️ NO TOCAR:
//    - Los atributos [ApiController], [Route], [HttpGet], etc.
//    - Los tipos de retorno IActionResult
//    - Los métodos Ok(), NotFound(), CreatedAtAction(), NoContent()
//    - La estructura general de cada endpoint
//
// 📖 CONCEPTOS:
//    - [ApiController]: activa validación automática y otras funcionalidades
//    - [Route]: define la ruta base de todos los endpoints
//    - [HttpGet/Post/Put/Patch]: indica qué verbo HTTP usa cada método
//    - IActionResult: tipo que representa cualquier respuesta HTTP
//    - [FromBody]: indica que el parámetro viene del body JSON
//
// 💡 CÓDIGOS HTTP:
//    - 200 OK: consulta exitosa, retorna datos
//    - 201 Created: recurso creado exitosamente
//    - 204 No Content: operación exitosa sin datos que retornar
//    - 404 Not Found: el recurso solicitado no existe
//    - 400 Bad Request: datos inválidos (validación automática)
//
// ═══════════════════════════════════════════════════════════════════════════

using {{PROYECTO}}.Interfaces;   // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"
using {{PROYECTO}}.Models;       // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"
using Microsoft.AspNetCore.Mvc;  // ⚠️ NO TOCAR: Necesario para controladores

namespace {{PROYECTO}}.Controllers   // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"
{
    // ⚠️ NO TOCAR: Estos atributos son esenciales
    [ApiController]
    [Route("api/{{RUTA}}")]   // ✏️ MODIFICAR: Reemplaza "{{RUTA}}" (ej: "productos")
    public class {{CONTROLADOR}} : ControllerBase   // ✏️ MODIFICAR: Reemplaza "{{CONTROLADOR}}"
    {
        private readonly {{SERVICIO}} _service;   // ✏️ MODIFICAR: Reemplaza "{{SERVICIO}}"

        // ──────────────────────────────────────────────────────────────────
        // CONSTRUCTOR (⚠️ NO TOCAR)
        // ──────────────────────────────────────────────────────────────────
        // El servicio se inyecta automáticamente gracias al registro
        // en Program.cs. .NET lo instancia y lo pasa aquí.
        
        public {{CONTROLADOR}}({{SERVICIO}} service)   // ✏️ MODIFICAR los nombres
        {
            _service = service;
        }

        // ══════════════════════════════════════════════════════════════════
        // ENDPOINTS — Cada método es una ruta HTTP
        // ══════════════════════════════════════════════════════════════════

        // ──────────────────────────────────────────────────────────────────
        // GET /api/{{RUTA}}
        // ──────────────────────────────────────────────────────────────────
        // Obtiene todos los registros activos
        // Respuesta: 200 OK + array JSON
        
        [HttpGet]   // ⚠️ NO TOCAR
        public IActionResult GetAll() => Ok(_service.GetAll());
        
        // 💡 Ok() retorna HTTP 200 con el resultado serializado a JSON

        // ──────────────────────────────────────────────────────────────────
        // GET /api/{{RUTA}}/{id}
        // ──────────────────────────────────────────────────────────────────
        // Obtiene un registro específico por su ID
        // Parámetro: id (Guid) en la URL
        // Respuestas: 200 OK + objeto JSON, o 404 Not Found
        
        [HttpGet("{id}")]   // ⚠️ NO TOCAR: {id} mapea automáticamente
        public IActionResult GetById(Guid id)
        {
            var entidad = _service.GetById(id);
            
            // Operador ternario: si existe retorna 200, si no retorna 404
            return entidad != null ? Ok(entidad) : NotFound();
        }

        // ──────────────────────────────────────────────────────────────────
        // POST /api/{{RUTA}}
        // ──────────────────────────────────────────────────────────────────
        // Crea un nuevo registro
        // Body: JSON con los campos del modelo (sin el ID)
        // Respuesta: 201 Created + Location header + objeto JSON
        
        [HttpPost]   // ⚠️ NO TOCAR
        public IActionResult Create([FromBody] {{ENTIDAD}} nueva)   // ✏️ MODIFICAR "{{ENTIDAD}}"
        {
            var creado = _service.Create(nueva);
            
            // CreatedAtAction retorna 201 y genera automáticamente la URL
            // del nuevo recurso en el header "Location"
            return CreatedAtAction(
                nameof(GetById),                    // Método que consulta por ID
                new { id = creado.id_{{entidad}} }, // ✏️ MODIFICAR "{{entidad}}"
                creado                              // Objeto completo en el body
            );
        }
        
        // 💡 Ejemplo de respuesta:
        // HTTP 201 Created
        // Location: /api/{{RUTA}}/nuevo-guid-generado-aqui
        // Body: { "id_{{entidad}}": "...", "{{CAMPO_1}}": "...", ... }

        // ──────────────────────────────────────────────────────────────────
        // PUT /api/{{RUTA}}/{id}
        // ──────────────────────────────────────────────────────────────────
        // Actualiza un registro existente
        // Parámetro: id (Guid) en la URL
        // Body: JSON con los campos a modificar
        // Respuestas: 204 No Content (éxito), o 404 Not Found
        
        [HttpPut("{id}")]   // ⚠️ NO TOCAR: Incluye {id} en la ruta
        public IActionResult Update(Guid id, [FromBody] {{ENTIDAD}} editado)   // ✏️ "{{ENTIDAD}}"
        {
            // Si Update retorna true → 204, si retorna false → 404
            return _service.Update(id, editado) ? NoContent() : NotFound();
        }
        
        // 💡 NoContent() es la respuesta estándar para actualizaciones exitosas

        // ──────────────────────────────────────────────────────────────────
        // PATCH /api/{{RUTA}}/{id}/change-status
        // ──────────────────────────────────────────────────────────────────
        // Activa o desactiva un registro (soft delete)
        // Parámetro: id (Guid) en la URL
        // Respuestas: 200 OK + mensaje, o 404 Not Found
        
        [HttpPatch("{id}/change-status")]   // ⚠️ NO TOCAR
        public IActionResult ChangeStatus(Guid id)
        {
            return _service.ChangeStatus(id)
                ? Ok("Estado actualizado correctamente")
                : NotFound();
        }
        
        // 💡 PATCH se usa para actualizaciones parciales (en este caso, solo isActive)

        // ──────────────────────────────────────────────────────────────────
        // ENDPOINTS ADICIONALES (✏️ AGREGAR AQUÍ si los necesitas)
        // ──────────────────────────────────────────────────────────────────
        // Si agregaste métodos en el servicio, crea endpoints aquí:
        //
        // [HttpGet("category/{categoria}")]
        // public IActionResult GetByCategory(string categoria) =>
        //     Ok(_service.GetByCategory(categoria));
        //
        // [HttpDelete("{id}")]  // Hard delete
        // public IActionResult Delete(Guid id) =>
        //     _service.Delete(id) ? NoContent() : NotFound();
    }
}
