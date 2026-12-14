# Guía de presentación final — Anirok

## 1. Evaluación ejecutiva

Anirok cumple el núcleo de la consigna: contiene una aplicación Desktop y una aplicación Web desarrolladas sobre .NET Framework 4.7.2, ambas conectadas a la misma base SQL Server.

La presentación debe concentrarse en demostrar funcionamiento, no en explicar todo el código. La prueba más fuerte es realizar una compra desde la Web y mostrar luego, desde Desktop, la venta registrada y la disminución del stock.

Duración recomendada: **8 a 10 minutos**. Tener además capturas de respaldo y los PDF ya generados por si falla la transmisión de pantalla.

## 2. Qué pide la consigna y cómo demostrarlo

| Pedido de la consigna | Evidencia en Anirok | Acción durante la exposición |
|---|---|---|
| Dos aplicaciones .NET con la misma base SQL | Anirok Desktop + Anirok Web + SQL Server en Docker | Mostrar brevemente ambas aplicaciones y explicar que comparten `anirok2` |
| Login | Login Desktop y login/registro Web | Ingresar como administrador en Desktop y como cliente en Web |
| Roles y permisos | Administrador, vendedor y cliente Web | Mostrar el menú de administrador y explicar qué opciones no posee el vendedor |
| Menú principal | Navegación por módulos en Desktop y barra Web | Recorrer sólo las opciones principales |
| Tabla SQL, búsqueda, filtro y paginación | Módulo de productos Desktop | Buscar un producto y cambiar de página |
| Categorías de dos niveles | Categorías y subcategorías | Abrir ambos ABM y mostrar la relación jerárquica |
| CRUD y validaciones | Productos, usuarios, proveedores y catálogo | Editar un dato inocuo o mostrar formularios sin guardar cambios innecesarios |
| Imágenes de productos | Catálogo con almacenamiento centralizado | Mostrar la imagen de un producto en Desktop y el mismo producto en Web |
| Venta, stock y comprobante PDF | Venta Desktop y compra Web transaccional | Comprar una unidad, descargar el PDF y verificar el nuevo stock |
| Registro con usuario/email únicos | Registro Web con validación | Mostrar el formulario; usar una cuenta preparada o un email único si se registra en vivo |
| Contacto sin servidor de email obligatorio | Formulario guarda la consulta y la muestra en la misma página | Enviar un mensaje corto y señalar la confirmación con los datos enviados |
| Carrito | Carrito almacenado en sesión | Agregar un producto, cambiar cantidad y mostrar el total |
| Compra Web | Registra venta y detalle, descuenta stock y genera PDF | Completar una compra y mostrar la pantalla de éxito |

## 3. Guion hablado y recorrido recomendado

### Apertura — 30 segundos

> “Anirok es un sistema integral de ventas compuesto por una aplicación Desktop para la administración y la venta presencial, y una aplicación Web para los clientes. Las dos trabajan sobre la misma base SQL Server, por lo que productos, stock, usuarios y ventas permanecen sincronizados.”

### Desktop — 3 minutos

1. Iniciar sesión como administrador.
2. Mostrar el menú principal y los módulos habilitados por rol.
3. Entrar a **Productos**:
   - señalar la tabla cargada desde SQL;
   - usar la búsqueda;
   - cambiar de página;
   - abrir un producto para mostrar datos, imagen, categoría, subcategoría, precio y stock.
4. Mostrar brevemente **Categorías** y **Subcategorías**.
5. Mostrar **Ventas** y un comprobante PDF existente.

Frase clave:

> “Las validaciones se realizan antes de guardar y las ventas se ejecutan dentro de una transacción: si falta stock o falla una operación, no se confirma una venta incompleta.”

### Web — 3 minutos

1. Abrir Inicio y mostrar el catálogo, imágenes, búsqueda y categorías.
2. Abrir **Registro** y explicar la validación de usuario y email únicos. Para ahorrar tiempo, iniciar sesión con un cliente preparado.
3. Abrir **Contacto**, enviar un mensaje corto y mostrar que los datos enviados aparecen en la misma página, tal como solicita la consigna.
4. Elegir un producto con varias unidades disponibles y anotar verbalmente su stock.
5. Agregar una unidad al carrito, mostrar cantidad y total.
6. Confirmar la compra, mostrar la pantalla de éxito y descargar el comprobante PDF.

Frase clave:

> “El carrito vive en la sesión, pero al confirmar se registran la cabecera y los detalles de la venta, se valida nuevamente el stock y recién entonces se descuenta.”

### Prueba de integración — 1 minuto

1. Volver a Desktop.
2. Actualizar Productos y mostrar que el stock disminuyó.
3. Abrir Ventas y mostrar la operación recién creada.

Frase clave:

> “Esto demuestra que no son dos sistemas aislados: Desktop y Web están operando sobre la misma información.”

### Cierre — 30 segundos

