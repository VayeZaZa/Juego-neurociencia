# Guía para crear capítulos · Neurociencia del Dolor

**Para la IA que va a trabajar en el juego.** Léela completa antes de proponer o tocar algo. Reúne lo que Valeria ya decidió en los capítulos 2 y 3: no lo vuelvas a preguntar ni lo cambies por tu cuenta. Si algo de aquí choca con lo que Valeria te pide hoy, manda lo de hoy, y actualizas esta guía.

Actualizada: 15 de diciembre de 2026.

---

## 1. El juego en pocas líneas

- Juego serio en Unity (6000.3.8, URP) que enseña cómo funciona el dolor.
- **Público:** personas con dolor, muchas mayores o con poca costumbre de usar tecnología.
- **Se juega en PC y en celular horizontal.** Todo debe verse bien en los dos.
- Dos personajes siempre: el **jugador** (hombre o mujer, con su nombre) y el **guía** (médico de bata, gafas y bigote).
- Cada capítulo es una **película interactiva corta**: se conversa, se toca, se arrastra y se ve qué pasa.
- El juego completo (capítulos 1 a 9) debe estar en **febrero de 2027**.

**La prueba de cada escena:** ¿una persona mayor, que nunca ha jugado, entiende qué hacer sin ayuda? Si no, se simplifica.

## 2. Los principios

1. **Una cosa a la vez.** Una idea, una acción y un punto de atención por momento.
2. **Se entiende jugando.** Primero pasa algo y después el guía lo nombra. No se da una clase.
3. **Sencillo, no infantil.** Tierno y cálido, pero con respeto por quien tiene dolor.
4. **Sin castigo.** Equivocarse da una pista amable y otra oportunidad. No hay puntajes ni «perdiste».
5. **Calma.** Nada aparece, se mueve ni cambia de golpe.
6. **Menos es más.** Si un elemento no ayuda a entender o a jugar, se quita.
7. **Cada capítulo tiene su esencia, pero todos son el mismo juego** (sección 3).

## 3. Qué cambia y qué se mantiene

**Cada capítulo tiene de propio:**
- Su **mundo**, con un escenario que sea la metáfora del tema.
- Su **forma de viajar** entre escenas, para que todo se sienta conectado.
- Su **mecánica estrella**, la que se recuerda.
- Su ambiente de color, su música y su premio.

| Capítulo | Mundo | Cómo se viaja | Lo que se recuerda | Premio |
|---|---|---|---|---|
| 2 | Palacio de la percepción | Mapa en colina que va bajando, con las cabecitas saltando | Tablero, Ferrari, las seis voces, puente de cristal | La Lente |
| 3 | Dentro del cuerpo | Caminando y siguiendo los nervios | Vidrio, sensores, compuerta | El Dial |
| 4 | Casa de las alarmas | Subiendo la casa por un camino de luz, detrás de la alarmita | La alarmita y la casa que se calma | Sigue con el Dial |

**En todos se mantiene:** los personajes, el estilo low poly, el cuadro de diálogo, los botones, la forma de preguntar, el banner de premio, el baile final, la pantalla de fin de capítulo y el ritmo.

**Estructura de un capítulo:**
1. Portada con número y nombre, y llegada de los personajes.
2. Saludo y una pregunta sobre lo que el jugador cree.
3. Cuatro salas, cada una con **una acción distinta**. No repetir la misma mecánica dos veces seguidas.
4. Cada sala cierra con un letrero de una sola frase: la idea clave.
5. Premio, despedida corta y cálida, baile y pantalla final.

## 4. Dirección visual

**Modelos**
- Low poly **simple**: formas grandes, pocas caras y colores planos suaves. Sin texturas realistas ni detalles pequeños.
- Livianos. Si un objeto se ve de cerca, se simplifica su forma; no se le agrega detalle.
- Personajes nuevos: redonditos, con ojos grandes y cara en geometría, como las emociones de la Sala 3 del capítulo 2.

**Color**
- Base azul, con lila, menta, rosa y crema suaves. Ni gris apagado ni chillón.
- El color comunica: rojo suave = alarma o error, verde menta = bien o calma, amarillo suave = lo importante.
- El color **nunca va solo**: siempre lo acompaña un texto, una forma o un movimiento.

