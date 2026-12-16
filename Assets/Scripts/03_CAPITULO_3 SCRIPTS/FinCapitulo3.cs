using System.Collections;
using System.Collections.Generic;
using Nucleo;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Pantalla final del Capítulo 3. Sobre el fundido negro aparecen, uno tras otro:
/// «CAPÍTULO 3 FINALIZADO», tres estrellitas, los 4 logros (uno por tramo)
/// y el botón «Guardar y volver», que guarda el progreso y vuelve al menú.
/// Se conecta al «Al Terminar» del Tramo 4. El Capítulo 2 usa la misma pantalla con capitulo = 2.
/// </summary>
public class FinCapitulo3 : MonoBehaviour
{
    [Tooltip("Capítulo que se marca como completado al guardar")]
    public int capitulo = 3;

    [Header("Pantalla")]
    [Tooltip("Raíz de la pantalla final: fondo negro y todo lo demás")]
    public CanvasGroup pantalla;
    public CanvasGroup titulo;
    public RectTransform[] estrellas;
    [Tooltip("Los 4 logros, en el orden de los tramos")]
    public CanvasGroup[] logros;
    public Button botonGuardar;
    public Sprite spriteBotonPulsado;

    [Header("Ritmo (todo con calma, una cosa a la vez)")]
    [Tooltip("Cuánto tarda en aparecer el fondo sobre la escena")]
    public float duracionFondo = 1.5f;
    public float esperaInicial = 0.4f;
    public float duracionTitulo = 0.8f;
    public float duracionEstrella = 0.5f;
    public float pausaEntreEstrellas = 0.35f;
    public float duracionLogro = 0.5f;
    [Tooltip("Pausa entre un logro y el siguiente (después de que termina de aparecer)")]
    public float pausaEntreLogros = 0.4f;
    public float duracionBoton = 0.6f;

    [Header("Volver al menú")]
    public string escenaMenu = "00_MenuJuego";
    [Tooltip("Música del menú (si hay MusicManager, cambia a esta)")]
    public AudioClip musicaMenu;
    [Tooltip("Sonido de logro: suena con cada estrella y cada logro")]
    public AudioClip sonidoLogro;
    [Range(0f, 1f)] public float volumenLogro = 0.7f;
    [Tooltip("Cuánto tarda el fundido a blanco antes de cargar el menú")]
    public float duracionBlanco = 1.2f;

    [Header("Pruebas")]
    [Tooltip("Muestra la pantalla final al dar Play, sin jugar el capítulo")]
    public bool probarDirecto = false;

    bool mostrando, saliendo;

    void Awake()
    {
        if (pantalla != null) { pantalla.alpha = 0f; pantalla.blocksRaycasts = false; pantalla.gameObject.SetActive(false); }
        if (botonGuardar != null) botonGuardar.onClick.AddListener(GuardarYVolver);
    }

    void Start()
    {
#if UNITY_EDITOR
        if (probarDirecto) Mostrar();
#endif
    }

    /// <summary>Lo llama el «Al Terminar» del Tramo 4, con la celebración todavía en marcha detrás.</summary>
    public void Mostrar()
    {
        if (mostrando || pantalla == null) return;
        mostrando = true;
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        // todo listo y escondido antes de que se vea
        pantalla.gameObject.SetActive(true);
        transform.SetAsLastSibling();   // por encima de toda la UI y del fundido del tramo
        if (titulo != null) titulo.alpha = 0f;
        foreach (var e in estrellas) if (e != null) e.localScale = Vector3.zero;
        foreach (var l in logros) if (l != null) l.alpha = 0f;
        CanvasGroup grupoBoton = botonGuardar != null ? Grupo(botonGuardar.gameObject) : null;
        if (grupoBoton != null) { grupoBoton.alpha = 0f; grupoBoton.interactable = false; grupoBoton.blocksRaycasts = false; }

        // el fondo (semitransparente) entra despacio sobre la escena, que sigue moviéndose detrás
        pantalla.blocksRaycasts = true;
        yield return Fundir(pantalla, 0f, 1f, duracionFondo);
        yield return new WaitForSeconds(esperaInicial);

        // título que sube un poquito mientras aparece
        if (titulo != null) yield return SubirYAparecer(titulo, duracionTitulo);
        yield return new WaitForSeconds(0.4f);

        // primero las estrellitas, una por una con su pop
        foreach (var e in estrellas)
        {
            if (e == null) continue;
            CinematicaDescensoCap3.Sonido(sonidoLogro, volumenLogro);
            StartCoroutine(Rebote(e, duracionEstrella));
            yield return new WaitForSeconds(pausaEntreEstrellas);
        }
        yield return new WaitForSeconds(0.65f);

        // después los logros, de a uno: cada uno termina de aparecer antes del siguiente
        foreach (var l in logros)
        {
            if (l == null) continue;
            CinematicaDescensoCap3.Sonido(sonidoLogro, volumenLogro);
            yield return SubirYAparecer(l, duracionLogro);
            yield return new WaitForSeconds(pausaEntreLogros);
        }
        yield return new WaitForSeconds(0.4f);

        // al final, el botón para guardar y volver al menú
        if (grupoBoton != null)
        {
            yield return Fundir(grupoBoton, 0f, 1f, duracionBoton);
            grupoBoton.interactable = true;
            grupoBoton.blocksRaycasts = true;
            StartCoroutine(Latido(botonGuardar.transform));
        }
    }

