# Documento de Requisitos

## Introducción

Sistema web multi-tenant para la gestión de menús semanales en hogares. Permite a los usuarios crear y gestionar recetas, planificar menús semanales, crear menús desde plantillas existentes, programar la creación automática de menús, obtener sugerencias basadas en ingredientes disponibles, buscar nuevas recetas usando IA con criterios específicos, calcular automáticamente listas de compras, y recibir notificaciones sobre menús y compras. Cada hogar opera como un tenant independiente con aislamiento estricto de datos, y los usuarios pueden pertenecer a múltiples hogares con diferentes roles.

## Glosario

- **Sistema**: La aplicación web completa de gestión de menús semanales
- **Tenant**: Un hogar individual con datos aislados
- **Usuario**: Persona autenticada que puede acceder al sistema
- **Hogar**: Sinónimo de Tenant, representa una unidad familiar o grupo
- **Propietario**: Usuario con rol de owner en un tenant
- **Miembro**: Usuario con rol de member en un tenant con permisos de lectura/escritura
- **Visualizador**: Usuario con rol de viewer en un tenant con permisos de solo lectura
- **Receta**: Conjunto de ingredientes e instrucciones para preparar un plato
- **Menú**: Planificación semanal de recetas asignadas a días específicos
- **Lista_de_Compras**: Agregación de ingredientes necesarios para un menú semanal
- **Invitación**: Token temporal para que un usuario se una a un tenant
- **RLS**: Row Level Security, mecanismo de seguridad a nivel de fila en PostgreSQL
- **Supabase_Auth**: Sistema de autenticación proporcionado por Supabase
- **Backend_API**: Servicio .NET que expone endpoints REST
- **Frontend**: Aplicación Next.js que consume el Backend_API
- **Slug**: Identificador único legible en URL para un tenant
- **Programación**: Configuración para ejecutar acciones automáticamente en días y horas específicos
- **Plantilla_de_Menú**: Menú existente usado como base para crear nuevos menús
- **Notificación**: Mensaje enviado al usuario por email o push notification
- **Scheduler**: Componente del sistema que ejecuta tareas programadas
- **Groq_API**: Servicio de inteligencia artificial para generación de recetas basado en criterios específicos

## Requisitos

### Requisito 1: Autenticación de Usuarios

**User Story:** Como usuario, quiero registrarme y autenticarme en el sistema, para poder acceder a las funcionalidades de gestión de menús.

#### Acceptance Criteria

1. THE Sistema SHALL permitir registro de usuarios mediante email y contraseña usando Supabase_Auth
2. THE Sistema SHALL permitir autenticación de usuarios mediante email y contraseña usando Supabase_Auth
3. WHEN un usuario se registra exitosamente, THE Sistema SHALL crear un perfil de usuario en la base de datos
4. WHEN un usuario se autentica exitosamente, THE Sistema SHALL generar un token JWT válido
5. THE Sistema SHALL validar tokens JWT en cada solicitud al Backend_API
6. WHEN un token JWT es inválido o ha expirado, THE Sistema SHALL retornar un error 401 Unauthorized

### Requisito 2: Gestión de Perfil de Usuario

**User Story:** Como usuario autenticado, quiero gestionar mi perfil personal, para mantener mi información actualizada.

#### Acceptance Criteria

1. THE Sistema SHALL permitir a un usuario visualizar su perfil con nombre, email y foto
2. THE Sistema SHALL permitir a un usuario actualizar su nombre y foto de perfil
3. WHEN un usuario actualiza su perfil, THE Sistema SHALL validar que los datos cumplan con el formato requerido
4. WHEN un usuario actualiza su foto de perfil, THE Sistema SHALL almacenar la imagen en Supabase_Storage

### Requisito 3: Creación de Hogares

**User Story:** Como usuario autenticado, quiero crear un nuevo hogar, para comenzar a gestionar menús para mi familia.

#### Acceptance Criteria

