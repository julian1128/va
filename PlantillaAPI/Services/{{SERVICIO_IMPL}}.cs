// ═══════════════════════════════════════════════════════════════════════════
// SERVICIO — Implementación de la lógica de negocio
// ═══════════════════════════════════════════════════════════════════════════
//
// ✏️ MODIFICAR:
//    - Línea 16-17: "{{PROYECTO}}" por el nombre de tu proyecto
//    - Línea 21: "{{SERVICIO_IMPL}}" y "{{SERVICIO}}" por tus nombres
//    - Línea 23: "{{ENTIDAD}}" y "{{entidades}}" por tu modelo y su plural
//    - Línea 26-32: Los campos del registro de ejemplo
//    - Líneas 71-75: Los campos que se actualizan en Update()
//
// ⚠️ NO TOCAR:
//    - La palabra "static" en la lista (línea 23)
//    - La lógica de GetAll, GetById, Create, ChangeStatus
//    - Los return true/false en Update y ChangeStatus
//    - El Guid.NewGuid() en Create
//
// 📖 CONCEPTOS:
//    - static: hace que TODOS los requests compartan la misma lista en memoria
//    - LINQ: .Where(), .FirstOrDefault(), .ToList() son métodos de consulta
//    - Guid.NewGuid(): genera un ID único aleatorio de 128 bits
//    - isActive: 1 = visible, 0 = oculto (soft delete)
//
// 💡 IMPORTANTE:
//    Esta lista en memoria es temporal. Al reiniciar el servidor, se pierden
//    todos los datos. Para persistencia real, usa una base de datos.
//
// ═══════════════════════════════════════════════════════════════════════════

using {{PROYECTO}}.Interfaces;   // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"
using {{PROYECTO}}.Models;       // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"

namespace {{PROYECTO}}.Services   // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"
{
    // ✏️ MODIFICAR: Reemplaza "{{SERVICIO_IMPL}}" y "{{SERVICIO}}"
    public class {{SERVICIO_IMPL}} : {{SERVICIO}}
    {
        // ──────────────────────────────────────────────────────────────────
        // LISTA EN MEMORIA (⚠️ NO ELIMINAR "static")
        // ──────────────────────────────────────────────────────────────────
        // Esta lista actúa como base de datos temporal.
        // - "static": todos los requests HTTP comparten la misma lista
        // - Se inicializa con un registro de ejemplo
        // - Al reiniciar el servidor, se pierden todos los cambios
        
        // ✏️ MODIFICAR: Reemplaza "{{ENTIDAD}}" y "{{entidades}}"
        private static List<{{ENTIDAD}}> _{{entidades}} = new List<{{ENTIDAD}}>
        {
            // ✏️ MODIFICAR: Ajusta los campos según tu modelo
            new {{ENTIDAD}}
            {
                id_{{entidad}} = Guid.NewGuid(),     // Genera un ID único aleatorio
                {{CAMPO_1}} = "Ejemplo inicial",     // ✏️ Cambia el valor
                {{CAMPO_2}} = "Valor de ejemplo",    // ✏️ Cambia el valor
                {{CAMPO_3}} = "Otro valor",          // ✏️ Cambia el valor
                isActive = 1                         // ⚠️ NO CAMBIAR: 1 = activo
            }
        };

        // ──────────────────────────────────────────────────────────────────
        // OBTENER TODOS LOS REGISTROS ACTIVOS
        // ──────────────────────────────────────────────────────────────────
        // ⚠️ NO TOCAR: Filtra solo los que tienen isActive == 1
        
        public List<{{ENTIDAD}}> GetAll() => 
            _{{entidades}}.Where(e => e.isActive == 1).ToList();
        
        // 💡 Esto es equivalente a escribir:
        // public List<{{ENTIDAD}}> GetAll()
        // {
        //     return _{{entidades}}.Where(e => e.isActive == 1).ToList();
        // }

        // ──────────────────────────────────────────────────────────────────
        // OBTENER POR ID
        // ──────────────────────────────────────────────────────────────────
        // ⚠️ NO TOCAR: Retorna null si no existe (no lanza excepción)
        
        public {{ENTIDAD}} GetById(Guid id) => 
            _{{entidades}}.FirstOrDefault(e => e.id_{{entidad}} == id);
        
        // 💡 FirstOrDefault: busca el primero que cumpla la condición
        //    Si no lo encuentra, retorna null en lugar de dar error

        // ──────────────────────────────────────────────────────────────────
        // CREAR NUEVO REGISTRO
        // ──────────────────────────────────────────────────────────────────
        // ⚠️ NO TOCAR: El Guid.NewGuid() es esencial
        
        public {{ENTIDAD}} Create({{ENTIDAD}} nueva)
        {
            // Genera un ID único automáticamente
            nueva.id_{{entidad}} = Guid.NewGuid();
            
            // Por defecto, todos los registros nuevos empiezan activos
            nueva.isActive = 1;
            
            // Agrega el objeto a la lista
            _{{entidades}}.Add(nueva);
            
            // Retorna el objeto con su nuevo ID para enviarlo al cliente
            return nueva;
        }

        // ──────────────────────────────────────────────────────────────────
        // ACTUALIZAR REGISTRO EXISTENTE
        // ──────────────────────────────────────────────────────────────────
        
        public bool Update(Guid id, {{ENTIDAD}} editado)
        {
            // Busca si el registro existe
            var existe = GetById(id);
            if (existe == null) return false;   // Si no existe, retorna false

            // ✏️ MODIFICAR: Actualiza solo los campos que necesites cambiar
            // ⚠️ NO actualices "id_{{entidad}}" ni "isActive" aquí
            
            existe.{{CAMPO_1}} = editado.{{CAMPO_1}};
            existe.{{CAMPO_2}} = editado.{{CAMPO_2}};
            existe.{{CAMPO_3}} = editado.{{CAMPO_3}};
            
            // ✏️ Agrega más campos si los tienes:
            // existe.{{CAMPO_N}} = editado.{{CAMPO_N}};

            return true;   // Retorna true indicando que se actualizó
        }

        // ──────────────────────────────────────────────────────────────────
        // CAMBIAR ESTADO ACTIVO/INACTIVO (Soft Delete)
        // ──────────────────────────────────────────────────────────────────
        // ⚠️ NO TOCAR: Esta lógica es la correcta para el toggle
        
        public bool ChangeStatus(Guid id)
        {
            var existe = GetById(id);
            if (existe == null) return false;

            // Operador ternario: si es 1 lo pone en 0, si es 0 lo pone en 1
            existe.isActive = existe.isActive == 1 ? 0 : 1;

            return true;
        }
        
        // ──────────────────────────────────────────────────────────────────
        // MÉTODOS ADICIONALES (✏️ AGREGAR AQUÍ si los necesitas)
        // ──────────────────────────────────────────────────────────────────
        // Si agregaste métodos en la interfaz, impleméntalos aquí:
        //
        // public List<{{ENTIDAD}}> GetByCategory(string categoria) =>
        //     _{{entidades}}.Where(e => e.categoria == categoria && e.isActive == 1).ToList();
        //
        // public bool Delete(Guid id)  // Hard delete
        // {
        //     var existe = GetById(id);
        //     if (existe == null) return false;
        //     _{{entidades}}.Remove(existe);
        //     return true;
        // }
    }
}
