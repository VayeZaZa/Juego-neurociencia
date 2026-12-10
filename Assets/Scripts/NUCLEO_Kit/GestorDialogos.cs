using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Nucleo
{
    [Serializable]
    public class OpcionUI
    {
        public Button boton;
        [Tooltip("Opcional: texto del botón (se llena con el texto de la opción).")]
        public TMP_Text texto;
        public GameObject check;
    }

    /// <summary>
    /// Muestra cualquier Conversacion: efecto de escritura, animación del guía,
    /// cámaras, preguntas con check y saltos. Pon UNO por escena con tu UI de diálogo.
    /// </summary>
    public class GestorDialogos : MonoBehaviour
    {
        public static GestorDialogos Instancia { get; private set; }

        [Header("Panel de diálogo")]
        [SerializeField] private GameObject panelDialogo;
        [SerializeField] private TMP_Text textoDialogo;
        [SerializeField] private Button botonContinuar;

        [Header("Panel de respuestas")]
        [SerializeField] private GameObject panelRespuestas;
        [SerializeField] private List<OpcionUI> opciones = new List<OpcionUI>();
        [SerializeField] private Button botonConfirmar;
        [SerializeField] private bool ocultarDialogoAlPreguntar = true;

        [Header("Escritura")]
        [SerializeField] private float velocidadEscritura = 0.04f;

        public bool Ocupado => actual != null;

        private Conversacion actual;
        private int indice;
        private bool escribiendo;
        private bool esperandoRespuesta;
        private bool enTransicion;
        private int opcionElegida = -1;
        private float ultimoAvance;
        private Coroutine corEscritura;
        private Coroutine corPop;

        private void Awake()
        {
            if (Instancia != null && Instancia != this) { Destroy(gameObject); return; }
            Instancia = this;

            if (panelDialogo != null) panelDialogo.SetActive(false);
            if (panelRespuestas != null) panelRespuestas.SetActive(false);

            if (botonContinuar != null) botonContinuar.onClick.AddListener(Continuar);
            if (botonConfirmar != null) botonConfirmar.onClick.AddListener(Confirmar);
            for (int i = 0; i < opciones.Count; i++)
            {
                int n = i; // copia para el botón
                if (opciones[i].boton != null) opciones[i].boton.onClick.AddListener(() => Seleccionar(n));
            }
        }

        // ---------- Flujo ----------

        public void Reproducir(Conversacion conversacion)
        {
            if (Ocupado)
            {
                Debug.LogWarning($"GestorDialogos: ya hay una conversación activa ({actual.name}).");
                return;
            }
            actual = conversacion;
            StartCoroutine(IrALinea(0));
        }

        /// <summary>Lo llama el botón Continuar. Si el texto se está escribiendo, lo completa.</summary>
        public void Continuar()
        {
            if (actual == null || enTransicion || esperandoRespuesta) return;
            if (Time.unscaledTime - ultimoAvance < 0.15f) return;
            ultimoAvance = Time.unscaledTime;

            if (escribiendo) { CompletarTexto(); return; }

            LineaDialogo linea = actual.lineas[indice];
            if (linea.esPregunta && linea.opciones.Count > 0) { MostrarPregunta(linea); return; }

            Avanzar(linea.irA);
        }

        private void Avanzar(string irA)
        {
            int siguiente = indice + 1;
            if (!string.IsNullOrEmpty(irA))
            {
                if (irA == "FIN") { Terminar(); return; }
                int destino = actual.BuscarEtiqueta(irA);
                if (destino >= 0) siguiente = destino;
            }
            StartCoroutine(IrALinea(siguiente));
        }

        private IEnumerator IrALinea(int i)
        {
            if (i >= actual.lineas.Count) { Terminar(); yield break; }

            indice = i;
            LineaDialogo linea = actual.lineas[i];

            if (linea.camara != null && linea.camara != actual.CamaraActiva)
            {
                enTransicion = true;
                if (linea.conFundido && Fundido.Instancia != null)
                    yield return Fundido.Instancia.Transicion(() => actual.ActivarCamara(linea.camara, linea.paneoLateral));
                else
                    actual.ActivarCamara(linea.camara, linea.paneoLateral);
                enTransicion = false;
            }

            if (panelRespuestas != null) panelRespuestas.SetActive(false);
            if (panelDialogo != null) panelDialogo.SetActive(true);
            if (botonContinuar != null) botonContinuar.gameObject.SetActive(true);

            linea.alMostrar?.Invoke();
            corEscritura = StartCoroutine(Escribir(linea));
        }

        private void Terminar()
        {
            StopAllCoroutines();
            escribiendo = false;
            esperandoRespuesta = false;
            enTransicion = false;
            Hablando(false);
            if (panelDialogo != null) panelDialogo.SetActive(false);
            if (panelRespuestas != null) panelRespuestas.SetActive(false);

            Conversacion terminada = actual;
            actual = null;
            terminada.alTerminar?.Invoke();
        }

        // ---------- Escritura ----------

        private IEnumerator Escribir(LineaDialogo linea)
        {
            escribiendo = true;
            string texto = actual.Formatear(linea.texto);

            textoDialogo.text = texto;
            textoDialogo.maxVisibleCharacters = 0;

            if (actual.guia != null && !string.IsNullOrEmpty(linea.animacion))
            {
                actual.guia.Play(linea.animacion);
                yield return new WaitForSeconds(linea.esperaAnimacion);
            }
            Hablando(true);

            textoDialogo.ForceMeshUpdate();
            int total = textoDialogo.textInfo.characterCount;
            var espera = new WaitForSeconds(Mathf.Max(0.01f, velocidadEscritura));
            for (int c = 1; c <= total; c++)
            {
                textoDialogo.maxVisibleCharacters = c;
                yield return espera;
            }

            CompletarTexto();
        }

        private void CompletarTexto()
        {
            if (corEscritura != null) StopCoroutine(corEscritura);
            corEscritura = null;
            textoDialogo.maxVisibleCharacters = 99999;
            escribiendo = false;
            Hablando(false);
        }

        private void Hablando(bool valor)
        {
            if (actual == null || actual.guia == null || string.IsNullOrEmpty(actual.parametroHablando)) return;
            foreach (var p in actual.guia.parameters)
                if (p.name == actual.parametroHablando && p.type == AnimatorControllerParameterType.Bool)
                {
                    actual.guia.SetBool(actual.parametroHablando, valor);
                    return;
                }
        }

        // ---------- Preguntas ----------

        private void MostrarPregunta(LineaDialogo linea)
        {
            esperandoRespuesta = true;
            opcionElegida = -1;

            if (ocultarDialogoAlPreguntar && panelDialogo != null) panelDialogo.SetActive(false);
            if (botonContinuar != null) botonContinuar.gameObject.SetActive(false);
            if (panelRespuestas != null) panelRespuestas.SetActive(true);
            if (botonConfirmar != null) botonConfirmar.gameObject.SetActive(false);

            if (linea.opciones.Count > opciones.Count)
                Debug.LogWarning($"GestorDialogos: la pregunta tiene {linea.opciones.Count} opciones pero la UI solo tiene {opciones.Count} botones.");

            for (int i = 0; i < opciones.Count; i++)
            {
                bool usada = i < linea.opciones.Count;
                if (opciones[i].boton != null) opciones[i].boton.gameObject.SetActive(usada);
                if (usada && opciones[i].texto != null && !string.IsNullOrEmpty(linea.opciones[i].texto))
                    opciones[i].texto.text = actual.Formatear(linea.opciones[i].texto);
                ApagarCheck(i);
            }
        }

        public void Seleccionar(int i)
        {
            if (!esperandoRespuesta) return;
            opcionElegida = i;

            for (int j = 0; j < opciones.Count; j++) if (j != i) ApagarCheck(j);
            if (corPop != null) StopCoroutine(corPop);
            if (opciones[i].check != null) corPop = StartCoroutine(Pop(opciones[i].check.transform));

            if (botonConfirmar != null) botonConfirmar.gameObject.SetActive(true);
        }

        public void Confirmar()
        {
            if (!esperandoRespuesta || opcionElegida < 0) return;
            esperandoRespuesta = false;
            ultimoAvance = Time.unscaledTime;

            LineaDialogo linea = actual.lineas[indice];
            int numero = opcionElegida + 1;

            if (!string.IsNullOrEmpty(linea.claveGuardado)) Progreso.GuardarNumero(linea.claveGuardado, numero);
            linea.alResponder?.Invoke(numero);

            if (actual == null) return; // por si el evento terminó la conversación
            string irA = opcionElegida < linea.opciones.Count ? linea.opciones[opcionElegida].irA : null;
            Avanzar(string.IsNullOrEmpty(irA) ? linea.irA : irA);
        }

        private void ApagarCheck(int i)
        {
            GameObject check = opciones[i].check;
            if (check == null) return;
            check.SetActive(false);
            check.transform.localScale = Vector3.one;
        }

        private IEnumerator Pop(Transform t)
        {
            t.gameObject.SetActive(true);
            const float duracion = 0.22f;
            for (float tiempo = 0f; tiempo < duracion; tiempo += Time.unscaledDeltaTime)
            {
                float p = tiempo / duracion;
                float escala = p < 0.65f ? Mathf.Lerp(0f, 1.15f, p / 0.65f) : Mathf.Lerp(1.15f, 1f, (p - 0.65f) / 0.35f);
                t.localScale = Vector3.one * escala;
                yield return null;
            }
            t.localScale = Vector3.one;
        }
    }
}
