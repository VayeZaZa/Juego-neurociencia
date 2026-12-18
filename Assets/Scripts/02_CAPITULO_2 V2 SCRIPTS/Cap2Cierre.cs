using System.Collections;
using Nucleo;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2 (versión 2.0), cierre en el palacio del comienzo (igual al del capítulo 3):
/// el guía entrega la Lente de la Interpretación, se prueba con la pregunta de amenaza del 1 al 5,
/// despedida, baile y pantalla final con los logros (FinCapitulo3 con capitulo = 2, conectada a alTerminar).
/// </summary>
public class Cap2Cierre : MonoBehaviour
{
    [Header("Sonido")]
    public AudioClip musica;
    [Tooltip("Canción del baile del final (suena una sola vez y sigue en la pantalla de logros)")]
    public AudioClip musicaCelebracion;

    [Header("Escena (el mismo lugar del prólogo)")]
    public Transform puntoPersonajes;
    public Vector3 separacionPersonajes = new Vector3(1.6f, 0f, 0f);
    public Transform puntoCamara;
    public Transform puntoCamaraPregunta;

    [Header("El premio: la Lente")]
    public GameObject premio;
    public Light luzPremio;
    public float intensidadLuz = 6f;
    public float velocidadGiro = 60f;
    [Tooltip("Panel «¡Has ganado la Lente!» con su botón Recibir")]
    public CanvasGroup panelLogro;
    public Button botonRecibir;
    public Sprite spriteBotonRecibido;

    [Header("La pregunta de amenaza")]
    public Cap2PanelConfianza panelAmenaza;

    [Header("Celebración")]
    public string animCelebrar = "Excited";
    public float pausaAntesDeCelebrar = 1f;
    public float segundosCelebrar = 4f;
    public float acercarAlCelebrar = 0.8f;

    [Header("Frases")]
    [TextArea] public string fraseLogro = "¡Volvimos al palacio, {nombre}! Ahora miras tu dolor con otros ojos.";
    [Tooltip("El guía lee en voz alta lo que dice el panel del premio (sin cuadro de diálogo)")]
    [TextArea] public string vozPanel = "¡Has ganado la Lente! Tu dolor es real, aunque no siempre signifique daño.";
    [TextArea] public string fraseTuya = "¡La Lente ahora es tuya! Te muestra cuánta amenaza sientes al moverte.";
    [Tooltip("Para qué sirve el premio")]
    [TextArea] public string fraseUso = "Úsala cuando un movimiento te dé miedo. Te ayuda a mirarlo con calma.";
    [TextArea] public string frasePrueba = "Vamos a probarla. Piensa en un movimiento que te cueste mucho.";
    [TextArea] public string preguntaAmenaza = "¿Cuánta amenaza sientes hoy en ese movimiento?";
    [TextArea] public string respuestaBaja = "¡Qué bien! Ya se siente más seguro.";
    [TextArea] public string respuestaMedia = "Gracias por contarme. Empieza suave.";
    [TextArea] public string respuestaAlta = "Gracias por contarme. Empieza con algo pequeño, a tu ritmo.";
    [TextArea] public string fraseDespedida = "Me encantó acompañarte hoy, {nombre}. ¡Nos vemos en el próximo capítulo!";

    [Header("Al terminar (pantalla final)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Empieza directo en el cierre al dar Play")]
    public bool probarDirecto = false;
    public Cap2Sala4Puente sala4;

    public const string ClaveLente = "Cap2_LenteObtenido";
    public const string ClaveAmenaza = "Cap2v2_Amenaza";       // 1 a 5
    public const string ClaveCompletado = "Cap2_CompletadoTotal";

    DialogoCap2 D => DialogoCap2.I;
    bool iniciada, girando, recibido;

    void Awake()
    {
#if UNITY_EDITOR
        if (probarDirecto && sala4 != null) { sala4.ApagarAnteriores(); sala4.probarDirecto = false; }
#endif
        if (premio != null) premio.SetActive(false);
        if (luzPremio != null) luzPremio.gameObject.SetActive(false);
        if (panelLogro != null) { panelLogro.alpha = 0f; panelLogro.gameObject.SetActive(false); }
        if (botonRecibir != null) botonRecibir.onClick.AddListener(() => recibido = true);
    }

    IEnumerator Start()
    {
#if UNITY_EDITOR
        yield return null;
        if (probarDirecto) Iniciar();
#else
        yield break;
#endif
    }