1. THE Sistema SHALL permitir a un usuario crear un nuevo tenant con nombre y slug único
2. WHEN un usuario crea un tenant, THE Sistema SHALL asignar automáticamente al usuario como Propietario
3. THE Sistema SHALL validar que el slug del tenant sea único en el sistema
4. THE Sistema SHALL validar que el slug contenga solo caracteres alfanuméricos y guiones
5. WHERE el usuario tiene plan gratuito, THE Sistema SHALL limitar la creación a 1 tenant como Propietario
6. WHEN un usuario intenta crear más tenants que su plan permite, THE Sistema SHALL retornar un error descriptivo

### Requisito 4: Invitación de Usuarios a Hogares

**User Story:** Como Propietario de un hogar, quiero invitar a otros usuarios por email, para que puedan colaborar en la gestión de menús.

#### Acceptance Criteria

1. THE Sistema SHALL permitir a un Propietario enviar invitaciones por email especificando el rol (member o viewer)
2. WHEN se crea una invitación, THE Sistema SHALL generar un token único con fecha de expiración de 7 días
3. WHEN se crea una invitación, THE Sistema SHALL enviar un email al destinatario con un enlace de aceptación
4. THE Sistema SHALL validar que el email de invitación no pertenezca a un usuario ya miembro del tenant
5. WHEN un usuario accede al enlace de invitación válido, THE Sistema SHALL mostrar una página de aceptación
6. WHEN un usuario acepta una invitación válida, THE Sistema SHALL agregar al usuario al tenant con el rol especificado
7. WHEN un usuario acepta una invitación, THE Sistema SHALL marcar la invitación como aceptada
8. WHEN un usuario intenta usar un token de invitación expirado, THE Sistema SHALL retornar un error descriptivo
9. WHEN un usuario intenta usar un token de invitación ya utilizado, THE Sistema SHALL retornar un error descriptivo

### Requisito 5: Gestión de Acceso Multi-Tenant

**User Story:** Como usuario, quiero seleccionar entre mis hogares disponibles, para trabajar en el contexto del hogar correcto.

#### Acceptance Criteria

1. THE Sistema SHALL mostrar una lista de todos los tenants a los que el usuario tiene acceso
2. THE Sistema SHALL permitir al usuario seleccionar un tenant activo
3. WHEN un usuario selecciona un tenant, THE Sistema SHALL redirigir a la URL con el slug del tenant
4. THE Sistema SHALL mostrar el nombre del tenant activo en el header del Frontend
5. THE Sistema SHALL permitir al usuario cambiar de tenant desde el selector en el header
6. WHEN un usuario accede a una URL con slug de tenant, THE Sistema SHALL validar que el usuario tiene acceso a ese tenant
7. WHEN un usuario intenta acceder a un tenant sin permisos, THE Sistema SHALL retornar un error 403 Forbidden

### Requisito 6: Aislamiento de Datos Multi-Tenant

**User Story:** Como Propietario de un hogar, quiero que mis datos estén completamente aislados de otros hogares, para garantizar privacidad y seguridad.

#### Acceptance Criteria

1. THE Sistema SHALL almacenar un tenant_id en todas las tablas que contienen datos de tenant
2. THE Sistema SHALL aplicar políticas RLS en todas las tablas con tenant_id
3. THE Sistema SHALL validar el tenant_id en cada operación del Backend_API
4. THE Sistema SHALL extraer el tenant_id desde el slug en la URL de cada solicitud
5. THE Sistema SHALL verificar que el usuario autenticado tiene acceso al tenant_id extraído
6. WHEN un usuario intenta acceder a datos de otro tenant, THE Sistema SHALL retornar un error 403 Forbidden
7. THE Sistema SHALL aplicar políticas RLS en Supabase_Storage con estructura tenants/{tenant_id}/

### Requisito 7: Gestión de Roles y Permisos

**User Story:** Como Propietario de un hogar, quiero asignar diferentes roles a los miembros, para controlar qué acciones pueden realizar.

#### Acceptance Criteria

