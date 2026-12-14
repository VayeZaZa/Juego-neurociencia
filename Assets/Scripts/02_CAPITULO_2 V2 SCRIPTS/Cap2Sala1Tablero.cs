using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2 · Sala 1 «El tablero» (ANCLA, según el Excel).
/// 1. Salón con el tablero de Adelson. Guía: «El cerebro no copia el mundo; lo interpreta.»
/// 2. (Catastrofismo alto) validación: «así funciona en todos».
/// 3. Elección 1A/1B y confianza del 1 al 5 (el ancla); se muestran en la tarjeta de la esquina.
/// 4. El jugador pone el filtro: solo quedan A y B, y se ve que son iguales.
/// 5. Respuesta según su elección y su confianza; se quita el filtro («la percepción no se derrota: se observa»).
/// 6. Cierre: aparece la frase «el cerebro elige la interpretación más lógica, no siempre la más exacta».
/// </summary>
public class Cap2Sala1Tablero : MonoBehaviour
{
    [Header("Sonido")]
    public AudioClip musica;

    [Header("Escena")]
    [Tooltip("Todo lo de la sala (tablero, piso de ajedrez…): se oculta hasta que empieza, para que no se vea en el prólogo")]
    public GameObject escenario;
    public TableroAdelson3D tablero;
    [Tooltip("Primer plano al entrar (más lejos); la cámara se acerca sola hasta el plano general")]
    public Transform puntoCamaraInicio;
    [Tooltip("Plano general: los dos sentados a la mesa, como jugando ajedrez")]
    public Transform puntoCamaraGeneral;
    [Tooltip("El tablero a la izquierda de la pantalla (las preguntas salen a la derecha)")]
    public Transform puntoCamaraTablero;
    [Tooltip("Al acercarse, el tablero se levanta de la mesa hasta aquí y queda de frente a la cámara (como en la versión anterior)")]
    public Transform tableroDeFrente;
    public float duracionLevantar = 1.6f;
    [Tooltip("Puntos sobre las sillas (la cadera va ahí; su frente mira la mesa)")]
    public Transform asientoJugador;
    public Transform asientoGuia;
    public float duracionCamara = 2f;
    public float duracionEntrada = 4f;
    [Tooltip("Animación del guía al señalar el tablero (vacío = no señala; «Pointing» tapa el tablero con el brazo)")]
    public string animSenalar = "";
    [Tooltip("Planos al hablar estando sentados: la cámara va al costado del trono (no detrás, el respaldo taparía). X = distancia detrás de la cabeza, Y = hacia el lado, Z = altura")]
    public Vector3 planoHombroSentados = new Vector3(0.3f, 2.4f, 0.5f);
    [Tooltip("Acercamiento de la cámara mientras se mira el tablero (poco, para que el tablero no se meta bajo el diálogo)")]
    public float acercamientoTablero = 0.12f;
    [Tooltip("Cuánto sube el tablero en el camino al moverse (para que no atraviese la mesa al girar)")]
    public float alturaArcoTablero = 0.6f;

    [Header("UI")]
    public Cap2PanelConfianza panelConfianza;
    [Tooltip("Tarjeta de la esquina con la respuesta y la confianza")]
    public CanvasGroup tarjeta;
    public TMP_Text textoTarjeta;
    public Button botonFiltro;
    [Tooltip("Manito que señala el botón del filtro")]
    public RectTransform manitoFiltro;
    [Tooltip("Banner con la frase del cierre")]
    public CanvasGroup bannerFrase;
    public TMP_Text textoBanner;
    public float tiempoBanner = 3.5f;

