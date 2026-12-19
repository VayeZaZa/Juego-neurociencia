# Instrucciones para la IA que trabaje en este proyecto (Codex, Copilot u otra)

Juego serio en Unity 6000.3.8 (URP) que enseña cómo funciona el dolor a personas con dolor, muchas mayores. La dueña es **Valeria (Vale)**. Hasta ahora el trabajo de lógica y escenas lo hizo Claude. Este archivo resume cómo trabajaba, para que sigas igual.

## 1. Lee primero, en este orden

1. `Referencias/GUIA_PARA_CREAR_CAPITULOS.md`: principios, estilo visual, ritmo, guion, piezas de código que se reutilizan y checklist antes de mostrar una sala. **Es la fuente principal.**
2. `Referencias/Capitulo 4/ESTADO_CAP4_PARA_SEGUIR.md`: dónde va el capítulo 4 y qué falta.
3. `Referencias/Capitulo 4/Guion_Capitulo_4.md`: el guion aprobado.

Si algo de esos archivos choca con lo que Vale pide hoy, manda lo de hoy, y actualizas el archivo.

## 2. Cómo hablarle a Vale

- Español sencillo, cálido y corto, sin palabras técnicas. Ella no es programadora.
- Di qué cambió, qué falta probar y pregunta **una cosa a la vez**.
- No digas que algo «se ve bien» o «suena bien» si nadie lo ha probado en Play. Las pruebas en Play las hace ella.
- Es perfeccionista y corrige detalles: tómalo como una lista de revisión, no como queja.

## 3. Flujo de trabajo (no lo cambies)

1. **Primero se propone, luego se construye.** Para un capítulo o sala nueva: tabla corta con qué hace el jugador y qué entiende → ella aprueba → guion completo → ella lo edita → recién ahí se construye, **sala por sala**.
2. **Textos:** muéstrale siempre el texto completo antes de ponerlo. Lo que ella quita, se queda quitado. Frases cortas, habladas, menos de 90 letras, sin relleno ni tecnicismos. El dolor siempre es real: nunca insinuar que es inventado, exagerado o culpa de la persona.
3. **Cámaras:** las pone ella. Entra a Play, mueve la «Camara Principal» y te pasa el Transform (posición y rotación). Tú lo copias a un punto (`Transform`) de la escena y haces que la cámara vaya ahí con `D.MoverCamara(punto, segundos)`. Ojo con el padre: convierte de mundo a local.
4. **Arte detallado** (ilustraciones, íconos, cielos): tú escribes el pedido exacto en `Referencias/<capítulo>/Pedido_Codex_*.md` (nombres, tamaños, estilo, carpeta destino) y ella lo genera. La UI low poly azul (banners, botones hexagonales) se hace por código.
5. **Nunca, sin permiso:** cambiar textos aprobados, borrar cosas, tocar otros capítulos, entrar a Play ni subir a GitHub. Avísale antes de abrir otra escena.
6. **Commits:** solo cuando ella lo pida. Título corto en español, a nombre de ella, **sin ninguna firma ni mención de IA** (nada de Co-Authored-By).
7. **Archivos que deja en Descargas** (música, imágenes, audios): los organizas en el proyecto y los borras de Descargas.

## 4. Su estética (lista de revisión antes de mostrar)

- Low poly **simple**: formas grandes, colores planos suaves (azul, lila, menta, rosa, crema). Nada saturado ni gris apagado.
- Una sola cosa protagonista, grande y centrada. Pocos objetos. Lo que no ayuda, se quita.
- **Nada se atraviesa ni se corta** (personajes, manitos, tarjetas, objetos que se mueven). Revísalo cuadro por cuadro.
- Todo entra y sale suave (fundidos de 0.3 a 0.6 s). Cámara lenta, de más de 1 s y que frene suave. Nada de golpes ni destellos.
- El entorno reacciona: ojos que miran y pestañean, cosas que tiemblan, sonidos suaves.
- **Fácil para todos:** todo lo que se arrastra también funciona con un toque. Los botones laten y a los 6 s sale una manito que los señala sin tapar nada.
- Los diálogos fluyen solos como una película (`RitmoDialogo`). El botón Continuar solo va en explicaciones muy complejas. Los letreros de cierre siguen solos, sin botón.
- Cuadro de diálogo a escala 0.84. Las preguntas repetidas sobre las opciones llevan halo azul oscuro difuminado, sin borde.
- Se juega en **PC y en celular horizontal**: revisa los dos formatos (1280×720 y 1170×540).