**Escenario**
- Pocos objetos, acomodados alrededor de lo que hay que mirar, con aire entre ellos.
- Que el fondo no compita con los personajes ni con la interfaz.
- No usar islas flotantes en paisajes: se rechazaron por raras. Mejor un suelo que llegue al horizonte.

**Interfaz**
- Estilo **low poly azul**: facetas, banners alargados con borde celeste, botones hexagonales, texto blanco.
- Premios: banner crema ancho con borde morado y botón «Recibir» lila, que pasa a verde menta con un chulito.
- Letra grande. Botones grandes, fáciles de tocar con el dedo y lejos de los bordes.
- Máximo un panel a la vez. Dos opciones por pregunta; tres solo en las preguntas con frases sugeridas.
- Si la pregunta se repite sobre las opciones, lleva detrás un halo azul oscuro difuminado, sin borde.
- Sin emojis, sin símbolos « » en pantalla, sin marcos dobles ni líneas blancas de más.
- Palabras resaltadas: muy pocas, en colores suaves. El resto del texto, blanco.
- Cuadro de diálogo a escala **0.84**, máximo tres líneas.

**Dónde mirar.** La primera vez que aparece una acción, un manito animado muestra el gesto. Al arrastrar, se mueve hacia los dos lados, para no revelar la respuesta.

## 5. Movimiento y ritmo

- Todo entra y sale con fundido o crecimiento suave (0.3 a 0.6 s).
- Cámara: movimientos lentos, de más de un segundo, que frenan con suavidad. Nada de giros rápidos.
- Los personajes arrancan y frenan de a poco: correr → caminar → quieto.
- Cambio de sala: fundido a negro, transición propia del capítulo (unos **6 segundos**) y un respiro antes de mostrar la sala. Que nunca pase de una.
- Después de que pase algo importante, medio segundo o uno para verlo antes de que alguien hable.
- Nada de destellos blancos ni parpadeos rápidos. El aviso de error es un brillo rojo suave en los bordes, de un segundo.
- Los personajes se miran entre ellos en tres cuartos; no miran de frente a la cámara.
- Las animaciones en bucle terminan cuando deben: si el jugador deja de bailar, el guía deja de aplaudir.

**Botón Continuar**
- Se ve desde que empieza la frase, y tocarlo pasa a la siguiente.
- **No se usa en medio de un juego** (arrastrar, tocar personajes): la frase se dice y sigue sola, para no cortar la diversión.

## 6. Guion

Es lo que más se ha corregido, así que ve con cuidado.

- Frases **cortas y habladas**, como las diría una persona cercana. Una idea por frase y casi siempre menos de 90 letras.
- Se parte de las **ideas** del Excel, no de sus palabras: sus diálogos suenan raros.
- Nada de relleno: si ya se ve en pantalla, no se dice. Si ya se dijo, no se repite.
- No repetir muletillas («lo guardo para más adelante» salió dos veces y hubo que cambiarla).
- Sin tecnicismos. Si uno hace falta, se muestra antes con algo que se vea.
- Escribe pensando en el oído: lee cada frase en voz alta. Comas solo donde se respira.
- `{nombre}` pone el nombre del jugador y `{o}` pone o/a. No usar @.

| Así no | Así sí |
|---|---|
| Cuando hay algo más urgente, tu cerebro puede bajar el dolor unos segundos. Cuando pasa la urgencia, el dolor vuelve. | Si hay algo urgente, tu cerebro puede bajar el dolor unos segundos. |
| ¡Gracias por contarme! Piensa en tus respuestas: al final vamos a ver si siguen igual. | ¡Gracias por contarme! Vamos a averiguarlo. |

**Cuidado clínico**
- Nunca dar a entender que el dolor es inventado o culpa de la persona. El dolor **siempre es real**.
- No prometer curas ni dar dosis o indicaciones médicas.
- El Excel trae por capítulo una lista de cosas que hay que **EVITAR**: respétala.
- Los textos entre corchetes del Excel los completa el equipo clínico. No los inventes.

## 7. Cómo trabajar con Valeria (en este orden)

