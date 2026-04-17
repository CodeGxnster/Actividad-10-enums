# Actividad 10: Gestión de Estados de un Sistema

Este proyecto es una aplicación de consola en C# diseñada para 
gestionar las solicitudes de clientes de una empresa de servicios 
tecnológicos. Permite registrar nuevas solicitudes, mostrar el 
registro completo, buscar por identificador y actualizar el estado 
de las mismas.

## Explicación del uso del enum

En este sistema, se implementó el enumerador `EstadoSolicitud` para 
resolver el problema de la desorganización de los datos. En lugar 
de usar texto libre (lo cual puede generar errores tipográficos e 
inconsistencias como "pendient" o "procesando"), el `enum` restringe 
los estados de las solicitudes a cuatro valores constantes y exactos:

* `Pendiente`
* `En_Proceso`
* `Completada`
* `Cancelada`

**¿Por qué es útil?** Garantiza la integridad y consistencia de los 
datos, facilita el control del flujo del proceso y hace que el 
código sea mucho más limpio, seguro y fácil de mantener.

## Capturas de Pantalla

![Captura opcion 1](./captura1.png)
![Captura opcion 2](./captura2.png)
![Captura opcion 3](./captura3.png)