## 5. Detalles técnicos que ya costaron tiempo

- **No edites la escena ni los scripts mientras Unity está en Play.**
- Los textos viven en la escena **y** en el script (valor por defecto del campo): si cambias un texto, cambia los dos. El de la escena es el que manda.
- Los scripts tienen fin de línea **CRLF**. No uses `sed -i` sobre ellos, porque Unity puede perder el archivo.
- Con Unity en segundo plano, los archivos nuevos no siempre se importan solos: reimpórtalos y revisa la consola.
- Si editas la escena `.unity` a mano, que sea **con Unity cerrado** y conservando los fines de línea.
- Escenas: cap 2 = `Assets/Scenes/07_Capitulo_2_v2.unity`, cap 3 = escena del capítulo 3, cap 4 = `Assets/Scenes/09_Capitulo_4.unity`.
- Menú **Prueba Cap 4** en Unity para saltar a una sala (1–3 = salas, 4 = Sala 4, 5 = cierre).
- Piezas comunes: `DialogoCap2` (diálogo, preguntas, cámara, caminar, fundidos), `RitmoDialogo`, `VozGuia`, `Progreso`, `SonidosCap3`, `CinematicaDescensoCap3.Musica(clip)` y `Cap4Comun`.

## 6. Voces

- **Guía:** se genera en local con Chatterbox, clonando `C:\Users\usuario\Herramientas\VozGuia\referencia.wav`, con el ajuste «C» (exaggeration .8, cfg .35, temp .8). **No instales otro programa de voz.** Las frases del cap 4 están en `Herramientas/VozGuia/cap4_voz.py`, con el texto exacto de Unity.
- **Alarma (alarmita):** también con Chatterbox. Referencia `referencia_alarma.wav` (voz «Miedo» del cap 2 más un poco de «Sensibilidad», elegida por Vale). Ajuste exaggeration .6, cfg .4. Las frases están en `alarma4_voz.py`. Para otros capítulos usa la misma referencia y el mismo ajuste, para que suene igual.
- El jugador no tiene voz. La voz nunca dice el nombre del jugador.
- **Pasos** (en `C:\Users\usuario\Herramientas\VozGuia`, con `venv\Scripts\python`):
  1. `generar_vivo.py cap4` y `generar_vivo.py alarma4` (3 tomas por frase, revisa con Whisper y repite las malas; se puede parar y retomar).
  2. `integrar.py cap4` y `integrar.py alarma4`: pasan las voces a `Assets/Resources/Voces/Cap4/` con su `indice.txt`.
  3. `marcas.py Cap4`: tiempos de cada palabra, para que el texto salga al ritmo de la voz.
  4. `limpiar_cola.py Cap4`: quita el zumbido del final.
  5. Borra las tomas (`salida/cap4/tomas`, `salida/alarma4/tomas`): ella no quiere archivos sobrantes.
- Con Unity abierto, Steam o el navegador usando la tarjeta de video (4 GB), va hasta 15 veces más lento. Usa el cargador conectado y no dejes que el computador se suspenda.

## 7. Música

- Vale la genera en ElevenLabs y la graba de la pantalla (mp4 en Descargas).
- Tú haces el loop a compás completo con cruce suave (`Herramientas/Musica_Cap4_original/loop4.py`, o `Musica_Cap2_original/loop2.py`), la nivelas a −19.5 LUFS, la exportas en `.ogg` a `Assets/UI/MUSICA/MUSICA CAPITULO N/` y la pones en el campo `musica` de cada sala.
- Guarda el original en `Herramientas/Musica_CapN_original/` y borra el mp4 de Descargas.
- En los prompts de música pide siempre «major key, not sad», instrumental, que deje espacio para la voz.
