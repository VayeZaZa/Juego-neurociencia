# Pedido de arte: Capítulo 4, Sala 2 «Las radiografías»

Juego serio en Unity sobre el dolor, para todas las edades (muchas personas mayores). Debe verse tranquilo, claro y amable: nada de miedo, sangre ni realismo crudo.

**Mira primero** `Referencias/Capitulo 4/Referencia_Codex_Sala2.png`: así se ve hoy la sala. Las radiografías actuales son provisionales y son lo que hay que reemplazar. No modifiques scripts, escenas ni otros archivos: solo crea las imágenes.

Guarda todo en `Assets/UI/05_CAPITULO_4/Sala 2 Codex/` con los nombres exactos de abajo.

## 1. Las radiografías (lo más importante)

Cuatro imágenes PNG de **1680 × 1440 px** (horizontales, proporción 7:6), sin marco y sin transparencia.

Son la espalda baja vista **de frente**: las cinco vértebras lumbares, los espacios entre ellas, el comienzo del sacro y, muy suave al fondo, la sombra de la pelvis y de las últimas costillas.

Estilo: ilustración bonita de radiografía, que se reconozca de inmediato como una de verdad, pero simplificada y limpia. Huesos blanco azulado luminosos, con volumen suave y bordes redondeados; fondo azul noche (cerca de `#16234F`) con un degradado delicado. Sin facetas duras, sin ruido, sin grano.

| Archivo | Qué muestra |
|---|---|
| `Rx_Limpia.png` | Espalda sana: vértebras parejas y espacios amplios e iguales |
| `Rx_Desgaste.png` | La misma espalda con desgaste en **dos espacios seguidos** (L3-L4 y L4-L5): más angostos, con bordes más blancos y piquitos de hueso pequeños |
| `Rx_Limpia_Color.png` | Igual a `Rx_Limpia`, con los discos encendidos en verde menta suave (cerca de `#70E2B4`) y un brillo tenue |
| `Rx_Desgaste_Color.png` | Igual a `Rx_Desgaste`, con los dos espacios gastados en naranja cálido (cerca de `#FF8A4A`) y los sanos en verde menta |

Reglas:
- Cada versión de color debe coincidir **píxel a píxel** con la suya sin color (misma posición, tamaño y huesos): en el juego una se funde en la otra.
- Las dos espaldas tienen la misma posición, tamaño y luz. La única diferencia es el desgaste.
- El desgaste se tiene que notar desde lejos, en un celular, sin verse grave.
- La columna va centrada y ocupa casi todo el alto, pero deja libre de detalles importantes el **15 % de arriba**: ahí sale una etiqueta.
- Sin texto, letras, números, flechas ni logos.

## 2. Piezas para los letreros

PNG con **fondo transparente**, sin texto (el texto lo pone el juego). Mismo estilo entre ellas: low poly suave, bordes redondeados, azul claro y blanco, sencillo.

| Archivo | Tamaño | Qué es |
|---|---|---|
| `Etiqueta_Duele.png` | 1150 × 280 | Etiqueta coral suave con borde blanco. Centro liso para el texto |
| `Etiqueta_NoDuele.png` | 1150 × 280 | La misma, en verde menta |
| `Marca_No.png` | 512 × 512 | Círculo coral con una equis blanca redondeada. Amable, no de alarma |
| `Carta_Mito.png` | 1360 × 768 | Carta de papel crema con borde blanco y un detalle pequeño en una esquina. Centro liso para el texto |

## Antes de entregar

- Los 8 archivos están en la carpeta, con el nombre y el tamaño exactos.
- Al poner cada versión de color encima de la suya sin color, los huesos no se mueven.
- Vistas en pequeño (300 px de ancho), se distingue cuál tiene el desgaste.
