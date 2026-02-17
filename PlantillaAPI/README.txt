# 🎯 PLANTILLA DE API REST EN .NET 10

Esta plantilla contiene un proyecto completo de API REST con arquitectura en capas, listo para personalizar con tus propios modelos y lógica de negocio.

---

## 📋 CONTENIDO DE LA PLANTILLA

```
PlantillaAPI/
├── Controllers/          # Capa de presentación (endpoints HTTP)
│   └── {{CONTROLADOR}}.cs
├── Models/              # Capa de datos (estructura de entidades)
│   └── {{ENTIDAD}}.cs
├── Interfaces/          # Contratos de servicios
│   └── {{SERVICIO}}.cs
├── Services/            # Capa de lógica de negocio
│   └── {{SERVICIO_IMPL}}.cs
├── Properties/
│   └── launchSettings.json
├── Program.cs           # Configuración y arranque de la app
├── {{PROYECTO}}.csproj  # Definición del proyecto
├── {{PROYECTO}}.http    # Archivo de pruebas HTTP
├── appsettings.json
├── appsettings.Development.json
└── README.txt           # Este archivo
```

---

## 🔧 REQUISITOS

- .NET SDK 10.0 o superior
- Visual Studio 2022 (recomendado) o VS Code
- Windows (la plantilla está optimizada para Windows)

Verificar instalación:
```
dotnet --version
```

---

## 📝 PASO A PASO PARA USAR LA PLANTILLA

### 1️⃣ DEFINIR TUS VARIABLES

Antes de empezar, decide los nombres de tu proyecto. Anótalos aquí:

| Variable | Tu valor |
|---|---|
| {{PROYECTO}} | ________________ (ej: ApiProductos, ApiClientes) |
| {{ENTIDAD}} | ________________ (ej: Producto, Cliente) en SINGULAR |
| {{entidad}} | ________________ (igual que arriba pero en minúsculas) |
| {{ENTIDADES}} | ________________ (ej: _productos, _clientes) |
| {{SERVICIO}} | ________________ (ej: IProductosService, IClientesService) |
| {{SERVICIO_IMPL}} | ________________ (ej: ProductosService, ClientesService) |
| {{CONTROLADOR}} | ________________ (ej: ProductosController, ClientesController) |
| {{RUTA}} | ________________ (ej: productos, clientes) en minúsculas |
| {{CAMPO_1}} | ________________ (primer campo importante de tu modelo) |
| {{CAMPO_2}} | ________________ (segundo campo) |
| {{CAMPO_3}} | ________________ (tercer campo) |

### 2️⃣ COPIAR LA PLANTILLA

1. Copia toda la carpeta `PlantillaAPI` a una nueva ubicación
2. Renombra la carpeta con el nombre de tu proyecto
3. Renombra el archivo `{{PROYECTO}}.csproj` con tu nombre de proyecto
4. Renombra el archivo `{{PROYECTO}}.http` con tu nombre de proyecto

### 3️⃣ BUSCAR Y REEMPLAZAR

Abre **TODOS** los archivos `.cs`, `.csproj`, `.http` y realiza estas sustituciones:

**OPCIÓN A: Con Visual Studio**
1. Presiona `Ctrl + Shift + H` (buscar y reemplazar en archivos)
2. Haz las sustituciones una por una en el siguiente orden:

   ```
   Buscar: {{PROYECTO}}          Reemplazar por: TuNombreDeProyecto
   Buscar: {{ENTIDAD}}           Reemplazar por: TuEntidad
   Buscar: {{entidad}}           Reemplazar por: tuentidad
   Buscar: {{ENTIDADES}}         Reemplazar por: _tusentidades
   Buscar: {{SERVICIO}}          Reemplazar por: ITuServicio
   Buscar: {{SERVICIO_IMPL}}     Reemplazar por: TuServicio
   Buscar: {{CONTROLADOR}}       Reemplazar por: TuControlador
   Buscar: {{RUTA}}              Reemplazar por: turuta
   Buscar: {{CAMPO_1}}           Reemplazar por: tucampo1
   Buscar: {{CAMPO_2}}           Reemplazar por: tucampo2
   Buscar: {{CAMPO_3}}           Reemplazar por: tucampo3
   ```

**OPCIÓN B: Con VS Code**
1. Presiona `Ctrl + Shift + F` (buscar en archivos)
2. Clic en la flecha para desplegar el reemplazo
3. Haz las mismas sustituciones del punto anterior

⚠️ **IMPORTANTE:** Respeta las mayúsculas y minúsculas de cada variable.

### 4️⃣ RENOMBRAR ARCHIVOS

Renombra los archivos según tus valores:

```
Antes                          → Después
────────────────────────────────────────────────────────────
Models/{{ENTIDAD}}.cs          → Models/Producto.cs
Interfaces/{{SERVICIO}}.cs     → Interfaces/IProductosService.cs
Services/{{SERVICIO_IMPL}}.cs  → Services/ProductosService.cs
Controllers/{{CONTROLADOR}}.cs → Controllers/ProductosController.cs
```

### 5️⃣ PERSONALIZAR EL MODELO

Abre el archivo `Models/TuEntidad.cs` y:

1. **Ajusta los campos del registro de ejemplo** (líneas 26-32)
2. **Define todos los campos de tu modelo** (líneas 33-48)
3. Lee los comentarios — te indican qué puedes cambiar y qué no

