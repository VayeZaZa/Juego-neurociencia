using System.Collections;
using System.Collections.Generic;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2: mapa que sale entre sala y sala. Las cabecitas del jugador y del guía van solas de la parada
/// anterior a la siguiente, el camino se va encendiendo y la parada se ilumina al llegar.
/// Lo llama DialogoCap2.CambiarEscena(…, viaje) con la pantalla en negro.
/// Las paradas se pueden mover en la escena: el camino se dibuja solo entre ellas.
/// </summary>
public class Cap2Mapa : MonoBehaviour
{
    [System.Serializable]
    public class Parada
    {
        public string nombre;
        public RectTransform lugar;
        public Image foto;
        public TMP_Text letrero;
    }

    [Tooltip("En orden: la última vuelve a la primera (el palacio)")]
    public Parada[] paradas = new Parada[0];
    public CanvasGroup grupo;
    public RectTransform camino;
    public Image punto;
    public TMP_Text textoVamos;
    public TMP_Text textoDestino;

    [Header("Cabecitas")]
    public RectTransform jugador;
    public RectTransform guia;
    public Sprite caraHombre;
    public Sprite caraMujer;
    [Tooltip("Dónde van respecto a la parada: separación y altura")]
    public Vector2 lugarCabezas = new Vector2(23f, 46f);

    [Header("Efecto al llegar")]
    public Image halo;
    public Image aro;
    public Image chispa;
    public int cuantasChispas = 12;

    [Header("Tiempos y textos")]
    [Tooltip("Segundos quietos antes de empezar a caminar")]
    public float esperaAntesDeSalir = 0.4f;
    public float duracionViaje = 2.2f;
    [Tooltip("Segundos que se quedan en la parada antes de pasar a la sala")]
    public float esperaAlLlegar = 1.5f;
    [Tooltip("Cuánto tarda el mapa en desvanecerse al final")]
    public float desvanecer = 0.8f;
    [Tooltip("Respiro en negro entre el mapa y la sala, para que no pase de golpe")]
    public float pausaEnNegro = 0.6f;
    public string textoIda = "Siguiente parada";
    public string textoVuelta = "De vuelta a";
    [Tooltip("Qué tan alto pasa el camino de regreso al palacio")]
    public float alturaRegreso = 150f;
    public Color puntoApagado = new Color(0.62f, 0.76f, 1f, 0.35f);
    public Color puntoEncendido = new Color(1f, 0.87f, 0.55f, 1f);
    public Color paradaApagada = new Color(0.36f, 0.42f, 0.62f, 1f);

    class Huella { public Image imagen; public int tramo; public float t; }
    readonly List<Huella> huellas = new List<Huella>();
    readonly List<Image> chispas = new List<Image>();
    bool listo;

    void Preparar()
    {
        if (listo) return;
        listo = true;
        for (int i = 0; i < paradas.Length; i++)
        {
            if (paradas[i].letrero != null) paradas[i].letrero.text = paradas[i].nombre;
            // puntos a la misma distancia, sin meterse debajo de las paradas
            Vector2 a = Lugar(i), b = Lugar(i + 1);
            float ra = paradas[i].lugar.rect.width * 0.5f + 5f, rb = paradas[(i + 1) % paradas.Length].lugar.rect.width * 0.5f + 5f;
            Vector2 antes = a;
            float llevo = 0f;
            for (int k = 1; k <= 200; k++)
            {
                float t = k / 200f;
                Vector2 p = Curva(i, t);
                llevo += Vector2.Distance(antes, p);
                antes = p;
                if (llevo < 12f) continue;
                llevo = 0f;
                if (Vector2.Distance(p, a) < ra || Vector2.Distance(p, b) < rb) continue;
                var im = Instantiate(punto, camino);
                im.gameObject.SetActive(true);
                im.rectTransform.anchoredPosition = p;
                huellas.Add(new Huella { imagen = im, tramo = i, t = t });
            }
        }
        punto.gameObject.SetActive(false);
        for (int i = 0; i < cuantasChispas; i++) chispas.Add(Instantiate(chispa, chispa.transform.parent));
        chispa.gameObject.SetActive(false);
    }

