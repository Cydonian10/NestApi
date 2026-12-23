---
name: minimalnow-feature
description: Diseñar entidades y agruparlas por funcionalidad en MinimalNow. Usar al crear o ampliar features, recursos HTTP y casos de uso de la Minimal API con EF Core siguiendo el ejemplo de Autores.
---

# Crear o ampliar una funcionalidad en MinimalNow

1. Inspecciona `features/`, `Database/ApplicationDbContext.cs`, `Program.cs` y `http/` desde la raíz. Usa `features/Autores` como ejemplo y comprueba antes si el recurso ya existe.
2. Lee [Modelado](references/modelado.md) para elegir la feature y proponer campos. Explica la agrupación en una frase y muestra una tabla breve con campo, tipo C#, obligatoriedad y motivo. Distingue requisitos de sugerencias. Pregunta solo si una decisión pendiente cambia el contrato o los datos y no se puede inferir.
3. Ajusta el alcance al pedido. Si pide recomendaciones, entrega el diseño. Si pide solo una entidad, implementa el modelo y su persistencia. Para un recurso nuevo, completa por defecto creación y listado. Si pide una operación concreta, agrega solo esa operación y sus dependencias.
4. Sigue [Implementación](references/implementacion.md) en este orden: entidades y EF Core, DTOs y mappers, casos de uso, validadores FluentValidation, endpoints y solicitudes HTTP. Agrupa cada caso de uso con su interfaz en su propia carpeta. Crea carpetas únicamente al escribir archivos reales. Nunca agregues `.gitkeep`.
5. Verifica lo implementado. Resume ubicación, campos propuestos, rutas disponibles, pruebas realizadas y estado de la migración. Si pide ir paso a paso, explica cada decisión al avanzar y respeta las pausas que solicite.