1. THE Sistema SHALL soportar tres roles: owner, member y viewer
2. THE Sistema SHALL permitir a usuarios con rol owner realizar todas las operaciones en el tenant
3. THE Sistema SHALL permitir a usuarios con rol member crear, leer, actualizar y eliminar recetas y menús
4. THE Sistema SHALL permitir a usuarios con rol viewer solo leer recetas y menús
5. WHEN un usuario con rol viewer intenta modificar datos, THE Sistema SHALL retornar un error 403 Forbidden
6. THE Sistema SHALL permitir solo a usuarios con rol owner enviar invitaciones
7. THE Sistema SHALL permitir solo a usuarios con rol owner modificar roles de otros usuarios
8. THE Sistema SHALL permitir solo a usuarios con rol owner eliminar usuarios del tenant

### Requisito 8: Creación de Recetas

**User Story:** Como Miembro de un hogar, quiero crear recetas con ingredientes e instrucciones, para poder usarlas en mis menús semanales.

#### Acceptance Criteria

1. THE Sistema SHALL permitir crear una receta con nombre, descripción, instrucciones y número de porciones
2. THE Sistema SHALL permitir agregar una lista de ingredientes a la receta con nombre, cantidad y unidad
3. THE Sistema SHALL validar que el nombre de la receta no esté vacío
4. THE Sistema SHALL validar que cada ingrediente tenga nombre, cantidad mayor a 0 y unidad válida
5. THE Sistema SHALL asociar automáticamente la receta al tenant_id del contexto actual
6. WHEN se crea una receta, THE Sistema SHALL almacenar la fecha de creación
7. WHERE el usuario proporciona una foto, THE Sistema SHALL almacenar la imagen en Supabase_Storage con ruta tenants/{tenant_id}/recipes/{recipe_id}.jpg

### Requisito 9: Lectura y Búsqueda de Recetas

**User Story:** Como usuario de un hogar, quiero ver y buscar recetas, para encontrar la que necesito para mi menú.

#### Acceptance Criteria

1. THE Sistema SHALL mostrar una lista paginada de todas las recetas del tenant actual
2. THE Sistema SHALL permitir buscar recetas por nombre con búsqueda parcial case-insensitive
3. THE Sistema SHALL mostrar los detalles completos de una receta incluyendo ingredientes e instrucciones
4. THE Sistema SHALL ordenar las recetas por fecha de creación descendente por defecto
5. THE Sistema SHALL mostrar la foto de la receta si está disponible

### Requisito 10: Actualización de Recetas

**User Story:** Como Miembro de un hogar, quiero editar recetas existentes, para corregir o mejorar la información.

#### Acceptance Criteria

1. THE Sistema SHALL permitir actualizar nombre, descripción, instrucciones y porciones de una receta
2. THE Sistema SHALL permitir agregar, modificar y eliminar ingredientes de una receta
3. THE Sistema SHALL permitir actualizar la foto de una receta
4. THE Sistema SHALL validar que la receta pertenece al tenant_id del contexto actual
5. WHEN se actualiza una receta, THE Sistema SHALL almacenar la fecha de última modificación
6. WHERE se actualiza la foto, THE Sistema SHALL eliminar la foto anterior de Supabase_Storage

### Requisito 11: Eliminación de Recetas

**User Story:** Como Miembro de un hogar, quiero eliminar recetas que ya no uso, para mantener mi lista organizada.

#### Acceptance Criteria

1. THE Sistema SHALL permitir eliminar una receta del tenant actual
2. THE Sistema SHALL validar que la receta pertenece al tenant_id del contexto actual
3. WHEN se elimina una receta, THE Sistema SHALL eliminar todos sus ingredientes asociados
4. WHEN se elimina una receta, THE Sistema SHALL eliminar su foto de Supabase_Storage si existe
5. WHEN se elimina una receta que está asignada a un menú, THE Sistema SHALL eliminar la asignación del menú
6. THE Sistema SHALL confirmar la eliminación antes de ejecutarla en el Frontend

### Requisito 12: Creación de Menús Semanales

**User Story:** Como Miembro de un hogar, quiero crear menús semanales asignando recetas a días específicos, para planificar mis comidas.