    [Header("Frases (Excel: Sala 1)")]
    [TextArea] public string fraseInicio = "El cerebro no copia el mundo; lo interpreta.";
    [TextArea] public string fraseValidacion = "Antes de seguir: lo que vas a ver le pasa a todas las personas. No es un error tuyo; así funciona el cerebro de todos.";
    [TextArea] public string fraseMirar = "Mira las casillas A y B del tablero.";
    [TextArea] public string pregunta = "¿Qué ves en las casillas A y B?";
    public string opcionA = "Son del mismo color.";
    public string opcionB = "A parece más oscuro.";
    [TextArea] public string fraseConfianza = "Antes de aplicar el filtro, dime una cosa: ¿cuánto apostarías a que tienes razón?";
    public string preguntaConfianza = "¿Qué tan segur{o} estás?";
    [TextArea] public string fraseFiltro = "Ahora pon el filtro: tapa todo menos A y B.";
    public string textoBotonFiltro = "Poner el filtro";
    [TextArea] public string respuestaA = "Poco frecuente. Aun así, mira el filtro: tu sistema tuvo que trabajar para llegar ahí. ¿Seguirías apostando lo mismo?";
    [TextArea] public string respuestaB = "Parecía lógico. Justamente ese es el punto: la percepción puede parecer certera y aun así construirse.";
    [TextArea] public string fraseMuySeguro = "Estabas muy segur{o}, y aun así las dos casillas son iguales. Esa seguridad también la construyó tu cerebro.";
    [TextArea] public string fraseConDudas = "Tenías tus dudas, y está bien: mirar con curiosidad ayuda a ver cómo trabaja tu cerebro.";
    [TextArea] public string fraseQuitarFiltro = "Fíjate: aunque ya sabes que son iguales, B sigue pareciendo más clara. La percepción no se derrota: se observa.";
    [TextArea] public string fraseCierre = "El cerebro elige la interpretación más lógica, no siempre la más exacta.";
    [Tooltip("Desde qué confianza se considera «muy segur{o}» (1 a 5)")]
    [Range(1, 5)] public int confianzaAlta = 4;

    [Header("Al terminar (Sala 2)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Empieza directo en esta sala al dar Play (se salta el prólogo)")]
    public bool probarDirecto = false;
    public Cap2Prologo prologo;

    public const string ClaveEleccion = "Cap2v2_Sala1_Eleccion";     // 1 = mismo color, 2 = A más oscuro
    public const string ClaveConfianza = "Cap2v2_Sala1_Confianza";   // 1 a 5
    public const string ClaveCompletada = "Cap2v2_Sala1_Completada";

    DialogoCap2 D => DialogoCap2.I;
    bool iniciada, filtroPulsado;
    Vector2 posManito;

