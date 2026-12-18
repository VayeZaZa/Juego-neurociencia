using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Nucleo
{
    /// <summary>
    /// Ritmo de los diálogos, «como una película»: la frase termina, hay una pausa y sigue sola.
    /// El botón Continuar solo sale cuando se pide con PedirBoton (explicaciones de verdad complejas).
    /// Los letreros que cierran una actividad también siguen solos (PausaLetrero). Las preguntas pasan solas a sus opciones. Tocar el texto adelanta la frase.
    /// El botón se puede tocar también en el cuadro de diálogo o cerquita; si pasan unos segundos, una manito lo señala.
    /// Con VozGuia.ModoAutomatico = false vuelve el modo de antes: Continuar en todas las frases.
    /// </summary>
    public class RitmoDialogo : MonoBehaviour
    {
        /// <summary>Segundos entre el final de una frase y la siguiente.</summary>
        public const float Pausa = 1f;
        /// <summary>Segundos sin tocar el botón para que salga la manito que lo señala.</summary>
        public const float EsperaManito = 6f;

        static RitmoDialogo instancia;
        static string frasePedida;      // lo que se pidió para una frase que todavía no empieza
        static string fraseActual;
        static float inicio;
        static bool conVoz;
        static RectTransform cuadro;

        static Button latiendo;
        static float desdeCuando;
        static readonly Dictionary<Button, Vector2> lugar = new Dictionary<Button, Vector2>();

        public static bool Automatico => VozGuia.ModoAutomatico;
        /// <summary>La frase actual espera a que se pulse el botón.</summary>
        public static bool ConBoton { get; private set; }
        /// <summary>Se tocó el texto para adelantar la frase actual.</summary>
        public static bool Saltado { get; private set; }

        /// <summary>Se llama ANTES de decir la frase: al terminarla saldrá el botón Continuar.</summary>
        public static void PedirBoton(string frase)
        {
            frasePedida = frase;
        }

        /// <summary>Lo llaman los diálogos al empezar cada frase.</summary>
        public static void Empezar(string frase, bool tieneVoz, TMP_Text texto)
        {
            Asegurar();
            bool pedida = !string.IsNullOrEmpty(frasePedida) && frasePedida == frase;
            ConBoton = !Automatico || pedida;
            frasePedida = null;
            fraseActual = frase;
            conVoz = tieneVoz;
            inicio = Time.time;
            Saltado = false;
            cuadro = texto != null ? texto.rectTransform : null;
        }

        /// <summary>Espera a que termine la voz (o el tiempo de leer con calma, si no tiene) y la pausa.</summary>
        public static IEnumerator Esperar()
        {
            float leer = conVoz ? 0f : 1.2f + (fraseActual ?? "").Length * 0.065f;
            while (!Saltado && ((conVoz && VozGuia.Hablando) || Time.time - inicio < leer)) yield return null;
            float x = 0f, pausa = ConBoton ? 0.2f : Pausa;
            while (!Saltado && x < pausa) { x += Time.deltaTime; yield return null; }
        }

        void Update()
        {
            var puntero = Pointer.current;
            if (puntero == null || !puntero.press.wasPressedThisFrame) return;
            Vector2 pos = puntero.position.ReadValue();
            if (latiendo != null && latiendo.gameObject.activeInHierarchy)
            {
                // el botón ya está esperando: vale tocar el cuadro de diálogo o cerca del botón (encima, se encarga el propio botón)
                var b = latiendo;
                var zona = (RectTransform)b.transform;
                if (Time.time - desdeCuando < 0.7f || !b.interactable || Toca(zona, pos, 0f)) return;
                if (Toca(zona, pos, 0.8f) || Toca(cuadro, pos, 0f)) { Quieto(b); b.onClick.Invoke(); }
                return;
            }
            if (Automatico && !Saltado && Toca(cuadro, pos, 0f)) Saltado = true;
        }

        /// margen: cuánto se agranda la zona alrededor (en altos del recuadro).
        static bool Toca(RectTransform r, Vector2 pos, float margen)
        {
            if (r == null || !r.gameObject.activeInHierarchy) return false;
            var lienzo = r.GetComponentInParent<Canvas>();
            if (lienzo == null) return false;
            lienzo = lienzo.rootCanvas;
            Camera cam = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(r, pos, cam, out local)) return false;
            Rect z = r.rect;
            float m = z.height * margen;
            return local.x > z.xMin - m && local.x < z.xMax + m && local.y > z.yMin - m && local.y < z.yMax + m;
        }

        // ---------------------------------------------------------------- el botón llama la atención

        /// <summary>El botón entra deslizándose y se mueve suave hasta que lo pulsen.</summary>
        public static void Llamar(Button boton)
        {
            if (boton == null) return;
            Asegurar().StartCoroutine(Latir(boton));
        }

        /// <summary>Deja el botón quieto en su lugar (antes de su pop al pulsarlo).</summary>
        public static void Quieto(Button boton)
        {
            if (latiendo == boton) latiendo = null;
            Acomodar(boton);
        }

        static void Acomodar(Button boton)
        {
            if (boton == null || !lugar.ContainsKey(boton)) return;
            ((RectTransform)boton.transform).anchoredPosition = lugar[boton];
            boton.transform.localScale = Vector3.one;
        }

        static IEnumerator Latir(Button boton)
        {
            var rt = (RectTransform)boton.transform;
            if (!lugar.ContainsKey(boton)) lugar[boton] = rt.anchoredPosition;
            Vector2 p = lugar[boton];
            latiendo = boton;
            desdeCuando = Time.time;
            RectTransform manito = null;
            Image dibujo = null;
            float x = 0f;
            while (latiendo == boton && boton != null && boton.gameObject.activeInHierarchy)
            {
                x += Time.deltaTime;
                float entra = 1f - Mathf.Pow(1f - Mathf.Clamp01(x / 0.6f), 3f);
                float vaiven = Mathf.Clamp01((x - 0.6f) / 0.5f) * (0.5f - 0.5f * Mathf.Cos((x - 0.6f) * 3.6f));
                rt.anchoredPosition = p + Vector2.right * (-38f * (1f - entra) + 8f * vaiven);
                rt.localScale = Vector3.one * (1f + 0.08f * vaiven);
                if (x > EsperaManito)
                {
                    if (manito == null) { manito = CrearManito(rt); dibujo = manito.GetComponent<Image>(); }
                    float m = x - EsperaManito, toque = 0.5f + 0.5f * Mathf.Cos(m * 3.6f);
                    manito.anchoredPosition = new Vector2(rt.rect.height * 0.16f * toque, 0f);
                    dibujo.color = new Color(1f, 1f, 1f, Mathf.Clamp01(m / 0.6f));
                }
                yield return null;
            }
            if (manito != null) Destroy(manito.gameObject);
            if (latiendo == boton) { latiendo = null; Acomodar(boton); }
        }

        /// La manito sale por la derecha (no tapa ningún texto) y señala el botón con un toquecito.
        static RectTransform CrearManito(RectTransform boton)
        {
            var go = new GameObject("Manito", typeof(RectTransform), typeof(Image));
            var r = (RectTransform)go.transform;
            r.SetParent(boton, false);
            r.anchorMin = r.anchorMax = new Vector2(0.9f, 0.4f);
            r.pivot = new Vector2(0.4f, 0f);
            r.localRotation = Quaternion.Euler(0f, 0f, -105f);
            float alto = boton.rect.height * 0.95f;
            r.sizeDelta = new Vector2(alto * 0.734f, alto);
            var i = go.GetComponent<Image>();
            i.sprite = Resources.Load<Sprite>("Manito_Senala");
            i.raycastTarget = false;
            i.color = new Color(1f, 1f, 1f, 0f);
            return r;
        }

        /// <summary>Un respiro después de leer el letrero que cierra una actividad; sigue solo. Tocar la pantalla lo adelanta.</summary>
        public static IEnumerator PausaLetrero(float segundos = 2.5f)
        {
            for (float x = 0f; x < segundos; x += Time.deltaTime)
            {
                var puntero = Pointer.current;
                if (x > 0.5f && puntero != null && puntero.press.wasPressedThisFrame) yield break;
                yield return null;
            }
        }

        static RitmoDialogo Asegurar()
        {
            if (instancia != null) return instancia;
            lugar.Clear();
            var go = new GameObject("Ritmo de los diálogos");
            DontDestroyOnLoad(go);
            return instancia = go.AddComponent<RitmoDialogo>();
        }
    }
}