    public void GuardarYVolver()
    {
        if (saliendo) return;
        saliendo = true;
        Progreso.CompletarCapitulo(capitulo);
        PlayerPrefs.Save();
        StartCoroutine(Salir());
    }

    IEnumerator Salir()
    {
        if (botonGuardar != null)
        {
            var img = botonGuardar.GetComponent<Image>();
            if (img != null && spriteBotonPulsado != null) img.sprite = spriteBotonPulsado;
            yield return CinematicaDescensoCap3.PopBoton((RectTransform)botonGuardar.transform, 0.3f);
            yield return new WaitForSeconds(0.4f);
        }
        if (MusicManager.Instance != null && musicaMenu != null) MusicManager.Instance.CambiarMusica(musicaMenu);

        // el contenido se apaga suavemente antes de cambiar de escena
        var contenido = new List<CanvasGroup>(logros);
        if (titulo != null) contenido.Add(titulo);
        if (botonGuardar != null) contenido.Add(Grupo(botonGuardar.gameObject));
        foreach (var e in estrellas) if (e != null) contenido.Add(Grupo(e.gameObject));
        foreach (var g in contenido) if (g != null) StartCoroutine(Fundir(g, g.alpha, 0f, 0.6f));
        yield return new WaitForSeconds(0.3f);
        // todo se funde a blanco, igual que la entrada del menú
        var blanco = new GameObject("Fundido Blanco", typeof(RectTransform), typeof(Image));
        var rb = (RectTransform)blanco.transform;
        rb.SetParent(pantalla.transform, false);
        rb.SetAsLastSibling();
        rb.anchorMin = Vector2.zero; rb.anchorMax = Vector2.one; rb.offsetMin = rb.offsetMax = Vector2.zero;
        var imgBlanco = blanco.GetComponent<Image>();
        imgBlanco.color = new Color(1f, 1f, 1f, 0f);
        float x = 0f;
        while (x < duracionBlanco)
        {
            x += Time.deltaTime;
            imgBlanco.color = new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, x / duracionBlanco));
            yield return null;
        }
        imgBlanco.color = Color.white;
        yield return new WaitForSeconds(0.2f);
        SceneManager.LoadScene(escenaMenu);
    }

    // ---------------------------------------------------------------- animaciones

    static CanvasGroup Grupo(GameObject go)
    {
        var g = go.GetComponent<CanvasGroup>();
        return g != null ? g : go.AddComponent<CanvasGroup>();
    }

    static IEnumerator Fundir(CanvasGroup g, float desde, float hasta, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            g.alpha = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
        g.alpha = hasta;
    }

    static IEnumerator SubirYAparecer(CanvasGroup g, float duracion)
    {
        var rt = (RectTransform)g.transform;
        Vector2 final = rt.anchoredPosition;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / duracion);
            g.alpha = k;
            rt.anchoredPosition = final + Vector2.down * 12f * (1f - k);
            yield return null;
        }
        g.alpha = 1f;
        rt.anchoredPosition = final;
    }

    static IEnumerator Rebote(Transform t, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float p = Mathf.Clamp01(x / duracion);
            // crece pasándose un poquito y vuelve a su tamaño
            float s = p < 0.6f ? Mathf.Lerp(0f, 1.2f, p / 0.6f) : Mathf.Lerp(1.2f, 1f, (p - 0.6f) / 0.4f);
            t.localScale = Vector3.one * s;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    IEnumerator Latido(Transform t)
    {
        float tiempo = 0f;
        // se detiene al pulsar, para no pelear con el pop del botón
        while (t != null && t.gameObject.activeInHierarchy && !saliendo)
        {
            tiempo += Time.deltaTime * 3.5f;
            t.localScale = Vector3.one * (1f + Mathf.Sin(tiempo) * 0.035f);
            yield return null;
        }
    }
}
