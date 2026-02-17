// ═══════════════════════════════════════════════════════════════════════════
// MODELO — Define la estructura de datos de tu entidad
// ═══════════════════════════════════════════════════════════════════════════
//
// ✏️ MODIFICAR:
//    - Línea 15: "{{PROYECTO}}" por el nombre de tu proyecto
//    - Línea 17: "{{ENTIDAD}}" por el nombre de tu modelo (singular, PascalCase)
//    - Línea 20: "{{entidad}}" por el nombre en minúsculas (ej: evento, producto)
//    - Líneas 23-30: El campo principal obligatorio (ajusta nombre y mensaje)
//    - Líneas 33-35: Agrega TODOS los campos que necesite tu entidad
//
// ⚠️ NO TOCAR:
//    - Línea 20: El campo "id_{{entidad}}" es obligatorio — es el identificador único
//    - Línea 38: El campo "isActive" es obligatorio — controla el soft delete
//    - Los "using" de la parte superior
//    - La estructura "{ get; set; }" de las propiedades
//
// 📖 CONCEPTOS:
//    - Guid: identificador único universal (128 bits), prácticamente irrepetible
//    - [Required]: valida que el campo no esté vacío/null en las peticiones
//    - [MinLength]: valida que el string tenga al menos N caracteres
//    - { get; set; }: propiedad automática que permite leer y escribir el valor
//    - isActive: 1 = activo, 0 = inactivo. Permite "borrar" sin eliminar de verdad
//
// 💡 TIPOS DE DATOS COMUNES:
//    - string: texto (ej: nombres, descripciones)
//    - int: números enteros (ej: cantidad, edad)
//    - decimal: números decimales (ej: precios, porcentajes)
//    - DateTime: fechas y horas con validación automática
//    - bool: verdadero/falso (mejor que int para flags)
//
// ═══════════════════════════════════════════════════════════════════════════

using System.ComponentModel.DataAnnotations;   // ⚠️ NO TOCAR: Necesario para [Required]

namespace {{PROYECTO}}.Models   // ✏️ MODIFICAR: Reemplaza "{{PROYECTO}}"
{
    public class {{ENTIDAD}}    // ✏️ MODIFICAR: Reemplaza "{{ENTIDAD}}"
    {
        // ──────────────────────────────────────────────────────────────────
        // IDENTIFICADOR ÚNICO (⚠️ NO ELIMINAR)
        // ──────────────────────────────────────────────────────────────────
        // Este campo se genera automáticamente en el servicio.
        // No lo envíes en las peticiones POST — .NET lo crea por ti.
        
        public Guid id_{{entidad}} { get; set; }  // ✏️ MODIFICAR: Reemplaza "{{entidad}}"

        // ──────────────────────────────────────────────────────────────────
        // CAMPO PRINCIPAL OBLIGATORIO
        // ──────────────────────────────────────────────────────────────────
        // ✏️ MODIFICAR: Este es un ejemplo. Ajústalo según tu entidad.
        
        [Required(ErrorMessage = "Debe ingresar el {{CAMPO_1}}")]
        [MinLength(2, ErrorMessage = "La cantidad mínima de caracteres es 2")]
        public string {{CAMPO_1}} { get; set; }

        // ──────────────────────────────────────────────────────────────────
        // CAMPOS ADICIONALES
        // ──────────────────────────────────────────────────────────────────
        // ✏️ AGREGAR AQUÍ todos los campos que necesite tu entidad.
        // 
        // Ejemplos:
        // public string descripcion { get; set; }
        // public decimal precio { get; set; }
        // public DateTime fecha_creacion { get; set; }
        // public int cantidad { get; set; }
        // public bool estaDisponible { get; set; }
        
        public string {{CAMPO_2}} { get; set; }
        public string {{CAMPO_3}} { get; set; }
        
        // ✏️ Agrega más campos según necesites:
        // public string {{CAMPO_N}} { get; set; }

        // ──────────────────────────────────────────────────────────────────
        // SOFT DELETE (⚠️ NO ELIMINAR)
        // ──────────────────────────────────────────────────────────────────
        // Controla si el registro está activo (1) o inactivo/eliminado (0).
        // NO lo elimines — el servicio depende de él para filtrar registros.
        
        public int isActive { get; set; }
        
        // 💡 OPCIONAL: Si prefieres usar bool en lugar de int:
        // public bool isActive { get; set; }
        // (pero tendrás que ajustar las comparaciones en el servicio)
    }
}