> “Con este recorrido demostramos autenticación, roles, ABM, búsqueda y paginación, categorías jerárquicas, imágenes, contacto, carrito, compra, actualización de stock y comprobante PDF. Los módulos opcionales, como historial de precios y bandeja de envíos, amplían la trazabilidad sin reemplazar el alcance obligatorio.”

## 4. Preparación antes de compartir pantalla

### El día anterior

- Reiniciar la computadora y hacer el recorrido completo una vez.
- Verificar que Docker Desktop inicia correctamente.
- Preparar una cuenta administrador, una cuenta vendedor y una cuenta cliente Web.
- Elegir un producto con imagen y stock suficiente; no usar la última unidad.
- Generar un comprobante PDF de respaldo.
- Guardar capturas de las pantallas principales en una carpeta fácil de abrir.
- Cerrar notificaciones, correo, chats y ventanas con información personal.

### Cinco minutos antes

1. Iniciar Docker Desktop.
2. Ejecutar `scripts/iniciar-proyecto.ps1` o `docker compose up -d`.
3. Esperar a que `anirok-sqlserver` figure como **healthy** y finalice `db-init`.
4. Abrir la solución `Anirok/EjemploABM.sln`.
5. Iniciar Desktop y verificar el login.
6. Iniciar AnirokWeb con IIS Express y abrir Inicio, Login, Contacto y Carrito.
7. Verificar que el producto elegido todavía tenga stock.
8. Dejar abiertas, en orden, las ventanas que se van a usar.

## 5. Evidencias de respaldo que conviene capturar

1. Desktop: login.
2. Desktop: menú del administrador.
3. Desktop: productos con búsqueda y paginación.
4. Desktop: producto con imagen, categoría, subcategoría y stock.
5. Desktop: categorías/subcategorías.
6. Desktop: ventas y comprobante PDF.
7. Web: inicio y catálogo.
8. Web: registro y validaciones.
9. Web: contacto con la confirmación y los datos enviados.
10. Web: carrito.
11. Web: compra confirmada y comprobante PDF.
12. Stock antes y después de la compra.

## 6. Riesgos detectados y cómo evitarlos

- **Orden de inicio:** si SQL Server todavía no está listo, el login o las consultas pueden fallar. Esperar siempre el estado `healthy` antes de abrir las aplicaciones.
- **Prueba automática:** `tests/smoke-consigna.ps1` actualmente interpreta el texto `(1 rows affected)` como parte del resultado y falla aunque las consultas sean correctas. Conviene agregar `SET NOCOUNT ON` antes de usar ese script como evidencia.
- **Correo SMTP:** el envío real depende de credenciales y conexión externa. No hacerlo parte del recorrido obligatorio. La consigna de Contacto no exige enviar emails, y una compra permanece confirmada aunque el aviso de correo falle.
- **Cotización del dólar:** depende de un servicio externo. Mostrarla sólo si está funcionando; no es requisito central.
- **Compra en vivo:** usar un producto con stock holgado y no refrescar/confirmar dos veces.
- **Registro en vivo:** preparar un email realmente único y conservar una cuenta cliente de respaldo.
- **PDF:** verificar previamente que existe una aplicación predeterminada para abrirlo; si no, mostrar el archivo desde la carpeta de comprobantes.

## 7. Preguntas probables del docente

**¿Cómo saben que Desktop y Web comparten datos?**  
Porque usan la misma base SQL Server. La demostración del stock y de la venta antes/después lo evidencia funcionalmente.

**¿Qué ocurre si dos personas compran el mismo producto?**  
La compra vuelve a validar el stock dentro de una transacción y bloquea los productos involucrados antes de descontarlos.

**¿Cómo se diferencian los permisos?**  
Administrador y vendedor acceden a Desktop con menús diferentes; el cliente Web no puede ingresar al sistema administrativo.

**¿Dónde se guardan las imágenes y los comprobantes?**  
En almacenamiento centralizado dentro de `storage/productos` y `storage/comprobantes`, evitando rutas dependientes de una computadora particular.

**¿Qué mejorarían después?**  
Migrar los identificadores históricos que usan `MAX(id) + 1` a columnas `IDENTITY`, normalizar completamente la relación proveedor-producto y ampliar las pruebas de concurrencia.

## 8. Resultado de la revisión previa

Revisión realizada el 14 de diciembre de 2026:

- Desktop compila correctamente.
- Web compila correctamente.
- SQL Server se encuentra saludable y las migraciones se aplican sin errores.
- Inicio, Login, Registro, Contacto, Carrito y catálogo Web responden correctamente.
- Una ruta inexistente devuelve la página 404 personalizada.
- Agregar un producto al carrito funciona y el checkout sin sesión redirige al login.
- La base contiene ventas, detalles y productos con stock; los campos monetarios principales son `DECIMAL`.
- El documento final PDF tiene seis páginas legibles y sin cortes visibles.

La única falla reproducida en esta revisión pertenece al formato de salida del script de smoke test, no a las consultas ni a la base de datos.