#### Acceptance Criteria

1. THE Sistema SHALL permitir crear un menú con nombre y fecha de inicio de semana
2. THE Sistema SHALL permitir asignar una o más recetas a cada día de la semana (lunes a domingo)
3. THE Sistema SHALL validar que la fecha de inicio sea un lunes
4. THE Sistema SHALL asociar automáticamente el menú al tenant_id del contexto actual
5. THE Sistema SHALL validar que las recetas asignadas pertenecen al tenant actual
6. WHEN se crea un menú, THE Sistema SHALL almacenar la fecha de creación
7. THE Sistema SHALL permitir crear un menú sin recetas asignadas inicialmente

### Requisito 13: Lectura de Menús

**User Story:** Como usuario de un hogar, quiero ver mis menús semanales, para saber qué voy a cocinar cada día.

#### Acceptance Criteria

1. THE Sistema SHALL mostrar una lista de todos los menús del tenant actual ordenados por fecha de inicio descendente
2. THE Sistema SHALL mostrar los detalles de un menú incluyendo todas las recetas asignadas por día
3. THE Sistema SHALL mostrar el nombre, descripción y foto de cada receta asignada en el menú
4. THE Sistema SHALL indicar visualmente qué menús están marcados como favoritos
5. THE Sistema SHALL permitir filtrar menús por favoritos

### Requisito 14: Actualización de Menús

**User Story:** Como Miembro de un hogar, quiero modificar menús existentes, para ajustar mi planificación semanal.

#### Acceptance Criteria

1. THE Sistema SHALL permitir actualizar el nombre y fecha de inicio de un menú
2. THE Sistema SHALL permitir agregar, modificar y eliminar asignaciones de recetas a días
3. THE Sistema SHALL permitir marcar o desmarcar un menú como favorito
4. THE Sistema SHALL validar que el menú pertenece al tenant_id del contexto actual
5. THE Sistema SHALL validar que las recetas asignadas pertenecen al tenant actual
6. WHEN se actualiza un menú, THE Sistema SHALL almacenar la fecha de última modificación

### Requisito 15: Eliminación de Menús

**User Story:** Como Miembro de un hogar, quiero eliminar menús antiguos, para mantener mi historial limpio.

#### Acceptance Criteria

1. THE Sistema SHALL permitir eliminar un menú del tenant actual
2. THE Sistema SHALL validar que el menú pertenece al tenant_id del contexto actual
3. WHEN se elimina un menú, THE Sistema SHALL eliminar todas las asignaciones de recetas asociadas
4. WHEN se elimina un menú, THE Sistema SHALL eliminar la lista de compras asociada si existe
5. THE Sistema SHALL confirmar la eliminación antes de ejecutarla en el Frontend

### Requisito 16: Creación de Menús desde Plantillas

**User Story:** Como Miembro de un hogar, quiero crear un nuevo menú semanal basándome en menús favoritos, menús previamente utilizados, o cualquier menú existente del tenant, para reutilizar planificaciones que funcionaron bien.

#### Acceptance Criteria

1. THE Sistema SHALL permitir al usuario seleccionar un menú existente del tenant como plantilla
2. THE Sistema SHALL mostrar una lista de menús favoritos del tenant para selección rápida
3. THE Sistema SHALL mostrar el historial de menús previamente utilizados ordenados por fecha descendente
4. WHEN el usuario selecciona un menú como plantilla, THE Sistema SHALL crear una copia del menú con todas sus asignaciones de recetas
5. THE Sistema SHALL permitir al usuario modificar el nombre del nuevo menú
6. THE Sistema SHALL permitir al usuario modificar la fecha de inicio del nuevo menú
7. THE Sistema SHALL permitir al usuario editar las asignaciones de recetas antes de guardar el nuevo menú
8. THE Sistema SHALL asociar el nuevo menú al tenant_id del contexto actual
9. THE Sistema SHALL validar que el menú plantilla pertenece al tenant actual

### Requisito 17: Programación de Creación Automática de Menús Semanales

