// ═══════════════════════════════════════════════════════════════════════════
// INTERFAZ DEL SERVICIO — Contrato de operaciones
// ═══════════════════════════════════════════════════════════════════════════
//
// ✏️ MODIFICAR:
//    - Línea 14: "{{PROYECTO}}" por el nombre de tu proyecto
//    - Línea 16: "{{SERVICIO}}" por el nombre de tu interfaz (ej: IProductosService)
//    - Líneas 18-22: "{{ENTIDAD}}" por el nombre de tu modelo
//
// ⚠️ NO TOCAR:
//    - Los nombres de los métodos (GetAll, GetById, Create, Update, ChangeStatus)
//    - Los tipos de retorno (List<>, bool)
//    - La estructura general de la interfaz
//
// 📖 CONCEPTOS:
//    - interface: define QUÉ debe hacer el servicio, no CÓMO lo hace
//    - List<{{ENTIDAD}}>: una lista de objetos del tipo de tu modelo
//    - Guid: el tipo de dato del ID único
//    - bool: retorna true si la operación tuvo éxito, false si falló
//
// 💡 ¿PARA QUÉ SIRVE?
//    Permite que el controlador no dependa directamente de la implementación.
//    Si mañana cambias la lista en memoria por una base de datos, solo 
//    reemplazas el servicio sin tocar el controlador.
//
// ═══════════════════════════════════════════════════════════════════════════

using {{PROYECTO}}.Models;   // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"

namespace {{PROYECTO}}.Interfaces   // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"
{
    public interface {{SERVICIO}}   // ✏️ MODIFICAR: Reemplaza "{{SERVICIO}}"
    {
        // ──────────────────────────────────────────────────────────────────
        // OPERACIONES BÁSICAS (⚠️ NO CAMBIAR los nombres de métodos)
        // ──────────────────────────────────────────────────────────────────
        // Estos nombres están conectados con el controlador. Si los cambias
        // aquí, también tienes que cambiarlos en el servicio y en el controlador.
        
        /// <summary>
        /// Obtiene todos los registros activos (isActive = 1)
        /// </summary>
        List<{{ENTIDAD}}> GetAll();   // ✏️ MODIFICAR: Reemplaza "{{ENTIDAD}}"

        /// <summary>
        /// Busca un registro por su ID único
        /// </summary>
        /// <param name="id">El Guid del registro</param>
        /// <returns>El objeto si existe, null si no se encuentra</returns>
        {{ENTIDAD}} GetById(Guid id);   // ✏️ MODIFICAR: Reemplaza "{{ENTIDAD}}"

        /// <summary>
        /// Crea un nuevo registro y le asigna un ID automáticamente
        /// </summary>
        /// <param name="entidad">El objeto a crear (sin ID)</param>
        /// <returns>El objeto creado con su nuevo ID</returns>
        {{ENTIDAD}} Create({{ENTIDAD}} entidad);   // ✏️ MODIFICAR: Reemplaza "{{ENTIDAD}}"

        /// <summary>
        /// Actualiza los campos de un registro existente
        /// </summary>
        /// <param name="id">El ID del registro a actualizar</param>
        /// <param name="entidad">El objeto con los nuevos valores</param>
        /// <returns>true si se actualizó, false si el ID no existe</returns>
        bool Update(Guid id, {{ENTIDAD}} entidad);   // ✏️ MODIFICAR: Reemplaza "{{ENTIDAD}}"

        /// <summary>
        /// Alterna el estado activo/inactivo del registro (soft delete)
        /// </summary>
        /// <param name="id">El ID del registro</param>
        /// <returns>true si se cambió, false si el ID no existe</returns>
        bool ChangeStatus(Guid id);
        
        // ──────────────────────────────────────────────────────────────────
        // MÉTODOS ADICIONALES (✏️ AGREGAR AQUÍ si los necesitas)
        // ──────────────────────────────────────────────────────────────────
        // Ejemplos de métodos personalizados que podrías agregar:
        //
        // List<{{ENTIDAD}}> GetByCategory(string categoria);
        // {{ENTIDAD}} GetByName(string nombre);
        // bool Delete(Guid id);  // Hard delete (elimina físicamente)
        // List<{{ENTIDAD}}> Search(string searchTerm);
    }
}