    Vector2 Lugar(int i) => paradas[i % paradas.Length].lugar.anchoredPosition;

    Vector2 Curva(int tramo, float t)
    {
        Vector2 a = Lugar(tramo), b = Lugar(tramo + 1);
        float s = 1f - t;
        if (tramo == paradas.Length - 1)
        {
            // el regreso al palacio: un arco por el cielo
            Vector2 c = (a + b) * 0.5f + Vector2.up * alturaRegreso;
            return s * s * a + 2f * s * t * c + t * t * b;
        }
        // de izquierda a derecha, bajando en un escaloncito suave
        return new Vector2(Mathf.Lerp(a.x, b.x, t), Mathf.Lerp(a.y, b.y, t * t * (3f - 2f * t)));
    }

    /// <summary>Va de la parada (viaje − 1) a la parada «viaje». Con 5 paradas, el viaje 5 vuelve al palacio.</summary>
    public IEnumerator Viajar(int viaje)
    {
        if (viaje < 1 || viaje > paradas.Length) yield break;
        gameObject.SetActive(true);
        Preparar();
        int tramo = viaje - 1, destino = viaje % paradas.Length;
        bool vuelve = destino == 0;

        Mostrar(viaje);
        textoVamos.text = vuelve ? textoVuelta : textoIda;
        textoDestino.text = paradas[destino].nombre;
        var caraJugador = jugador.GetComponent<Image>();
        if (caraJugador != null) caraJugador.sprite = Progreso.Avatar == 2 ? caraMujer : caraHombre;
        Cabezas(tramo, 0f, 0f);

        StartCoroutine(DialogoCap2.PopSuave(textoDestino.transform, 0.8f));
        yield return DialogoCap2.Fundir(grupo, 0f, 1f, 0.5f);
        yield return new WaitForSeconds(esperaAntesDeSalir);

        // ---------------- van saltando por el camino
        SonidosCap3.Whoosh();
        Image foto = paradas[destino].foto;
        float x = 0f;
        while (x < duracionViaje)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / duracionViaje), t = Mathf.SmoothStep(0f, 1f, k);
            Cabezas(tramo, t, Mathf.Sin(k * Mathf.PI));
            foreach (var h in huellas)
            {
                if (h.tramo != tramo) continue;
                float e = Mathf.Clamp01((t - h.t) * 14f);
                h.imagen.color = Color.Lerp(puntoApagado, puntoEncendido, e);
                h.imagen.transform.localScale = Vector3.one * (1f + 0.7f * Mathf.Sin(e * Mathf.PI) + 0.15f * e);
            }
            if (!vuelve) foto.color = Color.Lerp(paradaApagada, Color.white, Mathf.InverseLerp(0.82f, 1f, k));
            yield return null;
        }

        // ---------------- llegaron: la parada se ilumina
        SonidosCap3.Campanita();
        paradas[destino].letrero.alpha = 1f;
        halo.rectTransform.anchoredPosition = aro.rectTransform.anchoredPosition = Lugar(destino);
        halo.gameObject.SetActive(true);
        aro.gameObject.SetActive(true);
        foreach (var c in chispas) c.gameObject.SetActive(true);
        x = 0f;
        while (x < esperaAlLlegar)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / 0.9f), sale = 1f - (1f - k) * (1f - k) * (1f - k);
            paradas[destino].lugar.localScale = Vector3.one * (1f + 0.1f * sale + 0.1f * Mathf.Sin(k * Mathf.PI));
            halo.color = new Color(1f, 0.9f, 0.62f, 0.75f * sale * (1f - 0.18f * Mathf.Sin(Mathf.Max(0f, x - 0.9f) * 2.5f)));
            aro.transform.localScale = Vector3.one * Mathf.Lerp(0.95f, 1.75f, sale);
            aro.color = new Color(1f, 0.94f, 0.75f, 0.9f * (1f - k));
            for (int i = 0; i < chispas.Count; i++)
            {
                float ang = (i + 0.5f) * Mathf.PI * 2f / chispas.Count, lejos = i % 2 == 0 ? 1f : 0.78f;
                chispas[i].rectTransform.anchoredPosition = Lugar(destino) + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * Mathf.Lerp(40f, 94f * lejos, sale);
                chispas[i].transform.localScale = Vector3.one * Mathf.Sin(k * Mathf.PI) * lejos;
                chispas[i].transform.localRotation = Quaternion.Euler(0f, 0f, 90f * sale);
            }
            // un saltito de alegría
            Cabezas(tramo, 1f, 0f, 9f * Mathf.Abs(Mathf.Sin(k * Mathf.PI * 2f)) * (1f - k));
            yield return null;
        }
        yield return DialogoCap2.Fundir(grupo, 1f, 0f, desvanecer);
        yield return new WaitForSeconds(pausaEnNegro);
        gameObject.SetActive(false);
    }

    /// Deja el mapa como está justo antes del viaje: lo visitado encendido y lo que falta apagado.
    void Mostrar(int viaje)
    {
        for (int i = 0; i < paradas.Length; i++)
        {
            bool visitada = i < viaje;
            paradas[i].foto.color = visitada ? Color.white : paradaApagada;
            paradas[i].lugar.localScale = Vector3.one;
            if (paradas[i].letrero != null) paradas[i].letrero.alpha = visitada ? 1f : 0.6f;
        }
        foreach (var h in huellas)
        {
            h.imagen.gameObject.SetActive(h.tramo < paradas.Length - 1 || viaje == paradas.Length);   // el regreso solo se ve al final
            h.imagen.color = h.tramo < viaje - 1 ? puntoEncendido : puntoApagado;
            h.imagen.transform.localScale = Vector3.one;
        }
        halo.gameObject.SetActive(false);
        aro.gameObject.SetActive(false);
        foreach (var c in chispas) c.gameObject.SetActive(false);
    }

    /// andando: 0 quietos, 1 a toda marcha (saltitos alternados y un leve vaivén).
    void Cabezas(int tramo, float t, float andando, float salto = 0f)
    {
        Vector2 p = Curva(tramo, t);
        float paso = Time.time * 9f;
        // en el camino van pegados a los puntos; en la parada, asomados arriba
        float alto = Mathf.Lerp(lugarCabezas.y, 24f, Mathf.Clamp01(andando * 1.6f));
        jugador.anchoredPosition = p + new Vector2(-lugarCabezas.x, alto + salto + Mathf.Abs(Mathf.Sin(paso)) * 9f * andando);
        guia.anchoredPosition = p + new Vector2(lugarCabezas.x, alto + salto + Mathf.Abs(Mathf.Cos(paso)) * 9f * andando);
        jugador.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(paso) * 6f * andando);
        guia.localRotation = Quaternion.Euler(0f, 0f, Mathf.Cos(paso) * 6f * andando);
    }