1. **Lee** la hoja `CAPn_INTERACTIVO` de `Neurociencia_Del_Dolor/NEUROCIENCIA JUEGO COMPLETO ACTUALIZADO.xlsx`. El archivo «OLD NO MORE» no se usa.
2. **Propón el capítulo** en una tabla corta: qué hace el jugador en cada sala y qué entiende. Incluye la esencia y cómo se viaja. Un bosquejo ayuda mucho.
3. **Espera el visto bueno.**
4. **Escribe el guion completo y en orden**, para que lo edite. Valeria lo copia, quita frases y anota ideas entre paréntesis. Lo que quita, se queda quitado.
5. **Construye sala por sala**, empezando por la primera. No armes el capítulo entero sin mostrar.
6. **Muestra imágenes** en celular y PC. Valeria lo prueba en Play y corrige.
7. **Música** al final: le das las instrucciones para ElevenLabs, graba la pantalla y deja los videos en Descargas.
8. **Voz del guía** de última, con el guion ya cerrado y una **muestra corta aprobada** antes de generar todas.
9. **GitHub** solo cuando lo pida.

**Quién hace qué**
- **Claude:** lógica, escenas, modelos sencillos, interfaz por código, sonidos y procesar audio.
- **Codex:** ilustraciones e imágenes con más detalle. Claude escribe el texto del pedido y, si sirve, un bosquejo; Valeria lo pasa a Codex.
- **Valeria:** decide, edita el guion, prueba en Play y acomoda las cámaras (mueve la cámara en Play y pasa los números del Transform).

**Al hablarle:** español sencillo, corto y sin palabras técnicas. Di qué cambió, qué falta probar y pregunta una cosa a la vez. No afirmes que algo se ve o suena bien si nadie lo ha probado en Play.

**Nunca, sin permiso:** cambiar textos aprobados, borrar cosas, tocar otros capítulos, entrar a Play ni subir a GitHub.

**Commits:** título corto en español, a nombre de Valeria y sin ninguna firma ni mención de IA.

## 8. Con qué se arma (no lo hagas de cero)

**Modelo a seguir:** `Assets/Scenes/07_Capitulo_2_v2.unity`. Para un capítulo nuevo, crea una escena aparte copiando esa y limpiándola. No edites la original.

| Pieza | Para qué sirve |
|---|---|
| `DialogoCap2` | Diálogos, preguntas, cámara, caminar, aplausos, letreros y fundidos |
| `Guia(frase)` | El guía habla y espera Continuar. Una frase vacía se salta sola |
| `GuiaYSigue` / `HablaVozYSigue` | Hablan y siguen solos, sin botón |
| `RitmoDialogo` | Los diálogos avanzan solos, como una película. Continuar solo sale con `RitmoDialogo.PedirBoton(frase)` (solo explicaciones muy complejas, de detenerse a pensar); las preguntas pasan solas a sus opciones. Al dar un premio, el guía lee el panel en voz alta y explica para qué sirve. Los letreros que cierran una actividad también siguen solos: `RitmoDialogo.PausaLetrero()`. Tocar el texto adelanta. Con el botón esperando, también vale tocar el cuadro o cerca del botón, y a los 6 s sale una manito que lo señala. Todo lo que se arrastra debe funcionar también con un toque |
| `Preguntar` | Pregunta de dos opciones |
| `Cap2PanelConfianza` | Escala del 1 al 5 |
| `Cap2PanelEscribir` | Tres frases sugeridas y «Escribir la mía» |
| `Cap2PanelTarjetas` | Arrastrar a dos cajas, con pista y aviso rojo suave |
| `Cap2Mapa` | Viaje entre salas, con `CambiarEscena(preparar, viaje)` |
| `Tramo4Compuerta` (cap. 3) | Respiración guiada y entrega del Dial |
| `Tramo3Sensores` (cap. 3) | Girar la perilla del Dial |
| `FinCapitulo3` | Pantalla final; se elige el número de capítulo |
| `Progreso`, `PalabrasResaltadas`, `VozGuia` | Guardado, colores en el texto y voces |
| `SonidosCap3` | Clic, pop, campanita, premio y whoosh |
| `CinematicaDescensoCap3.Musica(clip)` | Cambia la canción con fundido |

