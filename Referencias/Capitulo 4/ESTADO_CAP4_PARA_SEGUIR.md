# Capítulo 4: estado para seguir en otra conversación (18-dic-2026)

**Cómo arrancar el chat nuevo:** pedirle a Claude «lee `Referencias/Capitulo 4/ESTADO_CAP4_PARA_SEGUIR.md` y `Referencias/GUIA_PARA_CREAR_CAPITULOS.md`».

## Dónde quedó

- El capítulo 4 está casi terminado. Vale dijo «ya quedó hermoso».
- Escena: `Assets/Scenes/09_Capitulo_4.unity`.
- Script principal de la Sala 4 y del cierre: `Assets/Scripts/04_CAPITULO_4 SCRIPTS/Cap4Sala4Panel.cs`.
- Atajos de prueba en el menú de Unity: **Prueba Cap 4**.
  - 4 = Sala 4.
  - 5 = cierre afuera.
  - «Jugar con el hombre» o «Jugar con la mujer».
- **Nada de esto está en Git todavía.** El último commit es ab097ec (Sala 3). Hacer commit cuando ella lo pida: corto, en español y sin firma de IA.

## Lo último que se hizo (falta su Play)

**Sala 4 ahora es una terraza en la azotea.**
- Va en el objeto «SALA 4 El panel/Terraza», manejado por el script `TerrazaCap4.cs`.
- Hay un cielo nublado que se despeja en cada ronda hasta el atardecer.
- Tiene baranda, matas en macetas y faroles.
- La consola tiene forma de radio antigua o faro: copete con 7 lucecitas, faro, antenitas y 2 relojitos con aguja.
- En cada ronda las luces pasan de naranja titilando a menta fija.
- `Cap4Sala4Panel.Bajar()` sube `terraza.meta`.
- El ático viejo («Cuarto», «Ventana redonda», «Lampara», «Cojin», «Tapete») quedó apagado, sin borrar.
- Mallas y materiales nuevos en `Assets/Modelos 3D/CAP 4/SALA 4/Terraza/`.

**Hecho y aprobado por ella en Play:**
- Pregunta de la familia y sus respuestas.
- «Recuerda…» en el letrero.
- La casa se calma: la cámara baja desde arriba hasta sus ojos, la casa cierra los ojitos y los abre felices, y el cielo se funde.
- Cielo tranquilo de Codex: `Assets/UI/05_CAPITULO_4/Sala 4/Cielo_Tranquilo.png`, con el shader `Cap4/Cielo` (sin neblina).
- Cámaras y lugares afuera puestos por ella: «Puntos/Jugador Afuera», «Camara Afuera», «Alarmita Afuera», «Camara Final».

**Dial evolucionado:**
- El Dial viejo es el modelo 3D del cap 3.
- El nuevo es el 3D de Codex: `Assets/Modelos 3D/CAP 4/SALA 4/Dial_Evolucionado.fbx`, con la ventanita morada.
- Llega con un haz de luz y chispitas, y hace un destello al cambiar.
- El panel «Tu Dial evolucionó» sale abajo y el Dial sube y se mece despacito.
- Al final, el Dial va pequeñito al ladito del explorador.
- La alarmita queda con los ojitos cerrados, sin bailecito.

**La alarma:**
- Habla con la boquita redonda quieta (`AlarmitaCap4.hablando`).
- Al calmarse, su nombre «ALARMA» se vuelve verde (`NombreAmiga`).
- Al agradecer mira de frente a la cámara.

**Música del baile final:** a su volumen de siempre (0.6), con una entrada suave de 1.2 s (`volumenCelebracion`, `subidaCelebracion`).

**Ajustes del 18-dic-2026 (falta su Play):**
- Sala 1: en «Algo le está subiendo el volumen…» la cámara va suave a «Puntos/Camara Buscar» (puesto por ella).
- Sala 3 → 4: el acercamiento de la cámara se cambia ya en negro (antes daba un salto justo antes del fundido).
- Terraza: el farol de la derecha pasó de x 16.5 a 20.5 para que la alarma no lo atraviese.
- Destello cyan al meterse la alarma en la ventanita: sin encontrar todavía (la textura ya no tiene cyan).

**Música (19-dic-2026, falta su Play):** llegada y cierre con CAP3_OTRA_OPCION (le gusta; el cierre la vuelve a poner con fundido). Salas 1 a 4 con sus loops nuevos en `Assets/UI/MUSICA/MUSICA CAPITULO 4/` (originales y `loop4.py` en `Herramientas/Musica_Cap4_original`). Se asumió musica 1→Sala 1 … 4→Sala 4.

**Voces (19-dic-2026):** guía en `Herramientas/VozGuia/cap4_voz.py` (85 frases). Alarma con Chatterbox, referencia `referencia_alarma.wav` (Miedo del cap 2 + un poco de Sensibilidad), frases en `alarma4_voz.py` (19). Pasos al terminar: `integrar.py cap4` y `integrar.py alarma4` → `marcas.py Cap4` → `limpiar_cola.py Cap4` → borrar tomas.
- Cambios de código hechos con Unity cerrado (revisar que compilen al abrirlo): `VozGuia.Normalizar` (un salto de línea cuenta como espacio, para las dos preguntas de dos líneas) y `Cap4Sala4Panel.Cierre` (vuelve la música de la llegada).

## Pendiente del capítulo 4

1. **Que ella pruebe la terraza en Play** (Prueba Cap 4 → 4) y ajustar lo que diga.
2. **Capítulo 3, mismo arreglo del Dial:** Dial más abajo y más grande, panel de «Recibir» más pequeño y menos luz.
   - Script: `Assets/Scripts/03_CAPITULO_3 SCRIPTS/Tramo4Compuerta.cs`, en el panel `panelLogroDial`.
   - **Pedirle permiso antes de abrir esa escena.**
3. **Voces del cap 4:** se generan al final. No antes.
4. Dudas abiertas:
   - el globo «¡Quédate quieta!» o «¡No te muevas!»;
   - borrar los monstruos y la cama viejos ocultos de la Sala 3.
5. **Optimizar el peso del juego** al terminar el cap 4: imágenes grandes y modelos, sin cambiar diseños.
6. **Botón de prueba «Siguiente capítulo»:** quitarlo cuando ella termine de probar.

## Lo que viene

- Pequeños cambios y música.
- **Capítulo 5.** La meta es tenerlo antes de la reunión con los profesores.
  - El lobo del cap 5 lo hace ella en Tripo; se le renueva la membresía mañana.
  - Seguir la guía `Referencias/GUIA_PARA_CREAR_CAPITULOS.md`: primero guion e idea, se muestran y ella aprueba, y después se construye.

## Recordatorios de cómo trabajar con Vale

- Hablarle en español sencillo y cálido.
- Las cámaras las pone ella: pasa el Transform en Play y Claude lo copia a un punto.
- Antes de aplicar diálogos, mostrarle los textos.
- Arte y UI: Claude escribe el pedido exacto y ella se lo pasa a Codex.
- No editar ni guardar la escena mientras Unity está en Play.
- No usar `sed -i` en los scripts. Los archivos tienen fin de línea CRLF.