Ejemplo de tipos de datos comunes:
```csharp
public string nombre { get; set; }           // Texto
public int cantidad { get; set; }            // Número entero
public decimal precio { get; set; }          // Número decimal
public DateTime fechaCreacion { get; set; }  // Fecha con hora
public bool estaDisponible { get; set; }     // Verdadero/Falso
```

### 6️⃣ ACTUALIZAR EL SERVICIO

Abre el archivo `Services/TuServicio.cs` y:

1. **Ajusta el registro de ejemplo** (líneas 26-32)
2. **En el método Update()**, agrega/modifica las líneas de actualización (líneas 71-75)

Ejemplo:
```csharp
existe.nombre = editado.nombre;
existe.precio = editado.precio;
existe.cantidad = editado.cantidad;
```

### 7️⃣ VERIFICAR EL CONTROLADOR

Abre `Controllers/TuControlador.cs` y verifica que la línea del `CreatedAtAction` tenga el nombre correcto del campo ID:

```csharp
new { id = creado.id_producto }  // Reemplaza "producto" por tu entidad
```

### 8️⃣ INSTALAR DEPENDENCIAS

Abre una terminal en la carpeta del proyecto y ejecuta:

```
dotnet restore
```

Esto descarga los paquetes NuGet necesarios (Microsoft.AspNetCore.OpenApi y Scalar.AspNetCore).

### 9️⃣ COMPILAR Y EJECUTAR

```
dotnet build
dotnet run
```

Si todo está bien, verás algo como:
```
Now listening on: https://localhost:7001
Now listening on: http://localhost:5000
```

### 🔟 PROBAR LA API

**Opción 1: Interfaz visual de Scalar**
- Abre en el navegador: `https://localhost:7001/scalar`
- Verás todos los endpoints con botones para probarlos

**Opción 2: Archivo .http**
- Abre el archivo `TuProyecto.http` en Visual Studio
- Haz clic en los botones "Send Request" que aparecen arriba de cada petición

**Opción 3: Postman o cualquier cliente HTTP**
- Importa las peticiones del archivo `.http`

---

## 📚 ENTENDER LOS COMENTARIOS

Cada archivo tiene comentarios con símbolos que indican qué puedes hacer:

| Símbolo | Significado |
|---|---|
| ✏️ MODIFICAR | Puedes y debes cambiar esto según tu proyecto |
| ⚠️ NO TOCAR | No lo cambies a menos que sepas exactamente qué hace |
| 📖 CONCEPTOS | Explicación de cómo funciona algo |
| 💡 NOTA | Información útil o consejo |

---

## 🚨 ERRORES COMUNES Y SOLUCIONES

### Error: "The type or namespace name '...' could not be found"
- **Causa:** No reemplazaste correctamente los `{{VARIABLES}}`
- **Solución:** Revisa que TODAS las ocurrencias estén reemplazadas

### Error: "Failed to bind to address"
- **Causa:** El puerto 7001 o 5000 está ocupado
- **Solución:** Cambia los puertos en `Properties/launchSettings.json`

### Error 404 en todos los endpoints
- **Causa:** Falta `app.MapControllers()` en Program.cs
- **Solución:** Verifica que la línea esté presente y sin comentar

### Error 400 Bad Request al crear
- **Causa:** El JSON del body tiene campos incorrectos o falta un [Required]
- **Solución:** Compara el JSON con las propiedades del modelo

### El servicio no se inyecta
- **Causa:** No está registrado en Program.cs
- **Solución:** Verifica la línea `builder.Services.AddScoped<...>()`

---

## 🎓 CONCEPTOS CLAVE

### Arquitectura en 3 capas
```
Controlador (HTTP) → Servicio (Lógica) → Modelo (Datos)
```

### Inyección de dependencias
El controlador no crea el servicio con `new` — lo pide a través de la interfaz y .NET lo conecta automáticamente.

### Soft Delete
Los registros no se eliminan físicamente de la lista. Solo se marcan como `isActive = 0` y el método `GetAll()` los filtra.

### Lista estática en memoria
Los datos solo existen mientras el servidor está corriendo. Al reiniciar, vuelves al estado inicial con solo el registro de ejemplo.

---

## 🔄 PRÓXIMOS PASOS

Una vez que tengas la plantilla funcionando:

1. **Agregar validaciones personalizadas** en el modelo
2. **Crear métodos adicionales** en la interfaz y el servicio
3. **Agregar más endpoints** en el controlador
4. **Reemplazar la lista en memoria por una base de datos real** (Entity Framework Core)
5. **Agregar autenticación y autorización** con JWT
6. **Implementar paginación** en GetAll()
7. **Agregar logging** para debugging

---

## 📞 AYUDA

Si encuentras problemas:

1. Revisa los comentarios dentro de cada archivo
2. Verifica que todas las variables estén reemplazadas
3. Ejecuta `dotnet build` para ver si hay errores de compilación
4. Revisa la consola mientras el servidor está corriendo para ver logs de error

---

## 📄 LICENCIA

Esta plantilla es de uso libre. Puedes modificarla y usarla en tus proyectos sin restricciones.

---

**¡Listo! Ahora tienes una API REST funcional que puedes personalizar completamente.**
