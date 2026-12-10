# Kit reutilizable (capítulos 3 al 9)

Estos scripts no modifican nada de los capítulos 1 y 2. Están en el namespace `Nucleo`.

## Preparar una escena (una sola vez por escena)

1. **Fundido**: en tu Canvas crea un panel negro que cubra toda la pantalla y agrégale un `CanvasGroup`.
   Crea un objeto vacío llamado `Fundido`, ponle el script **Fundido** y arrastra el panel al campo *Panel Negro*.
2. **Diálogos**: crea un objeto vacío llamado `GestorDialogos`, ponle el script **GestorDialogos** y arrastra:
   - *Panel Dialogo*, *Texto Dialogo* (TextMeshPro) y *Boton Continuar*.
   - *Panel Respuestas* y, en *Opciones*, un elemento por cada botón de respuesta (botón, texto del botón, check).
   - *Boton Confirmar*.

   Los botones se conectan solos: no hace falta configurar su OnClick.

## Crear una conversación (sin programar)

1. Crea un objeto vacío (ej: `Conversacion_Intro`) y ponle el script **Conversacion**.
2. Arrastra el *Animator* del guía y la *Cámara Principal*.
3. En *Lineas*, agrega una línea por cada texto:
   - **Texto**: lo que dice el guía. Escribe `{nombre}` para usar el nombre del jugador.
   - **Animacion**: opcional, por ejemplo `Greeting` en la primera línea.
   - **Camara**: opcional; la cámara cambia con fundido al llegar a esa línea.
   - **Es Pregunta** + **Opciones**: al terminar la línea aparecen las respuestas con check.
   - **Etiqueta** / **Ir A**: para que cada respuesta lleve a un diálogo distinto. `FIN` termina la conversación.
   - **Al Mostrar** / **Al Responder**: eventos para activar objetos, sonidos, etc.
4. Para empezarla: marca *Iniciar Al Comenzar*, o llama a `Iniciar()` desde otro evento
   (por ejemplo, al terminar una cinemática).
5. En **Al Terminar** conecta lo que sigue (abrir el mapa, empezar un minijuego...).

## Cambiar de escena con fundido

En el OnClick de un botón: objeto `Fundido` → `Fundido.CargarEscena` → escribe el nombre de la escena.

## Guardar progreso (desde código)

```csharp
using Nucleo;

Progreso.CompletarCapitulo(3);
Progreso.Marcar("Cap3_Estacion1");
if (Progreso.EstaMarcado("Cap3_Estacion1")) { ... }
string nombre = Progreso.NombreJugador;
```
