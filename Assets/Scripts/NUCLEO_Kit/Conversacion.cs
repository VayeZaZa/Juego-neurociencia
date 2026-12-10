using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Nucleo
{
    [Serializable]
    public class OpcionRespuesta
    {
        [Tooltip("Texto que aparece en el botón de la opción.")]
        public string texto;
        [Tooltip("Opcional: etiqueta de la línea a la que salta si eligen esta opción. Vacío = sigue con la siguiente línea.")]
        public string irA;
    }

    [Serializable]
    public class LineaDialogo
    {
        [Tooltip("Opcional: nombre de esta línea para poder saltar a ella (ej: \"respuestaSi\").")]
        public string etiqueta;

        [TextArea(2, 5)]
        [Tooltip("Escribe {nombre} para usar el nombre del jugador.")]
        public string texto;

        [Header("Guía")]
        [Tooltip("Opcional: animación que se reproduce antes de hablar (ej: Greeting).")]
        public string animacion;
        public float esperaAnimacion = 0.8f;

        [Header("Cámara")]
        [Tooltip("Opcional: cámara que se activa en esta línea.")]
        public GameObject camara;
        public bool conFundido = true;
        [Tooltip("Movimiento lateral suave de la cámara (0 = quieta).")]
        public float paneoLateral = 0f;

        [Header("Pregunta (al terminar la línea)")]
        public bool esPregunta;
        public List<OpcionRespuesta> opciones = new List<OpcionRespuesta>();
        [Tooltip("Opcional: guarda la opción elegida (1, 2, 3...) con esta clave.")]
        public string claveGuardado;
        [Tooltip("Recibe el número de opción elegida (1, 2, 3...).")]
        public UnityEvent<int> alResponder;

        [Header("Extras")]
        [Tooltip("Se ejecuta cuando aparece esta línea (activar objetos, sonidos...).")]
        public UnityEvent alMostrar;
        [Tooltip("Opcional: al terminar, saltar a esta etiqueta. Escribe FIN para terminar la conversación.")]
        public string irA;
    }

    /// <summary>
    /// Una conversación completa, armada desde el Inspector. No hace falta programar.
    /// Llama a Iniciar() desde un evento, un trigger o un botón.
    /// </summary>
    public class Conversacion : MonoBehaviour
    {
        [Header("Personaje que habla")]
        public Animator guia;
        public string parametroHablando = "Hablando";

        [Header("Cámaras")]
        [Tooltip("La cámara normal de juego. Se apaga cuando una línea activa otra cámara.")]
        public GameObject camaraPrincipal;

        [Header("Líneas")]
        public List<LineaDialogo> lineas = new List<LineaDialogo>();

        [Header("Inicio y fin")]
        public bool iniciarAlComenzar = false;
        public UnityEvent alTerminar;

        private GameObject camaraActiva;
        private Vector3 posicionOriginalCamara;
        private float paneoActual;

        public GameObject CamaraActiva => camaraActiva;

        private void Start()
        {
            camaraActiva = camaraPrincipal;
            if (iniciarAlComenzar) Iniciar();
        }

        private void Update()
        {
            if (camaraActiva != null && paneoActual != 0f)
                camaraActiva.transform.Translate(Vector3.right * paneoActual * Time.deltaTime, Space.Self);
        }

        public void Iniciar()
        {
            if (GestorDialogos.Instancia == null)
            {
                Debug.LogError("Conversacion: no hay un GestorDialogos en la escena.");
                return;
            }
            GestorDialogos.Instancia.Reproducir(this);
        }

        public string Formatear(string texto) =>
            string.IsNullOrEmpty(texto) ? "" : texto.Replace("{nombre}", Progreso.NombreJugador);

        /// <summary>Devuelve el índice de la línea con esa etiqueta, -1 si no existe.</summary>
        public int BuscarEtiqueta(string etiqueta)
        {
            for (int i = 0; i < lineas.Count; i++)
                if (lineas[i].etiqueta == etiqueta) return i;
            Debug.LogWarning($"Conversacion '{name}': no existe la etiqueta '{etiqueta}'.");
            return -1;
        }

        public void ActivarCamara(GameObject nueva, float paneo)
        {
            // Devolver la cámara anterior a su sitio si se estaba moviendo
            if (camaraActiva != null && paneoActual != 0f)
                camaraActiva.transform.position = posicionOriginalCamara;

            if (camaraPrincipal != null) camaraPrincipal.SetActive(false);
            foreach (var l in lineas)
                if (l.camara != null) l.camara.SetActive(false);

            camaraActiva = nueva;
            paneoActual = paneo;
            if (nueva != null)
            {
                nueva.SetActive(true);
                posicionOriginalCamara = nueva.transform.position;
            }
        }
    }
}