**User Story:** Como Miembro de un hogar, quiero programar la creación automática de menús semanales en días específicos, para no tener que crear manualmente mis menús cada semana.

#### Acceptance Criteria

1. THE Sistema SHALL permitir configurar una programación para crear menús automáticamente
2. THE Sistema SHALL permitir seleccionar el día de la semana en que se creará el menú automáticamente
3. THE Sistema SHALL permitir configurar si la programación crea menús para 1 o 2 semanas siguientes
4. THE Sistema SHALL permitir seleccionar una Plantilla_de_Menú (menú favorito o previamente usado) como base
5. WHEN se configura una programación, THE Sistema SHALL validar que la Plantilla_de_Menú pertenece al tenant actual
6. WHEN llega el día programado, THE Scheduler SHALL crear automáticamente el menú basado en la plantilla
7. WHEN se crea un menú automáticamente, THE Sistema SHALL ajustar la fecha de inicio al lunes de la semana correspondiente
8. WHERE la programación es para 2 semanas, THE Scheduler SHALL crear dos menús consecutivos
9. THE Sistema SHALL asociar los menús creados automáticamente al tenant_id correspondiente
10. THE Sistema SHALL permitir activar o desactivar una programación sin eliminarla
11. THE Sistema SHALL permitir editar la configuración de una programación existente
12. THE Sistema SHALL permitir eliminar una programación
13. THE Sistema SHALL validar que la programación pertenece al tenant_id del contexto actual

### Requisito 18: Notificaciones de Menú Semanal

**User Story:** Como Miembro de un hogar, quiero recibir notificaciones sobre el menú de la semana, para estar informado de qué voy a cocinar.

#### Acceptance Criteria

1. THE Sistema SHALL permitir configurar notificaciones de menú semanal
2. THE Sistema SHALL permitir seleccionar el día de la semana para enviar la notificación
3. THE Sistema SHALL permitir seleccionar la hora del día para enviar la notificación
4. THE Sistema SHALL permitir elegir el canal de notificación: email, push notification, o ambos
5. WHEN llega el día y hora programados, THE Sistema SHALL enviar la notificación al usuario
6. THE Sistema SHALL incluir en la notificación el nombre del menú y las recetas de la semana
7. THE Sistema SHALL incluir en la notificación un enlace directo al menú en el Frontend
8. THE Sistema SHALL validar que el usuario tiene acceso al tenant antes de enviar la notificación
9. THE Sistema SHALL permitir activar o desactivar las notificaciones de menú
10. THE Sistema SHALL permitir editar la configuración de notificaciones de menú
11. WHERE el usuario selecciona email, THE Sistema SHALL enviar la notificación por correo electrónico
12. WHERE el usuario selecciona push notification, THE Sistema SHALL enviar la notificación mediante push notification al navegador o app móvil
13. THE Sistema SHALL registrar en logs el envío de notificaciones para auditoría

### Requisito 19: Notificaciones de Lista de Compras

**User Story:** Como Miembro de un hogar, quiero recibir notificaciones cuando se genera una lista de compras y recordatorios para completarlas, para no olvidar hacer las compras.

#### Acceptance Criteria

1. THE Sistema SHALL permitir configurar notificaciones de lista de compras
2. THE Sistema SHALL permitir seleccionar el día de la semana para enviar la notificación
3. THE Sistema SHALL permitir seleccionar la hora del día para enviar la notificación
4. THE Sistema SHALL permitir elegir el canal de notificación: email, push notification, o ambos
5. WHEN se genera una lista de compras, THE Sistema SHALL enviar una notificación inmediata al usuario
6. WHEN llega el día y hora programados para recordatorio, THE Sistema SHALL enviar una notificación de recordatorio
7. THE Sistema SHALL incluir en la notificación el número total de items en la lista de compras
8. THE Sistema SHALL incluir en la notificación el número de items pendientes por comprar
9. THE Sistema SHALL incluir en la notificación un enlace directo a la lista de compras en el Frontend
10. THE Sistema SHALL validar que el usuario tiene acceso al tenant antes de enviar la notificación
11. THE Sistema SHALL permitir activar o desactivar las notificaciones de lista de compras
12. THE Sistema SHALL permitir editar la configuración de notificaciones de lista de compras
13. WHERE el usuario selecciona email, THE Sistema SHALL enviar la notificación por correo electrónico
14. WHERE el usuario selecciona push notification, THE Sistema SHALL enviar la notificación mediante push notification al navegador o app móvil
15. WHEN todos los items de la lista están marcados como comprados, THE Sistema SHALL omitir el envío de recordatorios
16. THE Sistema SHALL registrar en logs el envío de notificaciones para auditoría

