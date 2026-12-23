# Implementar el recurso

Usa el nombre plural de la funcionalidad para la feature y el singular para la carpeta del recurso. Por ejemplo, para Libro en Libros usa el namespace `MinimalNow.Features.Libros`. Para Seudonimo en Autores usa `MinimalNow.Features.Autores`. Respeta el estilo de los archivos vecinos y documenta las APIs públicas en español.

## 1. Persistencia

- En `features/Libros/Entities/Libro/` crea `LibroEntity.cs` y `LibroConfiguration.cs`. Implementa `IEntityTypeConfiguration<LibroEntity>` y configura tabla, clave, restricciones, precisión y relaciones que correspondan.
- Agrega `public DbSet<LibroEntity> Libros => Set<LibroEntity>();` a `ApplicationDbContext` con el import de la feature. El contexto ya descubre configuraciones mediante `ApplyConfigurationsFromAssembly`.
- Si cambia el esquema, compila y genera la migración con `dotnet ef migrations add CrearLibros --output-dir Database/Migrations`, adaptando el nombre. Revisa que solo incluya cambios previstos. Si hay cambios ajenos, sepáralos antes de continuar. No edites a mano el snapshot. Aplica la migración solo cuando se haya pedido actualizar la base correspondiente.

## 2. Contratos y conversiones

- En `DTOs/Libro/` define `CrearLibroDto.cs` con campos de entrada y `LibroDto.cs` con los datos públicos, identificador y valores derivados. Omite del cuerpo los valores generados y las claves que ya vienen en la ruta.
- En `Mappers/Libro/LibroMapper.cs` implementa extensiones `ToEntity(this CrearLibroDto dto)` y `ToDto(this LibroEntity entidad)`. Evita exponer navegaciones completas o ciclos. Valida las entradas antes de guardar y devuelve errores de cliente comprensibles. El modificador `required` por sí solo admite cadenas vacías.

## 3. Casos de uso

En `UseCases/Libro/` crea una carpeta por operación, con su interfaz y su implementación juntas. Por ejemplo, `CrearLibro/ICrearLibroUseCase.cs` y `CrearLibro/CrearLibroUseCase.cs`, y `ListarLibros/IListarLibrosUseCase.cs` y `ListarLibros/ListarLibrosUseCase.cs`. Aplica la misma organización a otros recursos, como `UseCases/Autor/CrearAutor/`. Inyecta `ApplicationDbContext` directamente. Evita introducir repositorios.

| Contrato | Firma de EjecutarAsync | Implementación |
| --- | --- | --- |
| `ICrearLibroUseCase` | `Task<LibroDto> EjecutarAsync(CrearLibroDto dto, CancellationToken cancellationToken = default)` | En `CrearLibroUseCase` convierte con `ToEntity()`, agrega a `Libros`, espera `SaveChangesAsync(cancellationToken)` y devuelve `ToDto()` con el ID generado. |
| `IListarLibrosUseCase` | `Task<IReadOnlyList<LibroDto>> EjecutarAsync(CancellationToken cancellationToken = default)` | En `ListarLibrosUseCase` usa `AsNoTracking()`, orden estable por ID, `ToListAsync(cancellationToken)` y luego `ToDto()` por elemento. Devuelve lista vacía si no hay filas. |

Para subrecursos incluye el identificador del padre en la firma. En `Program.cs` registra cada par con `AddScoped<Interfaz, Implementacion>()` antes de `Build()`.

## 4. Validaciones

- Para entradas que requieran validación, crea un validador por DTO en `features/Libros/validators/`, siguiendo `CrearLibroValidator.cs`. Usa `AbstractValidator<T>` de FluentValidation y registra `IValidator<T>` con su implementación en `Program.cs`.
- Valida campos obligatorios, longitud, rangos y listas según las reglas del recurso. Mantén los límites coherentes con la configuración de EF Core. La existencia de entidades relacionadas puede comprobarse en el caso de uso.
- En el endpoint inyecta el validador, llama a `ValidateAsync(dto, cancellationToken)` y devuelve `Results.ValidationProblem(validacion.ToDictionary())` si falla. Continúa con el caso de uso solo si la entrada es válida.

## 5. Rutas y ejemplos ejecutables

Sigue la grafía actual de `Enpoints/Autor/AutorEnpoint.cs`. En `Enpoints/Libro/LibroEnpoint.cs` define `MapLibrosEndpoints`, agrupa en `/libros` con etiqueta Libros y llama a `app.MapLibrosEndpoints()` antes de `Run()`. Reutiliza el grupo si existe. Inyecta cada interfaz y pasa el token de la petición a `EjecutarAsync`.

| Método y ruta | Nombre | Respuesta | Archivo desde la raíz |
| --- | --- | --- | --- |
| POST /libros/ | CrearLibro | 201 con LibroDto | `http/Libro/CrearLibro.http` |
| GET /libros/ | ListarLibros | 200 con lista de LibroDto | `http/Libro/ListarLibros.http` |

Cada archivo debe poder ejecutarse por separado. Verifica el puerto en `Properties/launchSettings.json` y adapta los campos al DTO real. Ejemplo para crear:

```http
@host = http://localhost:5072

POST {{host}}/libros/
Content-Type: application/json
Accept: application/json

{
  "titulo": "El jardín de la tarde",
  "anioPublicacion": 2025,
  "autoresIds": []
}
```

Para listar, repite la declaración de host, usa `GET {{host}}/libros/` y `Accept: application/json` sin cuerpo. Agrega un archivo por cada operación adicional.

## 6. Verificación

Ejecuta `dotnet build` con la migración incluida y las pruebas pertinentes si existen. Si hay una base de prueba disponible con el esquema actualizado, comprueba POST y luego GET verificando que el ID devuelto aparezca en la lista. Comprueba los errores de validación relevantes. Distingue compilación de pruebas HTTP efectivamente realizadas.