    void Awake()
    {
#if UNITY_EDITOR
        if (probarDirecto && prologo != null)
        {
            prologo.enabled = false;
            if (prologo.portada != null) prologo.portada.gameObject.SetActive(false);   // el prólogo no corre: que no quede la portada encima
        }
#endif
        if (botonFiltro != null)
        {
            botonFiltro.onClick.AddListener(() => filtroPulsado = true);
            var txt = botonFiltro.GetComponentInChildren<TMP_Text>(true);
            if (txt != null) txt.text = textoBotonFiltro;
            botonFiltro.gameObject.SetActive(false);
        }
        if (manitoFiltro != null) manitoFiltro.gameObject.SetActive(false);
        foreach (var g in new[] { tarjeta, bannerFrase })
            if (g != null) { g.alpha = 0f; g.blocksRaycasts = false; g.gameObject.SetActive(false); }
        if (tablero != null) tablero.AplicarFiltro(0f);
        if (escenario != null) escenario.SetActive(false);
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

    /// <summary>Empieza la sala (se conecta al «Al Terminar» del prólogo).</summary>
    public void Iniciar()
    {
        if (iniciada) return;
        iniciada = true;
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        // 1. El salón
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        D.distanciaHombro = planoHombroSentados.x;
        D.ladoHombro = planoHombroSentados.y;
        D.alturaHombro = planoHombroSentados.z;
        float acercamientoNormal = D.acercamiento;
        yield return D.CambiarEscena(() =>
        {
            if (escenario != null) escenario.SetActive(true);
            D.PonerCamara(puntoCamaraInicio);
            DialogoCap2.Sentar(D.Jugador, asientoJugador);
            DialogoCap2.Sentar(D.guia != null ? D.guia.gameObject : null, asientoGuia);
            DialogoCap2.ReproducirYa(D.AnimJugador, D.animIdleJugador);
            DialogoCap2.ReproducirYa(D.animGuia, D.animIdleGuia);
            if (tablero != null) tablero.AplicarFiltro(0f);
        });
        yield return D.MoverCamara(puntoCamaraGeneral, duracionEntrada);
        D.UsarPlanos(puntoCamaraGeneral);
        yield return D.Guia(fraseInicio);

        // 2. Validación (solo con catastrofismo alto), antes de mostrar la ilusión
        if (Cap2Prologo.CatastrofismoAlto) yield return D.Guia(fraseValidacion);

        // 3. Mirar el tablero de cerca y elegir (el tablero a la izquierda, las preguntas a la derecha)
        yield return D.OcultarDialogo();
        D.UsarPlanos(null);
        D.acercamiento = acercamientoTablero;
        Pose enMesa = tablero != null ? new Pose(tablero.transform.position, tablero.transform.rotation) : default;
        if (tablero != null && tableroDeFrente != null)
        {
            SonidosCap3.Whoosh();
            StartCoroutine(MoverTablero(new Pose(tableroDeFrente.position, tableroDeFrente.rotation), duracionLevantar));
        }
        yield return D.MoverCamara(puntoCamaraTablero, duracionCamara);
        if (tablero != null) StartCoroutine(tablero.SenalarLetras());
        if (!string.IsNullOrEmpty(animSenalar) && D.animGuia != null && D.animGuia.isActiveAndEnabled) StartCoroutine(Senalar());
        yield return D.Guia(fraseMirar);
        yield return D.Preguntar(pregunta, opcionA, opcionB, alLado: true);
        int eleccion = D.Respuesta;   // 0 = mismo color, 1 = A más oscuro

        // Confianza del 1 al 5: el ancla
        yield return D.Guia(fraseConfianza);
        yield return D.OcultarDialogo();
        int confianza = 3;
        if (panelConfianza != null)
        {
            yield return panelConfianza.Preguntar(preguntaConfianza);
            confianza = panelConfianza.Valor;
        }
        Progreso.GuardarNumero(ClaveEleccion, eleccion + 1);
        Progreso.GuardarNumero(ClaveConfianza, confianza);
        MostrarTarjeta(eleccion, confianza);

        // 4. El filtro: lo pone el jugador
        // sin cuadro de diálogo: solo aparecen suave el botón y la manito (fraseFiltro queda para la voz del guía)
        yield return EsperarFiltro();
        yield return D.OcultarDialogo();
        SonidosCap3.Whoosh();
        if (tablero != null) yield return tablero.Filtro(true, 1.6f);
        yield return new WaitForSeconds(1.2f);
        if (tarjeta != null) StartCoroutine(DialogoCap2.Rebote(tarjeta.transform, 0.4f));

        // 5. Respuesta según su elección y su confianza
        yield return D.Guia(eleccion == 0 ? respuestaA : respuestaB);
        if (eleccion == 1) yield return D.Guia(confianza >= confianzaAlta ? fraseMuySeguro : fraseConDudas);
        yield return D.OcultarDialogo();
        if (tablero != null) yield return tablero.Filtro(false, 1.6f);
        yield return new WaitForSeconds(0.6f);
        yield return D.Guia(fraseQuitarFiltro);

        // 6. Cierre: de vuelta a la mesa
        yield return D.OcultarDialogo();
        D.acercamiento = acercamientoNormal;
        if (tablero != null && tableroDeFrente != null) StartCoroutine(MoverTablero(enMesa, duracionLevantar));
        yield return D.MoverCamara(puntoCamaraGeneral, duracionCamara);
        StartCoroutine(DialogoCap2.Fundir(tarjeta, tarjeta != null ? tarjeta.alpha : 0f, 0f, 0.6f));
        D.GuiaAplaude(true);
        StartCoroutine(D.Alegria());
        yield return MostrarBanner();
        D.GuiaAplaude(false);

        yield return new WaitForSeconds(1f);
        Progreso.Marcar(ClaveCompletada);
        alTerminar?.Invoke();
    }

    /// <summary>El tablero sube/baja suave (con un leve vaivén al llegar, como si flotara).</summary>
    IEnumerator MoverTablero(Pose destino, float duracion)
    {
        Transform t = tablero.transform;
        Vector3 p0 = t.position; Quaternion r0 = t.rotation;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / duracion);
            // va en un arquito hacia arriba, para que al girar no atraviese la mesa
            Vector3 arco = Vector3.up * (Mathf.Sin(Mathf.PI * k) * alturaArcoTablero);
            t.SetPositionAndRotation(Vector3.Lerp(p0, destino.position, k) + arco, Quaternion.Slerp(r0, destino.rotation, k));
            yield return null;
        }
        t.SetPositionAndRotation(destino.position, destino.rotation);
    }

    IEnumerator Senalar()
    {
        D.animGuia.CrossFade(animSenalar, 0.3f);
        yield return new WaitForSeconds(2.2f);
        D.animGuia.CrossFade(D.animIdleGuia, 0.4f);
    }

    IEnumerator EsperarFiltro()
    {
        if (botonFiltro == null) { yield return D.EsperarContinuar(); yield break; }
        filtroPulsado = false;
        var rtBoton = (RectTransform)botonFiltro.transform;
        Vector3 escalaBoton = rtBoton.localScale;
        var grupoBoton = botonFiltro.GetComponent<CanvasGroup>();
        if (grupoBoton == null) grupoBoton = botonFiltro.gameObject.AddComponent<CanvasGroup>();
        grupoBoton.alpha = 0f;
        botonFiltro.gameObject.SetActive(true);
        rtBoton.localScale = escalaBoton;

        // botón y manito aparecen juntos, quietos, con un fundido suave;
        // cuando ya se ven del todo empiezan sus movimientos (el botón palpita, la manito señala)
        UnityEngine.UI.Graphic graficoManito = null; Color colorManito = Color.white;
        if (manitoFiltro != null)
        {
            posManito = manitoFiltro.anchoredPosition;
            graficoManito = manitoFiltro.GetComponent<UnityEngine.UI.Graphic>();
            if (graficoManito != null) { colorManito = graficoManito.color; var c = colorManito; c.a = 0f; graficoManito.color = c; }
            manitoFiltro.gameObject.SetActive(true);
        }
        float t = 0f, entrada = 0.8f;
        while (!filtroPulsado)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / entrada);
            float suave = k * k * (3f - 2f * k);
            grupoBoton.alpha = suave;
            if (graficoManito != null) { var c = colorManito; c.a = colorManito.a * suave; graficoManito.color = c; }
            // movimientos: arrancan desde cero después del fundido (sin saltos)
            float tm = Mathf.Max(0f, t - entrada);
            float palpito = 0.5f - 0.5f * Mathf.Cos(tm * 3.2f);
            rtBoton.localScale = escalaBoton * (1f + 0.045f * palpito);
            if (manitoFiltro != null) manitoFiltro.anchoredPosition = posManito + Vector2.up * (12f * (0.5f - 0.5f * Mathf.Cos(tm * 3f)));
            yield return null;
        }
        if (graficoManito != null) graficoManito.color = colorManito;
        grupoBoton.alpha = 1f;
        rtBoton.localScale = escalaBoton;
        SonidosCap3.Click();
        if (manitoFiltro != null) { manitoFiltro.anchoredPosition = posManito; manitoFiltro.gameObject.SetActive(false); }
        yield return CinematicaDescensoCap3.PopBoton((RectTransform)botonFiltro.transform, 0.3f);
        yield return CinematicaDescensoCap3.FundirPanel(botonFiltro.gameObject, false, 0.3f);
    }

    void MostrarTarjeta(int eleccion, int confianza)
    {
        if (tarjeta == null) return;
        if (textoTarjeta != null)
            textoTarjeta.text = "Tu respuesta:\n" + DialogoCap2.Completar(eleccion == 0 ? opcionA : opcionB) +
                                "\nSeguridad: " + confianza + " de 5";
        // como en el cap 3: fundido rápido y crece suave desde su centro
        StartCoroutine(DialogoCap2.Fundir(tarjeta, 0f, 1f, 0.35f));
        StartCoroutine(DialogoCap2.PopSuave(tarjeta.transform, 0.6f));
        tarjeta.blocksRaycasts = false;
    }

    IEnumerator MostrarBanner()
    {
        if (bannerFrase == null) { yield return D.Guia(fraseCierre); yield break; }
        if (textoBanner != null) textoBanner.text = fraseCierre;
        SonidosCap3.Premio();
        StartCoroutine(DialogoCap2.PopSuave(bannerFrase.transform, 0.9f));
        yield return DialogoCap2.Fundir(bannerFrase, 0f, 1f, 0.6f);
        bannerFrase.blocksRaycasts = false;
        // el guía la dice (sin cuadro de diálogo, para que la frase no salga dos veces):
        // el banner se queda el tiempo de leerla con calma
        D.GuiaHablando(true);
        float lectura = Mathf.Max(3.5f, fraseCierre.Length * 0.065f);
        yield return new WaitForSeconds(lectura);
        D.GuiaHablando(false);
        yield return new WaitForSeconds(0.5f);
        yield return DialogoCap2.Fundir(bannerFrase, 1f, 0f, 0.6f);
    }
}