### Requisito 20: Sugerencias de Recetas por Ingredientes

**User Story:** Como Miembro de un hogar, quiero obtener sugerencias de recetas basadas en ingredientes disponibles usando IA o mis recetas existentes, para aprovechar lo que tengo en casa y descubrir nuevas opciones.

#### Acceptance Criteria

1. THE Sistema SHALL proporcionar un formulario para seleccionar ingredientes disponibles
2. THE Sistema SHALL proporcionar una opción para elegir entre usar IA (Groq_API) o buscar en recetas existentes del tenant
3. THE Sistema SHALL usar IA (Groq_API) como opción por defecto
4. WHERE el usuario selecciona buscar en recetas existentes, THE Sistema SHALL buscar recetas del tenant que contengan al menos uno de los ingredientes seleccionados
5. WHERE el usuario selecciona usar IA, THE Sistema SHALL llamar a Groq_API con los ingredientes seleccionados para generar sugerencias de recetas
6. WHEN Groq_API responde, THE Sistema SHALL parsear la respuesta en formato JSON con estructura de recetas
7. THE Sistema SHALL ordenar las recetas sugeridas por número de ingredientes coincidentes descendente
8. THE Sistema SHALL mostrar para cada receta sugerida qué ingredientes coinciden
9. THE Sistema SHALL permitir al usuario seleccionar recetas sugeridas para crear un nuevo menú
10. THE Sistema SHALL permitir asignar las recetas seleccionadas a días específicos de la semana
11. THE Sistema SHALL permitir guardar el menú creado desde sugerencias
12. WHERE las recetas son generadas por IA, THE Sistema SHALL permitir guardar las recetas seleccionadas en la lista de recetas del tenant
13. WHERE las recetas son generadas por IA, THE Sistema SHALL permitir marcar las recetas guardadas como favoritas
14. WHERE las recetas son generadas por IA, THE Sistema SHALL permitir agregar las recetas directamente a un menú existente de la lista
15. IF Groq_API retorna un error, THEN THE Sistema SHALL mostrar un mensaje de error descriptivo y ofrecer la opción de buscar en recetas existentes

### Requisito 21: Búsqueda de Nuevas Recetas con IA

**User Story:** Como Miembro de un hogar, quiero buscar nuevas recetas usando IA basándome en criterios específicos, para ampliar mi repertorio de recetas y agregarlas a mis menús semanales.

#### Acceptance Criteria