#if UNITY_EDITOR
    /// Para ver un momento del mapa sin dar Play (lo usan las pruebas).
    public void VerMomento(int viaje, float t, bool mujer)
    {
        Preparar();
        Mostrar(viaje);
        int destino = viaje % paradas.Length;
        textoVamos.text = destino == 0 ? textoVuelta : textoIda;
        textoDestino.text = paradas[destino].nombre;
        jugador.GetComponent<Image>().sprite = mujer ? caraMujer : caraHombre;
        foreach (var h in huellas) if (h.tramo == viaje - 1 && h.t < t) h.imagen.color = puntoEncendido;
        Cabezas(viaje - 1, t, t >= 1f ? 0f : Mathf.Sin(t * Mathf.PI));
        if (t < 1f) return;
        paradas[destino].foto.color = Color.white;
        paradas[destino].letrero.alpha = 1f;
        paradas[destino].lugar.localScale = Vector3.one * 1.1f;
        halo.gameObject.SetActive(true);
        halo.rectTransform.anchoredPosition = Lugar(destino);
        halo.color = new Color(1f, 0.9f, 0.62f, 0.75f);
        for (int i = 0; i < chispas.Count; i++)
        {
            float ang = (i + 0.5f) * Mathf.PI * 2f / chispas.Count;
            chispas[i].gameObject.SetActive(true);
            chispas[i].rectTransform.anchoredPosition = Lugar(destino) + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * (i % 2 == 0 ? 80f : 64f);
        }
    }
#endif
}
