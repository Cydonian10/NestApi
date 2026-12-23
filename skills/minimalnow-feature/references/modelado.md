# Elegir la feature y los campos

Identifica la acción del usuario, qué datos modifica juntos y quién decide cuándo se crean o eliminan. Una feature reúne operaciones y reglas de una misma funcionalidad. Puede contener varias entidades y exponer más de un recurso.

| Situación | Decisión en MinimalNow |
| --- | --- |
| Un autor tiene varios seudónimos que solo se administran con él | Ubicar `Seudonimo` en `features/Autores/Entities/Seudonimo/` si requiere identidad propia. Gestionarlo desde el autor si no hay operaciones independientes. |
| Se pide listar y agregar seudónimos de un autor | Mantener la feature Autores y exponer el subrecurso `/autores/{autorId}/seudonimos`. Verificar el autor y filtrar por él. |
| Los libros tienen catálogo, búsquedas y altas independientes | Crear `features/Libros/` aunque se relacionen con autores. Reutilizar la entidad Autor existente. |

Una clave foránea por sí sola no determina la carpeta. Antes de crear una tabla, comprueba si basta una propiedad simple. Para relaciones, determina cardinalidad, clave foránea, obligatoriedad y efecto de borrar el principal. Evita asumir borrado en cascada o unicidad de nombres.

## Elegir tipos

| Dato | Tipo C# | Criterio |
| --- | --- | --- |
| Identificador | `int` | Sigue Autor, generado al insertar. Para claves foráneas usa el tipo de la clave referida. |
| Nombre o título | `required string` | Si es imprescindible, rechaza vacío y espacios. Alinea longitud con la configuración de EF. |
| Texto opcional, teléfono, ISBN | `string?` | Conserva ceros y signos. Quita `?` si el negocio lo exige. |
| Fecha de calendario | `DateOnly?` | Usa `DateOnly` si es obligatoria. Si solo se conoce un año, evita inventar día y mes. |
| Instante | `DateTimeOffset` en UTC | Para eventos que requieren hora. |
| Importe | `decimal` | Define precisión y escala según moneda y rango. |
| Indicador | `bool` | Usa `bool?` solo si desconocido tiene significado propio. |
| Valor derivado | Según el cálculo | Calcula en la salida, como `int? Edad` a partir de la fecha de nacimiento. |

Propón el mínimo que permita completar la operación. Por ejemplo, para un libro que admite títulos sin fecha conocida bastan inicialmente `Id`, `Titulo` y `FechaPublicacion?` de tipo `DateOnly?`. Aclara si admite coautores antes de limitarlo a un único `AutorId`. No agregues auditoría, estados o relaciones sin una necesidad concreta.