1. THE Sistema SHALL proporcionar un formulario para buscar recetas con IA
2. THE Sistema SHALL permitir especificar tipo de comida (desayuno, almuerzo, cena, postre, snack)
3. THE Sistema SHALL permitir especificar restricciones dietéticas (vegetariano, vegano, sin gluten, sin lactosa, sin frutos secos)
4. THE Sistema SHALL permitir especificar ingredientes principales deseados
5. THE Sistema SHALL permitir especificar ingredientes a excluir
6. THE Sistema SHALL permitir especificar nivel de dificultad (fácil, medio, difícil)
7. THE Sistema SHALL permitir especificar tiempo de preparación máximo en minutos
8. WHEN el usuario envía el formulario, THE Sistema SHALL llamar a Groq_API con los criterios especificados
9. THE Sistema SHALL generar un prompt estructurado para Groq_API que incluya todos los criterios especificados
10. WHEN Groq_API responde, THE Sistema SHALL parsear la respuesta en formato JSON con estructura de recetas
11. THE Sistema SHALL mostrar las recetas generadas con nombre, ingredientes, instrucciones y número de porciones
12. THE Sistema SHALL permitir al usuario seleccionar una o más recetas generadas
13. WHEN el usuario selecciona recetas, THE Sistema SHALL guardar las recetas seleccionadas en la lista de recetas del tenant
14. THE Sistema SHALL asociar las recetas guardadas al tenant_id del contexto actual
15. THE Sistema SHALL permitir al usuario marcar las recetas guardadas como favoritas
16. THE Sistema SHALL permitir al usuario agregar las recetas guardadas directamente a un menú existente
17. IF Groq_API retorna un error, THEN THE Sistema SHALL mostrar un mensaje de error descriptivo al usuario
18. THE Sistema SHALL validar que la respuesta de Groq_API contenga datos válidos antes de mostrarla

### Requisito 22: Cálculo Automático de Lista de Compras

**User Story:** Como Miembro de un hogar, quiero generar automáticamente una lista de compras desde un menú, para saber qué necesito comprar.

#### Acceptance Criteria

1. WHEN un usuario solicita la lista de compras de un menú, THE Sistema SHALL agregar todos los ingredientes de todas las recetas del menú
2. THE Sistema SHALL sumar las cantidades de ingredientes con el mismo nombre y unidad
3. THE Sistema SHALL crear items separados para ingredientes con el mismo nombre pero diferentes unidades
4. THE Sistema SHALL asociar la lista de compras al menú y al tenant_id
5. THE Sistema SHALL persistir la lista de compras en la base de datos
6. THE Sistema SHALL mostrar la lista agrupada por ingrediente con cantidad total y unidad

### Requisito 23: Gestión de Lista de Compras

**User Story:** Como Miembro de un hogar, quiero gestionar mi lista de compras, para marcar items comprados y ajustar cantidades.

#### Acceptance Criteria

1. THE Sistema SHALL permitir visualizar la lista de compras asociada a un menú
2. THE Sistema SHALL permitir marcar items individuales como comprados
3. THE Sistema SHALL permitir desmarcar items previamente marcados como comprados
4. THE Sistema SHALL permitir editar la cantidad de un item en la lista
5. THE Sistema SHALL validar que la cantidad editada sea mayor a 0
6. THE Sistema SHALL permitir agregar items manualmente a la lista
7. THE Sistema SHALL permitir eliminar items de la lista
8. THE Sistema SHALL validar que la lista de compras pertenece al tenant_id del contexto actual
9. THE Sistema SHALL persistir todos los cambios en la lista de compras

### Requisito 24: Soporte para Dominios Personalizados

**User Story:** Como Propietario de un hogar con plan premium, quiero usar un dominio personalizado, para acceder al sistema con mi propia URL.

#### Acceptance Criteria

1. WHERE el tenant tiene plan premium, THE Sistema SHALL permitir configurar un dominio personalizado
2. THE Sistema SHALL validar que el dominio personalizado sea único en el sistema
3. THE Sistema SHALL validar el formato del dominio personalizado
4. WHEN un usuario accede mediante dominio personalizado, THE Sistema SHALL identificar el tenant correspondiente
5. WHEN un usuario accede mediante dominio personalizado, THE Sistema SHALL aplicar el mismo aislamiento de datos que con slug

### Requisito 25: Validación de Seguridad en Backend

**User Story:** Como administrador del sistema, quiero que todas las operaciones validen seguridad multi-tenant, para prevenir accesos no autorizados.

#### Acceptance Criteria

1. THE Backend_API SHALL extraer el tenant_id del slug en la URL de cada solicitud
2. THE Backend_API SHALL validar que el usuario autenticado tiene acceso al tenant_id extraído
3. THE Backend_API SHALL validar el rol del usuario para operaciones que requieren permisos específicos
4. WHEN un usuario intenta una operación sin permisos suficientes, THE Backend_API SHALL retornar error 403 Forbidden
5. THE Backend_API SHALL validar que todos los recursos accedidos pertenecen al tenant_id del contexto
6. THE Backend_API SHALL prevenir inyección SQL mediante uso de consultas parametrizadas
7. THE Backend_API SHALL validar y sanitizar todas las entradas de usuario