**Orden de la escena:** un objeto por sala, separado de los demás; una interfaz por sala dentro de `Canvas`; los controladores juntos. Cada sala llama a la siguiente al terminar.

**Herramientas** en `C:\Users\usuario\Herramientas\`: `VozGuia` (voces), `modelos_junta_lowpoly.py` (personajes low poly), `mapa_colina.py` (fondos low poly) y `Musica_Cap2_original` (cómo se hace el loop).

**Detalles técnicos que ya costaron tiempo**
- Revisa `Application.isPlaying` antes de tocar la escena. Si está en Play, pide que lo pare; tampoco edites scripts en ese momento.
- Los textos viven en la escena **y** en el script: cambia los dos.
- Con Unity en segundo plano los archivos no siempre se importan: hazlo a mano y revisa la consola.
- No uses `sed -i` sobre los scripts.
- Para ver la interfaz sin Play: guarda, simula con una cámara temporal a 1170×540 y 1280×720, y reabre la escena para descartar.
- El lienzo mide 800 de ancho; el alto es unos 370 en celular y 450 en PC.
- Para aplaudir, usa `GuiaAplaude(true/false)`; el parámetro «Aplaudir» del Animator no hace nada.
- `Manito_Senala.png` apunta hacia abajo.
- Música en loop a compás completo, a −19.5 LUFS. La voz del guía va a −16 y la música baja sola mientras habla.
- Voz del guía: siempre la misma, con la entonación «C» (la más expresiva). Frases en `capN_voz.py` con su puntuación natural, sin comas ni «...» de más. Pasos: `generar_vivo.py capN` → `integrar.py capN` → `marcas.py CapN` → `limpiar_cola.py CapN`. Con Unity cerrado va mucho más rápido.
- Escena nueva: agrégala a Build Settings y conecta el menú (`CambiarEscena.cs`).

## 9. Revisión antes de mostrar una sala

- [ ] ¿Se entiende qué hacer sin leer instrucciones largas?
- [ ] ¿Hay una sola cosa importante en pantalla?
- [ ] ¿La acción es distinta a la de la sala anterior y da gusto hacerla?
- [ ] ¿Enseña lo que pide el Excel, sin nada de su lista de EVITAR?
- [ ] ¿Se puede quitar alguna frase, objeto o panel? Quítalo.
- [ ] ¿Todo entra y sale suave, sin cortes ni saltos de cámara?
- [ ] ¿Equivocarse se siente amable y se nota con color **y** texto?
- [ ] ¿Se lee y se toca bien en celular y en PC, sin nada cortado ni tapado?
- [ ] ¿Combina con los capítulos 2 y 3 y tiene algo propio?
- [ ] ¿Sin errores en la consola y con la escena guardada?

---

## 10. Capítulo 4 · La Casa de las Alarmas (en qué vamos)

**Idea:** el jugador llega pensando «si me duele tanto con tan poco, es que estoy muy dañado». Descubre que su alarma está muy sensible y que eso puede cambiar.

**Decidido**
- Hay una **alarmita** como personaje, tierna y hecha como las emociones del capítulo 2. Al inicio todo la asusta; al final está tranquila.
- El **Dial es el mismo del capítulo 3**, con el mismo diseño y girando la perilla. No se rediseña.
- Las escenas deben sentirse **conectadas**.
- Si falta arte de interfaz, se le pide a Codex con un bosquejo.

- **La casa** (le encantó): gigante y viva, con cara; cuartos torcidos apilados encima; por dentro todo es gigante y ellos son pequeñitos. Al llegar está asustada y temblando; al final, derechita y sonriendo. Dibujo: `Referencias/Capitulo 4/Casa_Viva.png` (las ideas previas están en la misma carpeta).
- Se sube piso por piso: entrada, radiografías, cuatro cuartos y panel del Dial. La alarmita corre adelante por un camino de luz y la cámara la sigue, sin pantallas negras. Tras cada sala se ve la cara de la casa, cada vez más tranquila.

- **Colores de la casa** (suaves, no bruscos): entrada lila (184,172,220), radiografías azul (164,198,218), cuatro cuartos rosado (240,184,186), piso del Dial menta (170,210,194), techo azul lavanda (94,108,190) y (112,128,208), bordes crema (244,236,220), puerta durazno (246,212,170), ventanas tranquilas amarillo cálido (255,226,150), mejillas (240,166,180).
- **El guion v1 le gustó** (16-dic-2026): `Referencias/Capitulo 4/Guion_Capitulo_4.md`. Es la base para construir; si pide cambios, se ajusta.
- Dos versiones de ruido, usando la respuesta del capítulo 2 (`Cap2Prologo.CatastrofismoAlto`) para no preguntar lo mismo otra vez.
- La decisión de descansar o moverse un poquito se pregunta una sola vez, en las radiografías. El Excel la repite al final (4A/4B, sala 4) y esa segunda se dejó fuera. Si el equipo clínico la pide, se agrega.

**Evitar (del Excel):** decir que la casa está «dañada», «sistema de armas» o «silenciador», y mostrar el Dial como puntaje. En pantalla dice «cómo está hoy el volumen». Las radiografías las debe revisar el equipo médico.

**Construido (16-dic-2026). La llegada y la Sala 1 ya las vio en Play y le encantaron:**
- Escena `Assets/Scenes/09_Capitulo_4.unity`. No está en Build Settings ni en el menú. La pantalla final todavía tiene los textos del capítulo 2.
- **Llegada** (`Cap4Llegada`): portada, caminata, la casa tiembla, conversación, se abre la puerta y entran.
- **Sala 1** (`Cap4Sala1Entrada`): cae la hoja, pregunta, notita, Dial, la perilla se devuelve, letrero y subida por el camino de luz. Termina en negro: ahí se conecta la Sala 2 (`alTerminar`).
- Dial: alto = hoja y suena; apagado = humo y no avisa; medio = pasa el gato sin asustarla y avisa del humo. Se termina al dejarlo en medio.
- Para probar solo la sala 1: marcar «Empezar En Sala 1» en «CONTROLADORES CAP 4/Llegada».
- `CasaVivaCap4` (temblor, ojos, puerta) y `AlarmitaCap4` (`Animar`, `Sonar`, `Correr`). La casa tranquila ya tiene su cara y su cielo, apagados para el cierre.
- Cada lugar tiene su propia luz. «SALA 1 La entrada» se deja apagada en la escena: con las dos luces prendidas los colores se queman. A Valeria le gustan apagaditos y suaves.
- La respuesta queda en `Cap4_Creencia` (1 = reacciona demasiado, 2 = dañada), para el cierre.
- Música provisional: `CAP3_OTRA_OPCION`. Sonido de la alarmita: `SFX_ALARMITA.wav`.
- Se rehacen con `Herramientas/modelos_casa_alarmas.py` (modelos) y `Herramientas/arte_cap4.py` (portada, Dial con «VOLUMEN» y sonido). Fotos: `Referencias/Capitulo 4/Unity_*.png`.

- **Sala 2** (`Cap4Sala2Radiografias`, escenario «SALA 2 Las radiografias» en x = 2000): cuarto de fisioterapia azul en penumbra con lámpara cálida. La pelota roza a la alarmita; baja la luz y llegan las dos láminas con sonido; el jugador toca una (la manito señala desde el borde, sin tapar), «esa no» con equis, toca la otra, tampoco; los colores y los carteles explican (desgaste «No le duele» / limpia «Le duele mucho»); decisión (`Cap4_Decision`); la carta del mito vuela al cajón; letrero; sale la puertita y la alarmita escapa. Termina en negro: ahí se conecta la Sala 3 (`alTerminar`). Probada de principio a fin; **aprobada por Valeria (17-dic-2026)**; falta que el equipo médico revise las radiografías. Sonidos: `sonidos_sala2_cap4.py`.
- La frase «Hay personas con desgaste…» se partió en dos para que cada carita salga con su parte.
- `Cap4Comun`: letrero, subida por el camino de luz, `Mirar` y `Crecer`. Úsalo en las salas que siguen.
- Para probar solo la sala 2: «Empezar En Sala 2» en «CONTROLADORES CAP 4/Llegada». Foto: `Unity_Sala2.png`.

- **Rediseño pedido por Valeria (16-dic-2026, reemplaza lo anterior donde choque):**
  - **Sala 1 con vida** (Valeria: «me gusta que el entorno reaccione»): la alarmita tiene ojos que siguen lo que pasa (`alarmita.mirada`), pestañea, mueve las manitos (óvalos simples, sin dedos) y al sonar se enciende (aros y luz: rojos con volumen alto, amarillos suaves en medio). La misma hoja verde hace temblar el cuarto con el volumen alto (`Temblar`) y nada en medio. `GatoCap4` (low poly liso y uniforme, sin mechones ni bolitas): camina, maúlla, se acuesta y ronronea. Tostador grande en el piso y mucho humo. Sonidos: `sonidos_sala1_cap4.py`. Para probar directo: `empezarEnSala1` en Cap4Llegada.
  - Los cuartos van **conectados, sin pantalla negra**: se abre la puerta y la cámara sigue hasta el otro cuarto. Transiciones cortas. De la llegada a la Sala 1 ya está: la Sala 1 está justo detrás de la puerta (z = -40), la cámara pasa por encima de ellos hasta un primer plano de la puerta, y ahí el **color de la puerta** cubre la pantalla ANTES de que los personajes entren; al aclararse ya vienen caminando adentro (`Cap4Llegada.Entrar`). Al abrir la puerta la música se apaga, suena `SFX_ENTRAR.wav` (`sonido_entrar_cap4.py`) y la música vuelve después del susto de la hoja. Las puertas quedan recostadas contra la fachada, lisas (sin herrajes); ya no hay escalón crema. Falta Sala 1 → Sala 2.
  - La casa es **la original** (probamos otras tres y volvió a esta: no rediseñarla). **Torcida al llegar y derechita al final** (`CasaVivaCap4.desorden` 1 → 0). Pestañea con párpados.
  - Afuera: árboles de varias copas facetadas, bosque alrededor, camino de tierra sencillo, sin piedras (recto por donde caminan, x = 0), faroles alejados del camino, flores, lucecitas y cielo pintado (`Cielo Noche.mat`). Sin nubes 3D.
  - La luz ambiente de noche solo se usa afuera (campos en `Cap4Llegada`).
  - Sala 1 con más cosas de hogar (`Sala_Hogar`): le gustó.
  - El cielo es `Cielo_Nocturno_360.png`, hecho por Codex (le encajó mejor que uno pintado): panorama 360° de 4096x2048, en el material `Cielo Noche`, rotación 270 para que el centro quede detrás de la casa.

**Siguiente paso:** Sala 2 aprobada; seguir con la Sala 3 (los cuatro cuartos).

## 11. Pendientes del capítulo 2

- Voces del guía ya generadas con el guion nuevo (16-dic-2026). Falta oírlas en Play.
- Recorrerlo completo entrando desde el menú.
- La versión vieja ya se borró (16-dic-2026): solo la escena `07_Capitulo_2` y sus scripts. Los modelos, imágenes y demás recursos se conservan porque Valeria lo pidió: no borrarlos. El respaldo está en el historial de GitHub (commit 434f2bb).

**Aprendido en la Sala 1 del cap 4**
- Fondos lisos, suaves y con pocas cosas. Nada de paredes facetadas ni colores saturados.
- Los personajes miran la escena de espaldas y se voltean solo al hacer la pregunta (`D.Encarar(1.6f, punto, true)`: el guía gira por su derecha).
- Cada opción del jugador tiene su propia respuesta del guía, como en las filas «Respuesta A/B» del Excel.

## 12. Revisión contra el Excel (16-dic-2026), pendiente de aprobar

- **Cap 3, nociceptores: HECHO (16-dic-2026), falta su Play.** Tres frases con voz en `Tramo3Sensores.NombrarSensores()`, después del puzzle. El detector de humo está propuesto aparte, sin aprobar.
- **Cap 4, Sala 1:** el guía no responde a la opción 1A/1B; el Excel sí.
- **Cap 4, Sala 4:** la decisión 4A/4B NO es repetida (trata de repartir la energía); se recomendó devolverla. Corrige lo dicho en la sección 10.
