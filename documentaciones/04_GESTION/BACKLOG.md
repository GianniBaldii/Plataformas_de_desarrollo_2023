# Backlog de Anirok

Pendientes y mejoras identificadas durante la evolución del proyecto. Antes de implementar un ítem, verificar su estado actual en Desktop, Web y base de datos para evitar duplicar funcionalidades ya incorporadas.

## Catálogo y categorías

### Gestión por rol

- **Administrador:** debe poder eliminar o desactivar categorías y subcategorías, con una alternativa segura para los productos asociados.
- **Vendedor:** debe poder desactivar categorías según los permisos definidos para su rol.

### Reglas al desactivar

Al desactivar una categoría, evaluar dos alternativas:

1. Reemplazar la categoría de los productos asociados por otra categoría activa.
2. Desactivar también los productos asociados.

Una categoría desactivada no debería aparecer como opción al crear productos o subcategorías.

## Consultas y filtros pendientes de validar

- Mostrar únicamente categorías activas.
- Mostrar únicamente subcategorías activas.
- Excluir productos cuya categoría esté desactivada.
- Excluir productos cuya subcategoría esté desactivada.
- Revisar que los filtros se mantengan al cambiar de página.

## Mejoras futuras

- Completar pruebas automatizadas de los permisos por rol.
- Documentar cada cambio de estado en un historial de auditoría.
- Revisar dependencias entre categorías, subcategorías y productos antes de permitir bajas.