### Requisito 26: Políticas de Row Level Security

**User Story:** Como administrador del sistema, quiero que la base de datos aplique RLS, para garantizar aislamiento de datos a nivel de base de datos.

#### Acceptance Criteria

1. THE Sistema SHALL habilitar RLS en todas las tablas que contienen tenant_id
2. THE Sistema SHALL crear políticas RLS que filtren por tenant_id para operaciones SELECT
3. THE Sistema SHALL crear políticas RLS que validen tenant_id para operaciones INSERT
4. THE Sistema SHALL crear políticas RLS que validen tenant_id para operaciones UPDATE
5. THE Sistema SHALL crear políticas RLS que validen tenant_id para operaciones DELETE
6. THE Sistema SHALL aplicar políticas RLS en Supabase_Storage que validen la ruta tenants/{tenant_id}/
7. THE Sistema SHALL validar que las políticas RLS previenen acceso entre tenants mediante pruebas automatizadas

### Requisito 27: Manejo de Errores y Validaciones

**User Story:** Como usuario, quiero recibir mensajes de error claros, para entender qué salió mal y cómo corregirlo.

#### Acceptance Criteria

1. WHEN ocurre un error de validación, THE Sistema SHALL retornar un código de estado HTTP apropiado (400 Bad Request)
2. WHEN ocurre un error de autenticación, THE Sistema SHALL retornar código 401 Unauthorized
3. WHEN ocurre un error de autorización, THE Sistema SHALL retornar código 403 Forbidden
4. WHEN ocurre un error de recurso no encontrado, THE Sistema SHALL retornar código 404 Not Found
5. WHEN ocurre un error interno, THE Sistema SHALL retornar código 500 Internal Server Error
6. THE Sistema SHALL incluir mensajes de error descriptivos en español en las respuestas
7. THE Sistema SHALL registrar errores internos en logs para debugging
8. THE Frontend SHALL mostrar mensajes de error de forma amigable al usuario

### Requisito 28: Pruebas de Aislamiento Multi-Tenant

**User Story:** Como desarrollador, quiero ejecutar pruebas automatizadas de aislamiento multi-tenant, para garantizar que no hay fugas de datos entre tenants.

#### Acceptance Criteria

1. THE Sistema SHALL incluir pruebas que validen que un usuario de tenant A no puede acceder a datos de tenant B
2. THE Sistema SHALL incluir pruebas que validen que las políticas RLS previenen acceso entre tenants
3. THE Sistema SHALL incluir pruebas que validen que el Backend_API rechaza solicitudes con tenant_id incorrecto
4. THE Sistema SHALL incluir pruebas que validen que Supabase_Storage previene acceso a archivos de otros tenants
5. THE Sistema SHALL ejecutar pruebas de aislamiento en cada build del CI/CD
6. THE Sistema SHALL alcanzar al menos 90% de cobertura de código en pruebas

### Requisito 29: Despliegue y Configuración

**User Story:** Como DevOps, quiero desplegar el sistema en producción, para que los usuarios puedan acceder a la aplicación.

#### Acceptance Criteria

1. THE Sistema SHALL desplegar el Frontend en Vercel con configuración de variables de entorno
2. THE Sistema SHALL desplegar el Backend_API en Google Cloud usando contenedores Docker
3. THE Sistema SHALL configurar Supabase con base de datos PostgreSQL y políticas RLS
4. THE Sistema SHALL configurar Supabase_Storage con estructura de carpetas y políticas de acceso
5. THE Sistema SHALL configurar CORS en Backend_API para permitir solicitudes desde Frontend
6. THE Sistema SHALL configurar HTTPS para todas las comunicaciones
7. THE Sistema SHALL configurar health checks para Backend_API en Google Cloud