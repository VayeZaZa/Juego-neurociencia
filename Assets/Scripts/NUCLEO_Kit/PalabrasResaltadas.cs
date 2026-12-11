using System;
using UnityEngine;

namespace Nucleo
{
    /// <summary>
    /// Pinta de un color suave unas pocas palabras importantes en los diálogos.
    /// El texto general sigue blanco: solo se resalta lo que importa, una vez por frase.
    /// Se pone UNO por escena (ej. en "CONTROLADORES") y los diálogos llaman a PalabrasResaltadas.Aplicar(texto).
    /// Si en la escena no hay ninguno, el texto queda tal cual.
    /// </summary>
    public class PalabrasResaltadas : MonoBehaviour
    {
        [Serializable]
        public class Palabra
        {
            [Tooltip("Palabra o frase a resaltar (da igual mayúscula o minúscula)")]
            public string texto;
            public Color color = Color.white;
            [Tooltip("En negrita (para la idea clave, sin cambiar de color)")]
            public bool negrita;
        }

        [Tooltip("Pocas palabras y un solo color suave: el texto general es blanco y solo se resalta lo muy importante.")]
        public Palabra[] palabras =
        {
            new Palabra { texto = "potencial de acción", color = AmarilloSuave },
            new Palabra { texto = "dispara",            color = AmarilloSuave },
            new Palabra { texto = "umbral",             color = AmarilloSuave },
            new Palabra { texto = "dolor agudo",        color = AmarilloSuave },
        };

        public static readonly Color AmarilloSuave = new Color(1f, 0.91f, 0.64f);

        static PalabrasResaltadas instancia;

        void Awake() { instancia = this; }
        void OnDestroy() { if (instancia == this) instancia = null; }

        /// <summary>Devuelve el texto con las palabras clave pintadas (rich text de TextMeshPro).</summary>
        public static string Aplicar(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            if (instancia == null) instancia = FindAnyObjectByType<PalabrasResaltadas>();
            return instancia != null ? instancia.Pintar(texto) : texto;
        }

        string Pintar(string texto)
        {
            if (palabras == null) return texto;
            // las más largas primero ("dolor agudo" antes que otras más cortas)
            var orden = (Palabra[])palabras.Clone();
            Array.Sort(orden, (a, b) => (b.texto ?? "").Length.CompareTo((a.texto ?? "").Length));
            foreach (var p in orden)
            {
                if (p == null || string.IsNullOrEmpty(p.texto)) continue;
                int i = BuscarPalabra(texto, p.texto);
                if (i < 0) continue;   // solo la primera vez en la frase: no saturar
                string original = texto.Substring(i, p.texto.Length);
                string pintado = p.negrita
                    ? "<b>" + original + "</b>"
                    : "<color=#" + ColorUtility.ToHtmlStringRGB(p.color) + ">" + original + "</color>";
                texto = texto.Substring(0, i) + pintado + texto.Substring(i + p.texto.Length);
            }
            return texto;
        }

        /// <summary>Busca la palabra completa (no dentro de otra) y fuera de etiquetas ya puestas.</summary>
        static int BuscarPalabra(string texto, string palabra)
        {
            int i = 0;
            while ((i = texto.IndexOf(palabra, i, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                bool inicioOk = i == 0 || !char.IsLetter(texto[i - 1]);
                int fin = i + palabra.Length;
                bool finOk = fin >= texto.Length || !char.IsLetter(texto[fin]) || palabra == "dispara";   // "dispara" vale también en "disparar"
                bool dentroEtiqueta = texto.LastIndexOf('<', i) > texto.LastIndexOf('>', Math.Max(0, i - 1));
                int abre = texto.LastIndexOf("<color", i, StringComparison.Ordinal);
                int cierra = texto.LastIndexOf("</color>", i, StringComparison.Ordinal);
                bool yaPintada = abre > cierra || texto.LastIndexOf("<b>", i, StringComparison.Ordinal) > texto.LastIndexOf("</b>", i, StringComparison.Ordinal);
                if (inicioOk && finOk && !dentroEtiqueta && !yaPintada) return i;
                i = fin;
            }
            return -1;
        }
    }
}