    void Update()
    {
        if (girando && premio != null) premio.transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime, Space.World);
    }

    /// <summary>Empieza el cierre (se conecta al «Al Terminar» de la Sala 4).</summary>
    public void Iniciar()
    {
        if (iniciada) return;
        iniciada = true;
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        yield return D.CambiarEscena(() =>
        {
            if (sala4 != null) sala4.Salir();
            D.PonerCamara(puntoCamara);
            D.ColocarPersonajes(puntoPersonajes, separacionPersonajes, null, null);
        }, 5);
        D.UsarPlanos(puntoCamara);
        D.cabezasEntreEllos = true;
        yield return D.Guia(fraseLogro);
        yield return D.OcultarDialogo();

        yield return EntregarLente();

        // ---------------- se prueba la Lente con la pregunta de amenaza
        yield return D.Guia(frasePrueba);
        yield return D.PlanoPregunta(puntoCamaraPregunta);
        yield return D.Guia(preguntaAmenaza);
        yield return D.OcultarDialogo();
        yield return panelAmenaza.Preguntar(preguntaAmenaza);
        int amenaza = panelAmenaza.Valor;
        Progreso.GuardarNumero(ClaveAmenaza, amenaza);
        D.UsarPlanos(null);
        yield return D.MoverCamara(puntoCamara, 1.8f);
        yield return D.Guia(amenaza <= 2 ? respuestaBaja : amenaza == 3 ? respuestaMedia : respuestaAlta);
        yield return D.Guia(fraseDespedida);
        yield return D.OcultarDialogo();

        // ---------------- celebración: el jugador baila, el guía aplaude y la cámara se acerca despacio
        yield return new WaitForSeconds(pausaAntesDeCelebrar);
        D.cabezasEntreEllos = false;
        CinematicaDescensoCap3.MusicaUnaVez(musicaCelebracion);
        if (D.AnimJugador != null && D.AnimJugador.isActiveAndEnabled) D.AnimJugador.CrossFade(animCelebrar, 0.2f);
        D.GuiaAplaude(true);
        StartCoroutine(D.MoverCamara(puntoCamara.position + puntoCamara.forward * acercarAlCelebrar, puntoCamara.rotation, segundosCelebrar + 6f));
        StartCoroutine(DejarDeAplaudir());
        yield return new WaitForSeconds(segundosCelebrar);

        Progreso.Marcar(ClaveCompletado);
        Progreso.CompletarCapitulo(2);
        alTerminar?.Invoke();
    }

    /// Cuando el jugador termina su baile, el guía deja de aplaudir (aunque ya esté la pantalla final).
    IEnumerator DejarDeAplaudir()
    {
        var a = D.AnimJugador;
        // el cambio al baile tarda un poco: primero se espera a que de verdad empiece
        for (float x = 0f; x < 4f && a != null && a.isActiveAndEnabled && !a.GetCurrentAnimatorStateInfo(0).IsName(animCelebrar); x += Time.deltaTime) yield return null;
        while (a != null && a.isActiveAndEnabled && a.GetCurrentAnimatorStateInfo(0).IsName(animCelebrar) && a.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.97f) yield return null;
        D.GuiaAplaude(false);
    }

    /// La Lente sale pequeñita, crece, se ilumina y gira; el guía aplaude. Luego el panel con «Recibir».
    IEnumerator EntregarLente()
    {
        D.GuiaAplaude(true);
        Vector3 tam = premio.transform.localScale;
        premio.transform.localScale = Vector3.zero;
        premio.SetActive(true);
        girando = true;
        SonidosCap3.Premio();
        if (luzPremio != null) { luzPremio.intensity = 0f; luzPremio.gameObject.SetActive(true); }
        float x = 0f;
        while (x < 1.1f)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / 1.1f);
            premio.transform.localScale = tam * Mathf.SmoothStep(0f, 1f, k) * (1f + 0.18f * Mathf.Sin(k * Mathf.PI) * (1f - k));
            if (luzPremio != null) luzPremio.intensity = intensidadLuz * k;
            yield return null;
        }
        premio.transform.localScale = tam;
        yield return new WaitForSeconds(1.8f);
        D.GuiaAplaude(false);

        recibido = false;
        Nucleo.VozGuia.Decir(vozPanel);
        yield return DialogoCap2.Fundir(panelLogro, 0f, 1f, 0.5f);
        panelLogro.interactable = panelLogro.blocksRaycasts = true;
        float t = 0f;
        while (!recibido)
        {
            t += Time.deltaTime;
            botonRecibir.transform.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(t * 4f));
            yield return null;
        }
        Nucleo.VozGuia.Callar();
        SonidosCap3.Click();
        botonRecibir.transform.localScale = Vector3.one;
        if (spriteBotonRecibido != null) botonRecibir.GetComponent<Image>().sprite = spriteBotonRecibido;
        yield return CinematicaDescensoCap3.PopBoton((RectTransform)botonRecibir.transform, 0.3f);
        yield return new WaitForSeconds(0.6f);
        panelLogro.interactable = panelLogro.blocksRaycasts = false;
        yield return DialogoCap2.Fundir(panelLogro, 1f, 0f, 0.4f);
        panelLogro.gameObject.SetActive(false);
        Progreso.Marcar(ClaveLente);

        D.GuiaAplaude(true);
        yield return D.Guia(fraseTuya);
        D.GuiaAplaude(false);
        yield return D.Guia(fraseUso);
        yield return D.OcultarDialogo();

        // se guarda suavemente
        x = 0f;
        while (x < 0.6f)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / 0.6f);
            premio.transform.localScale = tam * (1f - k);
            if (luzPremio != null) luzPremio.intensity = intensidadLuz * (1f - k);
            yield return null;
        }
        girando = false;
        premio.SetActive(false);
        premio.transform.localScale = tam;
        if (luzPremio != null) luzPremio.gameObject.SetActive(false);
    }
}
