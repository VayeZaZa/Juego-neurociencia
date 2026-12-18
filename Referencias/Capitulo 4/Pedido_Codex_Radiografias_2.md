# Segunda versión de las radiografías (Capítulo 4, Sala 2)

Las etiquetas, la equis y la carta quedaron perfectas: no las toques. Las cuatro radiografías se entienden muy bien, pero quedaron **demasiado realistas** y no combinan con el juego. Hay que rehacerlas como **ilustración**.

**Mira primero el estilo del juego:**
- `Referencias/Capitulo 4/Unity_Sala1.png`
- `Referencias/Capitulo 4/Unity_Alarmita.png`
- `Assets/UI/05_CAPITULO_4/Sala 2 Codex/Etiqueta_Duele.png`

## Cómo deben verse

Como el dibujo de una radiografía en un cuento ilustrado: simple, tierno y limpio.

- Vértebras **gorditas y de esquinas muy redondeadas**, de formas sencillas, con sus dos alitas cortas y redondas a los lados.
- Color casi plano: un tono claro (cerca de `#E6F0FF`), una sombra suave (cerca de `#A9C4F2`) y, si acaso, un brillito arriba. Nada más dentro del hueso.
- Fondo azul noche liso (cerca de `#1B2B63`), con una silueta muy suave del cuerpo en un azul apenas más claro.
- Pelvis y sacro también simplificados, en un azul medio y discretos. Las costillas se pueden quitar.
- Los discos son almohadillas redondeadas, bien visibles.

**Evita:** textura de hueso, transparencias de radiografía real, líneas finas, neblina, brillos tipo fotografía, grano, aspecto 3D realista y facetas duras. Tampoco les pongas caritas.

## Archivos

Reemplaza los cuatro en `Assets/UI/05_CAPITULO_4/Sala 2 Codex/`, con el mismo nombre y tamaño (PNG, 1680 × 1440 px, sin transparencia). No borres los archivos `.meta`.

| Archivo | Qué muestra |
|---|---|
| `Rx_Limpia.png` | Cinco vértebras parejas, con discos gruesos e iguales en azul medio |
| `Rx_Desgaste.png` | La misma espalda, pero los discos 3 y 4 (contando desde arriba) están muy aplastados y los huesos vecinos tienen piquitos redondeados en las esquinas |
| `Rx_Limpia_Color.png` | `Rx_Limpia` con todos los discos en verde menta `#70E2B4` |
| `Rx_Desgaste_Color.png` | `Rx_Desgaste` con los discos 3 y 4 en naranja `#FF8A4A` y los sanos en verde menta |

## Reglas

- La columna queda centrada y en la **misma posición** que en las imágenes actuales, pero un 25 % más ancha para que se lea mejor en el celular. El 15 % de arriba sigue libre: ahí va una etiqueta.
- Cada versión de color coincide **píxel a píxel** con la suya sin color; solo cambian los discos.
- Las dos espaldas son iguales salvo por el desgaste.
- A 300 px de ancho se tiene que notar cuál tiene el desgaste, sin que se vea grave.
- Sin texto, números, flechas ni logos. No cambies scripts, escenas ni otros archivos.
