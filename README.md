# Baloto Online para Android

Aplicación móvil para consultar y analizar el historial de sorteos de Baloto.
Permite generar combinaciones de referencia usando datos históricos, revisar
frecuencias y comparar un tiquete con resultados guardados.

## Descargar e instalar

La aplicación se distribuye como un único archivo `.apk`. No necesita instalar
otro programa, complemento, runtime, navegador ni archivo adicional: todo lo
necesario para Android está incluido dentro del APK.

[Descargar la última versión de Baloto Online Android](https://github.com/colombianitov2/Baloto-app-online-Android/releases/latest)

Abre el archivo descargado en el teléfono y autoriza la instalación desde esa
fuente cuando Android lo solicite. Requiere Android 8 o superior y está
preparada para teléfonos ARM64.

Si ya tienes Baloto Online Android, abre **Configuración → Actualizar** o instala
el nuevo APK encima de la versión anterior. Así conservas el historial.

> Android utiliza archivos `.apk`; un `.exe` corresponde a Windows y no puede
> instalarse directamente en un teléfono Android. Para el teléfono, el único
> archivo necesario es el APK del enlace anterior.

## ¿Para qué sirve?

Baloto Online conserva y analiza resultados históricos para estudiar sus patrones
estadísticos. Puede:

- Generar una combinación automática.
- Proponer números por frecuencia o mediante selección ponderada por el historial.
- Ingresar, importar y exportar sorteos en TXT.
- Consultar el historial y analizar frecuencias por posición, mes y año.
- Consultar los aciertos y saber si corresponde un premio mayor, un premio por
  aciertos o el reembolso de la apuesta según la fecha y el resultado guardado.
- Actualizar resultados desde la web oficial de Baloto.
- Consultar la primera página y avanzar hasta encontrar resultados conocidos,
  conservando el progreso si una primera descarga se interrumpe.

Las sugerencias son estadísticas y no predicen ni garantizan el resultado. Cada
sorteo es aleatorio.

## Uso básico

1. Abre la aplicación.
2. Pulsa `Actualizar desde web` para cargar o completar el historial.
3. Consulta `Historial` y `Tabla de análisis`.
4. Usa uno de los generadores para obtener una combinación de referencia.
5. En `Verificador de tiquetes`, ingresa los números en cualquier orden y la
   Súper Balota aparte. Escoge la fecha del sorteo de tu tiquete para ver los
   aciertos y qué premio corresponde. Usa **Ver pago y resultado oficial** para
   consultar el valor publicado por el operador. Sin fecha, busca coincidencias
   completas en el historial.

El historial se guarda en el almacenamiento privado de la aplicación. Al
desinstalarla, Android elimina esos datos; exporta el historial a TXT para
conservar una copia.

## Privacidad y conexión

No requiere una cuenta. Solo necesita Internet para actualizar resultados o
consultar nuevas versiones. El historial permanece en el teléfono, salvo que el
usuario lo exporte.

## Código y versiones

- [Repositorio Android](https://github.com/colombianitov2/Baloto-app-online-Android)
- [Versión publicada](https://github.com/colombianitov2/Baloto-app-online-Android/releases/latest)
- Paquete: `com.colombianitov2.baloto`

El proyecto Windows original se conserva en su repositorio independiente. Este
repositorio contiene la adaptación Android y el APK publicado.
