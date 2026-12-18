using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Capítulo 3 · Tramo 4 "La compuerta" (aplicación e HITO del capítulo).
/// Un puente lleva la señal del pie al cerebro. En el medio, la médula tiene una compuerta
/// que decide cuánta señal pasa. Tres barras la mueven: amenaza y atención la abren, calma la cierra.
/// 1. Pregunta 4A/4B: ¿la médula solo lleva la señal o puede subirla y bajarla?
/// 2. Primer éxito fácil (menos de 30 s): respirar con el círculo sube la calma y baja el volumen.
/// 3. El jugador baja amenaza y atención hasta dejar el volumen en verde.
/// 4. Regla: la compuerta nunca se cierra del todo (la alarma trabaja para ti).
/// 5. El cerebro también manda órdenes hacia abajo. Momento de la ropa. Respuesta a la pregunta.
/// 6. Hito: perilla del volumen desbloqueada. Cierre y capítulo 3 completado.
/// Se inicia con Iniciar() (evento "Al Terminar" del Tramo 3).
/// </summary>
public class Tramo4Compuerta : MonoBehaviour
{
    [Header("Sonido")]
    public AudioClip musica;
    [Tooltip("Canción del baile del final (sigue en la pantalla de logros)")]
    public AudioClip musicaCelebracion;

    [Header("Personajes")]
    public GameObject avatarHombre;
    public GameObject avatarMujer;
    public Transform guia;
    public Animator animGuia;
    public Transform puntoJugador;
    public Transform puntoGuia;
    [Tooltip("Hacia dónde miran los personajes (la compuerta)")]
    public Transform mirarHacia;
    public string animIdleJugador = "Happy Idle";
    public string animIdleGuia = "Fishing Idle";
    public string animSenalarGuia = "Pointing";
    [Tooltip("Baile corto del jugador al terminar el capítulo")]
    public string animCelebrarJugador = "Excited";
    public float segundosCelebrar = 4f;
    [Tooltip("Pausa entre la última frase y el baile")]
    public float pausaAntesDeCelebrar = 1f;
    [Tooltip("Cuánto se acerca la cámara durante la celebración")]
    public float acercarAlCelebrar = 1.5f;

    [Header("Escenario")]
    public GameObject escenario;
    [Tooltip("Cosas de los tramos anteriores que se apagan al empezar")]
    public GameObject[] ocultarAlEmpezar;
    public Color colorFondo = new Color(0.07f, 0.15f, 0.25f);
    public float neblina = 0.007f;

    [Header("Cámara")]
    public Camera camara;
    [Tooltip("Plano de llegada (cerca del pie, al empezar el puente)")]
    public Transform puntoCamaraInicio;
    [Tooltip("Plano de lado: se ve el puente completo, la compuerta y el cerebro")]
    public Transform puntoCamaraGeneral;
    [Tooltip("Cámara del momento en que la manito señala la compuerta (si está vacía usa la general)")]
    public Transform puntoCamaraManito;
    [Tooltip("Plano cercano del jugador para el momento de la ropa")]
    public Transform puntoCamaraJugador;
    public float duracionCamara = 2.2f;

    [Header("La señal")]
    [Tooltip("Donde nacen las bolitas (el pie)")]
    public Transform puntoPie;
    [Tooltip("La compuerta (donde se decide si pasa)")]
    public Transform puntoCompuerta;
    [Tooltip("El cerebro (donde llegan)")]
    public Transform puntoCerebro;
    public Material materialPulso;
    public float tamanoPulso = 0.55f;
    public Color colorSubida = new Color(1f, 0.55f, 0.45f);
    public Color colorBajada = new Color(0.45f, 0.75f, 1f);
    [Tooltip("Segundos entre bolitas")]
    public float intervaloPulsos = 0.28f;
    public float velocidadPulso = 9f;

    [Header("La compuerta")]
    public Transform hojaIzquierda;
    public Transform hojaDerecha;
    [Tooltip("Ancho de cada hoja con la compuerta abierta del todo (1 = cerrada)")]
    [Range(0.05f, 0.5f)] public float anchoHojaAbierta = 0.12f;
    [Tooltip("La compuerta nunca se cierra del todo")]
    [Range(0f, 0.5f)] public float aperturaMinima = 0.18f;
    public Renderer luzCompuerta;

    [Header("El cerebro")]
    public Renderer focoAlarma;
    public Light luzFoco;
    public Color colorVerde = new Color(0.45f, 0.95f, 0.6f);
    public Color colorAmarillo = new Color(1f, 0.85f, 0.35f);
    public Color colorRojo = new Color(1f, 0.38f, 0.35f);
    [Tooltip("Volumen por debajo del cual se considera zona verde")]
    public float limiteVerde = 0.335f;
    public float limiteAmarillo = 0.665f;

    [Header("Valores al empezar")]
    [Range(0f, 1f)] public float amenazaInicial = 0.85f;
    [Range(0f, 1f)] public float atencionInicial = 0.8f;
    [Range(0f, 1f)] public float calmaInicial = 0.1f;
    [Range(0f, 1f)] public float calmaTrasRespirar = 0.75f;
    [Tooltip("La calma cuenta como llena desde este valor (la manito pide subirla hasta aquí)")]
    [Range(0f, 1f)] public float calmaLlena = 0.9f;
    [Tooltip("Segundos que la manito espera antes de pasar a la siguiente barra")]
    public float pausaEntreBarras = 1.2f;
    [Tooltip("Segundos de espera al terminar las barras, antes del siguiente diálogo")]
    public float pausaTrasBarras = 0.5f;

    [Header("UI de este tramo")]
    public CanvasGroup grupoPrediccion;
    public Button botonA;
    public Button botonB;
    public CanvasGroup grupoVolumen;
    public Image rellenoVolumen;
    [Tooltip("Parte de la imagen donde empieza y termina el tubo (0 = abajo, 1 = arriba)")]
    public float rellenoDesde = 0.08f;
    public float rellenoHasta = 0.92f;
    public CanvasGroup filaCalma;
    public CanvasGroup filaAmenaza;
    public CanvasGroup filaAtencion;
    public Slider barraCalma;
    public Slider barraAmenaza;
    public Slider barraAtencion;
    public CanvasGroup grupoRespira;
    public RectTransform circuloRespira;
    public TMP_Text textoRespira;
    public Image imagenRespira;
    public Sprite spriteTomaAire;
    public Sprite spriteSueltaAire;
    public float segundosInhalar = 2.5f;
    public float segundosExhalar = 2.5f;
    public int respiraciones = 2;
    public CanvasGroup avisoPerilla;
    [Tooltip("Manito que señala (apunta hacia abajo)")]
    public RectTransform manito;
    [Tooltip("Cuánto a la izquierda del centro de la compuerta queda la punta del dedo (unidades del mundo)")]
    public float separacionManitoCompuerta = 3.8f;
    [Tooltip("Cuánto más arriba del centro de la compuerta queda la manito (unidades del mundo)")]
    public float alturaManitoCompuerta = 2f;

    [Header("Premio del capítulo: el Dial (como el lente del capítulo 2)")]
    [Tooltip("Modelo 3D del Dial: sale pequeñito, crece, se ilumina y gira")]
    public GameObject premioDial;
    public Light luzPremio;
    public float intensidadLuzPremio = 6f;
    public float velocidadGiroPremio = 60f;
    [Tooltip("Plano de cámara para ver el premio (si está vacío, se usa el general)")]
    public Transform puntoCamaraPremio;
    [Tooltip("Panel «¡Has ganado el Dial!»")]
    public CanvasGroup panelLogroDial;
    public Button botonRecibirDial;
    [Tooltip("Imagen verde del botón al pulsarlo")]
    public Sprite spriteBotonRecibido;
    public string animAplaudirGuia = "Clapping";

    [Header("UI (la misma del capítulo)")]
    public Canvas canvas;
    public CanvasGroup fundidoNegro;
    public GameObject panelDialogo;
    public TMP_Text textoNombre;
    public TMP_Text textoDialogo;
    public Button botonContinuar;
    public Sprite spriteCheck;

    [Header("Frases ({o} = o/a según el avatar)")]
    [TextArea] public string frasePuente = "Este puente representa tu médula. Por aquí viajan las señales entre tu cuerpo y tu cerebro.";
    [TextArea] public string frasePregunta = "Antes de cruzar, dime qué crees:";
    [TextArea] public string fraseCompuerta = "La médula no es un simple cable. Aquí se decide cuánta señal llega al cerebro.";
    [TextArea] public string fraseVolumenQueEs = "Mira esta barra. Representa el volumen de tu alarma.";
    [TextArea] public string fraseAbierta = "Ahora está en rojo porque la compuerta está muy abierta, deja pasar mucha señal y suena fuerte.";
    [TextArea] public string fraseRespira = "Respira conmigo siguiendo el círculo.";
    [TextArea] public string fraseCalma = "¡Mira! Al respirar con calma, pasa menos señal y el volumen baja.";
    [TextArea] public string fraseBarras = "Baja la amenaza y la atención al dolor, y sube la calma.";
    [TextArea] public string fraseCerrarDelTodo = "Pero ¿qué pasaría si cerráramos la compuerta del todo? Podrías incluso pisar un vidrio y no darte cuenta.";
    [TextArea] public string fraseVolumen = "Recuerda que tu alarma trabaja para ti. La idea es bajarle el volumen, no apagarla.";
    [TextArea] public string fraseOrdenes = "Y tu cerebro también manda órdenes hacia abajo para subir o bajar ese volumen.";
    [TextArea] public string fraseRopa = "Y te pregunto... ¿Notas la ropa sobre tu piel?";
    [TextArea] public string fraseRopa2 = "¡Tu ropa siempre estuvo ahí! Pero tu cerebro decide que no merece tu atención.";
    [TextArea] public string fraseRespuestaA = "Parecía lógico. Pero si la médula fuera solo un cable, todo se sentiría siempre igual.";
    [TextArea] public string fraseRespuestaB = "La médula puede subir o bajar la señal.";
    [TextArea] public string frasePerilla = "Esta perilla te acompañará en lo que viene.";
    [TextArea] public string fraseLogro = "¡Lo lograste, {nombre}! Aprendiste a bajarle el volumen a tu alarma.";
    [TextArea] public string fraseLogro2 = "Y por eso te has ganado algo muy especial...";
    [Tooltip("El guía lee en voz alta lo que dice el panel del premio (sin cuadro de diálogo)")]
    [TextArea] public string vozPanelDial = "¡Has ganado el Dial! Ahora sabes que la señal del dolor se puede subir o bajar.";
    [TextArea] public string fraseDialTuyo = "¡El Dial ahora es tuyo! Con él puedes bajarle el volumen a la alarma, sin apagarla.";
    [TextArea] public string fraseDialUso = "";
    [TextArea] public string fraseDialAyuda = "Respirar con calma y no pensar todo el tiempo en el dolor ayudan a bajar el volumen.";
    [TextArea] public string fraseRespirarAntes = "";
    [TextArea] public string fraseCierre = "Cuando hagas tu ejercicio, piensa en una señal que se puede ajustar, no en un cuerpo roto.";
    [Header("Despedida del capítulo (antes del baile)")]
    [TextArea] public string fraseDespedida1 = "Hoy recorriste todo el viaje de una señal... desde tus nervios, por la médula, hasta tu cerebro.";
    [TextArea] public string fraseDespedida2 = "Y descubriste algo muy valioso: tu alarma se puede ajustar.";
    [TextArea] public string fraseDespedida3 = "En el próximo capítulo seguiremos este viaje... ¡Te espero!";

    [Header("Tiempos")]
    public float duracionFundido = 1f;
    [Tooltip("Segundos en negro antes de mostrar el puente")]
    public float esperaEnNegro = 1f;
    public float velocidadEscritura = 0.035f;

    [Header("Al terminar (fin del capítulo 3)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Salta la cinemática y los tramos 1, 2 y 3, y empieza este tramo apenas se da Play.")]
    public bool probarDirecto = false;
    public MonoBehaviour[] apagarAlProbar;
    public bool repetirSiempreEnEditor = true;

    public const string ClaveCompletado = "Cap3_Tramo4_Completado";
    public const string ClavePrediccion = "Cap3_Tramo4_Prediccion";
    public const string ClavePerilla = "Cap3_PerillaDesbloqueada";
    public const string ClaveDial = "Cap3_DialObtenido";

    GameObject jugador;
    Animator animJugador;
    bool sinContinuar;   // la próxima frase se dice sin botón Continuar (pasa sola)
    bool continuarPulsado, iniciado, activo;
    int eleccion;
    float amenaza, atencion, calma;
    float apertura = 1f, volumen = 1f;
    bool flujoActivo;
    Vector3 escalaHojaIzq = Vector3.one, escalaHojaDer = Vector3.one;
    Material matFoco, matLuzCompuerta;
    float destelloCompuerta;
    Color colorEtiquetaGuia = Color.white;
    HorizontalAlignmentOptions alineacionEtiquetaGuia = HorizontalAlignmentOptions.Left;
    Vector2 posEtiquetaGuia;

    // manito
    enum ModoManito { Nada, Mundo, Barra, Interfaz }
    ModoManito modoManito;
    Transform manitoObjetivoMundo;
    Slider manitoBarra;
    bool manitoSube;
    RectTransform manitoObjetivoUI;

    void Awake()
    {
#if UNITY_EDITOR
        if (probarDirecto && apagarAlProbar != null)
            foreach (var m in apagarAlProbar) if (m != null) m.enabled = false;
#endif
    }

    void Start()
    {
        jugador = Progreso.Avatar == 2 ? avatarMujer : avatarHombre;
        animJugador = jugador != null ? jugador.GetComponent<Animator>() : null;
        PrepararUI();
        PrepararEscena();
        if (escenario != null) escenario.SetActive(false);
#if UNITY_EDITOR
        if (probarDirecto)
        {
            if (avatarHombre != null) avatarHombre.SetActive(jugador == avatarHombre);
            if (avatarMujer != null) avatarMujer.SetActive(jugador == avatarMujer);
            if (fundidoNegro != null) { fundidoNegro.gameObject.SetActive(true); fundidoNegro.alpha = 1f; }
            Iniciar();
        }
#endif
    }

    /// <summary>Empieza el tramo (se conecta al "Al Terminar" del Tramo 3).</summary>
    public void Iniciar()
    {
        if (iniciado) return;
        iniciado = true;
        bool saltar = Progreso.EstaMarcado(ClaveCompletado);
#if UNITY_EDITOR
        if (repetirSiempreEnEditor) saltar = false;
#endif
        if (saltar) { alTerminar?.Invoke(); return; }
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        CinematicaDescensoCap3.Musica(musica);
        // 0. Llegada al puente (si el laboratorio ya dejó la pantalla en negro, no se repite el fundido)
        if (fundidoNegro == null || fundidoNegro.alpha < 0.99f)
            yield return Fundir(fundidoNegro, fundidoNegro != null ? fundidoNegro.alpha : 0f, 1f, duracionFundido);
        foreach (var g in ocultarAlEmpezar) if (g != null) g.SetActive(false);
        if (escenario != null) escenario.SetActive(true);
        activo = true;
        AplicarFondo();
        if (animJugador != null) animJugador.applyRootMotion = false;
        ColocarPersonajes();
        amenaza = amenazaInicial; atencion = atencionInicial; calma = calmaInicial;
        ActualizarBarrasSinAviso();
        CalcularApertura(true);
        Transform primerPlano = puntoCamaraInicio != null ? puntoCamaraInicio : puntoCamaraGeneral;
        if (camara != null && primerPlano != null)
        {
            camara.gameObject.SetActive(true);
            camara.transform.SetPositionAndRotation(primerPlano.position, primerPlano.rotation);
        }
        flujoActivo = true;
        StartCoroutine(FlujoSenal());
        // la guía ya está señalando el puente cuando se ve la escena
        ReproducirYa(animGuia, animSenalarGuia);
        // un momento corto en negro para que el cambio de lugar no sea de golpe
        yield return new WaitForSeconds(esperaEnNegro);
        yield return Fundir(fundidoNegro, 1f, 0f, duracionFundido);

        // 1. El puente y la pregunta 4A / 4B
        yield return HablaGuia(frasePuente, false);
        yield return EsperarContinuar();
        if (animGuia != null && animGuia.isActiveAndEnabled) animGuia.CrossFade(animIdleGuia, 0.4f);
        sinContinuar = true;   // se responde con las tarjetas
        yield return HablaGuia(frasePregunta);
        yield return new WaitForSeconds(0.3f);
        eleccion = 0;
        yield return MostrarGrupo(grupoPrediccion, true);
        while (eleccion == 0) yield return null;
        VozGuia.Callar();
        Progreso.GuardarNumero(ClavePrediccion, eleccion);
        // el diálogo se va en fundido junto con las tarjetas, antes del cambio de cámara
        StartCoroutine(DesvanecerDialogo(0.6f));
        yield return MostrarGrupo(grupoPrediccion, false);

        // 2. La compuerta decide cuánta señal pasa
        Transform planoManito = puntoCamaraManito != null ? puntoCamaraManito : puntoCamaraGeneral;
        if (planoManito != null) yield return MoverCamara(planoManito, duracionCamara);
        Senalar();
        SenalarMundo(puntoCompuerta);
        yield return HablaGuia(fraseCompuerta);
        yield return EsperarContinuar();
        QuitarManito();
        yield return MostrarGrupo(grupoVolumen, true);
        if (grupoVolumen != null) SenalarInterfaz((RectTransform)grupoVolumen.transform);
        yield return Decir(fraseVolumenQueEs);
        yield return Decir(fraseAbierta);
        QuitarManito();

        // 3. Primer éxito fácil: respirar sube la calma
        yield return HablaGuia(fraseRespira);
        yield return EsperarContinuar();
        OcultarDialogo();
        yield return Respirar();
        yield return new WaitForSeconds(0.6f);
        // la manito muestra que el volumen bajó
        if (grupoVolumen != null) SenalarInterfaz((RectTransform)grupoVolumen.transform);
        yield return HablaGuia(fraseCalma);
        yield return EsperarContinuar();
        QuitarManito();

        // 4. Amenaza y atención: el jugador las baja hasta la zona verde
        yield return HablaGuia(fraseBarras);
        yield return EsperarContinuar();
        OcultarDialogo();
        StartCoroutine(MostrarGrupo(filaCalma, true));
        StartCoroutine(MostrarGrupo(filaAmenaza, true));
        yield return MostrarGrupo(filaAtencion, true);
        yield return EsperarZonaVerde();
        // espera con calma por si la persona sigue moviendo las barras
        yield return new WaitForSeconds(pausaTrasBarras);
        StartCoroutine(DestelloCompuerta());
        SonidosCap3.Compuerta();
        yield return new WaitForSeconds(0.8f);
        foreach (var g in new[] { filaCalma, filaAmenaza, filaAtencion }) StartCoroutine(MostrarGrupo(g, false));

        // 5. La regla: no se cierra del todo
        yield return HablaGuia(fraseCerrarDelTodo);
        yield return EsperarContinuar();
        yield return HablaGuia(fraseVolumen);
        yield return EsperarContinuar();

        // 6. Órdenes que bajan del cerebro (se ve sin diálogo)
        OcultarDialogo();
        yield return OrdenesDescendentes(7);
        yield return Decir(fraseOrdenes);

        // 7. Momento de la ropa
        StartCoroutine(DesvanecerDialogo(0.6f));
        StartCoroutine(MostrarGrupo(grupoVolumen, false));
        if (puntoCamaraJugador != null) yield return MoverCamara(puntoCamaraJugador, duracionCamara);
        yield return new WaitForSeconds(0.8f);
        yield return HablaGuia(fraseRopa);
        yield return EsperarContinuar();
        if (RitmoDialogo.Automatico) yield return new WaitForSeconds(1.5f);   // un momento para sentir la ropa
        yield return HablaGuia(fraseRopa2);
        yield return EsperarContinuar();

        // 8. Respuesta a la pregunta del inicio
        yield return HablaGuia(eleccion == 1 ? fraseRespuestaA : fraseRespuestaB);
        yield return EsperarContinuar();

        // 9. Hito del capítulo: el premio del Dial
        Progreso.Marcar(ClavePerilla);
        if (premioDial != null) yield return EntregarDial();
        else
        {
            OcultarDialogo();
            if (avisoPerilla != null)
            {
                avisoPerilla.transform.localScale = Vector3.one * 0.6f;
                StartCoroutine(Aparecer(avisoPerilla.transform, Vector3.one, 0.6f));
                yield return MostrarGrupo(avisoPerilla, true);
                yield return new WaitForSeconds(2.2f);
            }
            yield return HablaGuia(frasePerilla);
            yield return EsperarContinuar();
            OcultarDialogo();
            if (avisoPerilla != null) yield return MostrarGrupo(avisoPerilla, false);
        }

        // 10. Cierre
        if (puntoCamaraGeneral != null) yield return MoverCamara(puntoCamaraGeneral, duracionCamara);
        yield return Decir(fraseRespirarAntes);
        yield return HablaGuia(fraseCierre);
        yield return EsperarContinuar();
        // despedida del capítulo, antes del baile
        yield return Decir(fraseDespedida1);
        yield return Decir(fraseDespedida2);
        yield return Decir(fraseDespedida3);
        OcultarDialogo();

        // 11. Celebración corta: el jugador baila, la guía aplaude y la cámara se acerca despacio.
        // Sin fundido a negro: la pantalla final aparece encima (semitransparente) y la escena
        // sigue moviéndose detrás, así no se ve estático
        yield return new WaitForSeconds(pausaAntesDeCelebrar);   // un segundito, como en los otros capítulos
        CinematicaDescensoCap3.MusicaUnaVez(musicaCelebracion);   // la canción del baile suena una sola vez
        if (animJugador != null && animJugador.HasState(0, Animator.StringToHash(animCelebrarJugador)))
            animJugador.CrossFade(animCelebrarJugador, 0.2f);
        Aplaudir(true);
        StartCoroutine(DejarDeAplaudir());
        StartCoroutine(AcercarCamara(acercarAlCelebrar, segundosCelebrar + 6f));
        yield return new WaitForSeconds(segundosCelebrar);

        Progreso.Marcar(ClaveCompletado);
        Progreso.CompletarCapitulo(3);
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- el premio (Dial)

    bool premioGirando, dialRecibido;

    IEnumerator EntregarDial()
    {
        OcultarDialogo();
        Transform plano = puntoCamaraPremio != null ? puntoCamaraPremio : puntoCamaraGeneral;
        if (plano != null) yield return MoverCamara(plano, duracionCamara);
        yield return HablaGuia(fraseLogro);
        yield return EsperarContinuar();
        yield return HablaGuia(fraseLogro2);
        yield return EsperarContinuar();
        OcultarDialogo();

        // el Dial sale pequeñito, crece, se ilumina y gira; la guía aplaude
        Aplaudir(true);
        Vector3 escalaFinal = premioDial.transform.localScale;
        if (escalaFinal == Vector3.zero) escalaFinal = Vector3.one;
        premioDial.transform.localScale = Vector3.zero;
        premioDial.SetActive(true);
        SonidosCap3.Premio();
        premioGirando = true;
        if (luzPremio != null) { luzPremio.gameObject.SetActive(true); luzPremio.intensity = 0f; }
        float x = 0f, dur = 1.1f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float p = Mathf.Clamp01(x / dur);
            float rebote = 1f + 0.18f * Mathf.Sin(p * Mathf.PI) * (1f - p);   // pop suave
            premioDial.transform.localScale = escalaFinal * Mathf.SmoothStep(0f, 1f, p) * rebote;
            if (luzPremio != null) luzPremio.intensity = Mathf.Lerp(0f, intensidadLuzPremio, p);
            yield return null;
        }
        premioDial.transform.localScale = escalaFinal;
        yield return new WaitForSeconds(1.8f);
        Aplaudir(false);

        // panel «¡Has ganado el Dial!» con su botón
        if (panelLogroDial != null)
        {
            panelLogroDial.gameObject.SetActive(true);
            panelLogroDial.alpha = 0f;
            VozGuia.Decir(vozPanelDial);
            yield return MostrarGrupo(panelLogroDial, true);
            if (botonRecibirDial != null)
            {
                dialRecibido = false;
                var latido = StartCoroutine(LatidoBoton(botonRecibirDial.transform));
                while (!dialRecibido) yield return null;
                VozGuia.Callar();
                StopCoroutine(latido);
                botonRecibirDial.transform.localScale = Vector3.one;
                var img = botonRecibirDial.GetComponent<Image>();
                if (img != null && spriteBotonRecibido != null) img.sprite = spriteBotonRecibido;
                yield return CinematicaDescensoCap3.PopBoton((RectTransform)botonRecibirDial.transform, 0.3f);
                yield return new WaitForSeconds(0.6f);
            }
            else yield return new WaitForSeconds(3f);
            yield return MostrarGrupo(panelLogroDial, false);
        }
        Progreso.Marcar(ClaveDial);

        Aplaudir(true);
        yield return HablaGuia(fraseDialTuyo, false);
        yield return EsperarContinuar();
        Aplaudir(false);
        yield return Decir(fraseDialUso);
        yield return HablaGuia(fraseDialAyuda);
        yield return EsperarContinuar();
        OcultarDialogo();

        // el Dial se guarda suavemente
        x = 0f;
        float luz0 = luzPremio != null ? luzPremio.intensity : 0f;
        while (x < 0.6f)
        {
            x += Time.deltaTime;
            float p = Mathf.SmoothStep(0f, 1f, x / 0.6f);
            premioDial.transform.localScale = Vector3.Lerp(escalaFinal, Vector3.zero, p);
            if (luzPremio != null) luzPremio.intensity = Mathf.Lerp(luz0, 0f, p);
            yield return null;
        }
        premioGirando = false;
        premioDial.SetActive(false);
        premioDial.transform.localScale = escalaFinal;
        if (luzPremio != null) luzPremio.gameObject.SetActive(false);
    }

    Coroutine aplauso;

    /// Cuando el jugador termina su baile, el guía deja de aplaudir (aunque ya esté la pantalla final).
    IEnumerator DejarDeAplaudir()
    {
        // el cambio al baile tarda un poco: primero se espera a que de verdad empiece
        for (float x = 0f; x < 4f && animJugador != null && animJugador.isActiveAndEnabled && !animJugador.GetCurrentAnimatorStateInfo(0).IsName(animCelebrarJugador); x += Time.deltaTime) yield return null;
        while (animJugador != null && animJugador.isActiveAndEnabled && animJugador.GetCurrentAnimatorStateInfo(0).IsName(animCelebrarJugador)
               && animJugador.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.97f) yield return null;
        Aplaudir(false);
    }

    void Aplaudir(bool si)
    {
        if (aplauso != null) { StopCoroutine(aplauso); aplauso = null; }
        if (animGuia == null || !animGuia.isActiveAndEnabled) return;
        if (si && animGuia.HasState(0, Animator.StringToHash(animAplaudirGuia))) aplauso = StartCoroutine(SeguirAplaudiendo());
        else if (!si) animGuia.CrossFade(animIdleGuia, 0.25f);
    }

    /// El clip de aplaudir vuelve solo a idle al terminar: se repite antes de que acabe.
    IEnumerator SeguirAplaudiendo()
    {
        animGuia.CrossFadeInFixedTime(animAplaudirGuia, 0.25f);
        while (true)
        {
            yield return null;
            if (animGuia == null || !animGuia.isActiveAndEnabled) yield break;
            if (animGuia.IsInTransition(0)) continue;
            var estado = animGuia.GetCurrentAnimatorStateInfo(0);
            if (!estado.IsName(animAplaudirGuia)) animGuia.CrossFadeInFixedTime(animAplaudirGuia, 0.25f);
            else if (estado.normalizedTime > 0.8f) animGuia.CrossFadeInFixedTime(animAplaudirGuia, 0.15f, 0, 0f);
        }
    }

    static IEnumerator LatidoBoton(Transform boton)
    {
        float t = 0f;
        while (true)
        {
            t += Time.deltaTime;
            boton.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(t * 4f));
            yield return null;
        }
    }

    // ---------------------------------------------------------------- la compuerta

    void CalcularApertura(bool inmediato)
    {
        // amenaza y atención abren la compuerta; la calma la cierra; nunca se cierra del todo
        float objetivo = Mathf.Clamp(0.15f + 0.45f * amenaza + 0.35f * atencion - 0.45f * calma, aperturaMinima, 1f);
        apertura = inmediato ? objetivo : Mathf.MoveTowards(apertura, objetivo, Time.deltaTime * 0.9f);
        volumen = inmediato ? apertura : Mathf.MoveTowards(volumen, apertura, Time.deltaTime * 0.6f);
        AplicarCompuerta();
    }

    void AplicarCompuerta()
    {
        float cierre = 1f - apertura;   // 0 = abierta, 1 = cerrada
        // las hojas tienen el pivote en el borde de afuera: se encogen hacia el marco al abrir
        float ancho = Mathf.Lerp(anchoHojaAbierta, 1f, cierre);
        if (hojaIzquierda != null) hojaIzquierda.localScale = new Vector3(escalaHojaIzq.x * ancho, escalaHojaIzq.y, escalaHojaIzq.z);
        if (hojaDerecha != null) hojaDerecha.localScale = new Vector3(escalaHojaDer.x * ancho, escalaHojaDer.y, escalaHojaDer.z);

        Color c = volumen <= limiteVerde ? colorVerde : (volumen <= limiteAmarillo ? Color.Lerp(colorVerde, colorAmarillo, (volumen - limiteVerde) / (limiteAmarillo - limiteVerde))
                                                                               : Color.Lerp(colorAmarillo, colorRojo, (volumen - limiteAmarillo) / (1f - limiteAmarillo)));
        if (matFoco != null)
        {
            matFoco.SetColor("_BaseColor", c);
            matFoco.SetColor("_EmissionColor", c * (1.2f + 1.6f * volumen));
        }
        if (luzFoco != null) { luzFoco.color = c; luzFoco.intensity = 6f + 26f * volumen; }
        if (rellenoVolumen != null) { rellenoVolumen.fillAmount = Mathf.Lerp(rellenoDesde, rellenoHasta, volumen); rellenoVolumen.color = c; }
        if (matLuzCompuerta != null) matLuzCompuerta.SetColor("_EmissionColor", Color.white * (0.6f + 2.5f * destelloCompuerta));
    }

    IEnumerator FlujoSenal()
    {
        while (flujoActivo)
        {
            if (puntoPie != null && puntoCompuerta != null && puntoCerebro != null)
                StartCoroutine(UnPulsoSubida());
            yield return new WaitForSeconds(intervaloPulsos);
        }
    }

    IEnumerator UnPulsoSubida()
    {
        var bola = CrearBola(colorSubida);
        Vector3 a = puntoPie.position, b = puntoCompuerta.position, c = puntoCerebro.position;
        // tramo 1: del pie a la compuerta
        yield return Viajar(bola.transform, a, b, Vector3.Distance(a, b) / velocidadPulso);
        if (bola == null) yield break;
        // la compuerta decide: pasa según lo abierta que esté
        if (Random.value <= apertura)
        {
            yield return Viajar(bola.transform, b, c, Vector3.Distance(b, c) / velocidadPulso);
        }
        else
        {
            // se queda en la compuerta y se apaga suave
            float x = 0f; Vector3 e = bola.transform.localScale;
            while (x < 0.35f && bola != null) { x += Time.deltaTime; bola.transform.localScale = e * (1f - x / 0.35f); yield return null; }
        }
        if (bola != null) Destroy(bola);
    }

    IEnumerator OrdenesDescendentes(int cantidad)
    {
        if (puntoCerebro == null || puntoCompuerta == null) yield break;
        for (int i = 0; i < cantidad; i++)
        {
            StartCoroutine(UnPulsoBajada());
            yield return new WaitForSeconds(0.25f);
        }
        yield return new WaitForSeconds(Vector3.Distance(puntoCerebro.position, puntoCompuerta.position) / (velocidadPulso * 0.8f) + 0.4f);
    }

    IEnumerator UnPulsoBajada()
    {
        var bola = CrearBola(colorBajada);
        Vector3 c = puntoCerebro.position + Vector3.up * 1.4f, b = puntoCompuerta.position + Vector3.up * 1.4f;
        yield return Viajar(bola.transform, c, b, Vector3.Distance(b, c) / (velocidadPulso * 0.8f));
        StartCoroutine(DestelloCompuerta());
        if (bola != null) Destroy(bola);
    }

    IEnumerator DestelloCompuerta()
    {
        destelloCompuerta = 1f;
        while (destelloCompuerta > 0f) { destelloCompuerta = Mathf.MoveTowards(destelloCompuerta, 0f, Time.deltaTime * 2f); yield return null; }
    }

    GameObject CrearBola(Color color)
    {
        var bola = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(bola.GetComponent<Collider>());
        bola.name = "Pulso";
        bola.transform.SetParent(escenario != null ? escenario.transform : transform, true);
        bola.transform.localScale = Vector3.one * tamanoPulso;
        var r = bola.GetComponent<Renderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (materialPulso != null)
        {
            r.material = new Material(materialPulso);
            if (r.material.HasProperty("_BaseColor")) r.material.SetColor("_BaseColor", color);
            if (r.material.HasProperty("_EmissionColor")) { r.material.EnableKeyword("_EMISSION"); r.material.SetColor("_EmissionColor", color * 2.2f); }
        }
        return bola;
    }

    static IEnumerator Viajar(Transform t, Vector3 desde, Vector3 hasta, float duracion)
    {
        float x = 0f;
        while (x < duracion && t != null)
        {
            x += Time.deltaTime;
            t.position = Vector3.Lerp(desde, hasta, Mathf.Clamp01(x / duracion));
            yield return null;
        }
        if (t != null) t.position = hasta;
    }

    // ---------------------------------------------------------------- respiración y barras

    IEnumerator Respirar()
    {
        // se deja listo (tamaño y dibujo) antes de aparecer, para que no salte al empezar
        if (circuloRespira != null) circuloRespira.localScale = Vector3.one * 0.7f;
        if (imagenRespira != null && spriteTomaAire != null) imagenRespira.sprite = spriteTomaAire;
        yield return MostrarGrupo(grupoRespira, true);
        float calmaDesde = calma;
        int pasos = Mathf.Max(1, respiraciones) * 2;
        for (int i = 0; i < pasos; i++)
        {
            bool inhalar = i % 2 == 0;
            if (imagenRespira != null && spriteTomaAire != null && spriteSueltaAire != null)
            {
                imagenRespira.sprite = inhalar ? spriteTomaAire : spriteSueltaAire;
                if (textoRespira != null) textoRespira.gameObject.SetActive(false);
            }
            else if (textoRespira != null) textoRespira.text = inhalar ? "Toma aire" : "Suelta el aire";
            float dur = inhalar ? segundosInhalar : segundosExhalar;
            float x = 0f;
            while (x < dur)
            {
                x += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, x / dur);
                if (circuloRespira != null) circuloRespira.localScale = Vector3.one * (inhalar ? Mathf.Lerp(0.7f, 1.3f, k) : Mathf.Lerp(1.3f, 0.7f, k));
                // la calma sube durante cada exhalación
                if (!inhalar)
                {
                    float avance = (i / 2 + k) / Mathf.Max(1, respiraciones);
                    calma = Mathf.Lerp(calmaDesde, calmaTrasRespirar, avance);
                    ActualizarBarrasSinAviso();
                }
                yield return null;
            }
        }
        calma = calmaTrasRespirar;
        ActualizarBarrasSinAviso();
        yield return MostrarGrupo(grupoRespira, false);
    }

    IEnumerator EsperarZonaVerde()
    {
        // la manito enseña una barra a la vez, con calma: amenaza, atención y por último subir la calma
        yield return new WaitForSeconds(0.6f);
        float enVerde = 0f;
        Slider actual = null;
        while (enVerde < 0.4f)
        {
            bool amenazaLista = amenaza <= 0.3f, atencionLista = atencion <= 0.3f, calmaLista = calma >= calmaLlena;
            enVerde = amenazaLista && atencionLista && calmaLista && volumen <= limiteVerde ? enVerde + Time.deltaTime : 0f;

            Slider siguiente = !amenazaLista ? barraAmenaza : !atencionLista ? barraAtencion : !calmaLista ? barraCalma : null;
            if (siguiente != actual)
            {
                // terminó una barra: la manito se va, espera un momento y pasa a la siguiente
                // (después de la última no espera, para que no parezca que se trabó)
                if (actual != null)
                {
                    QuitarManito();
                    if (siguiente != null) yield return new WaitForSeconds(pausaEntreBarras);
                    actual = null;
                    continue;
                }
                actual = siguiente;
                if (actual != null) SenalarBarra(actual, actual == barraCalma);
            }
            yield return null;
        }
        QuitarManito();
    }

    void ActualizarBarrasSinAviso()
    {
        if (barraCalma != null) barraCalma.SetValueWithoutNotify(calma);
        if (barraAmenaza != null) barraAmenaza.SetValueWithoutNotify(amenaza);
        if (barraAtencion != null) barraAtencion.SetValueWithoutNotify(atencion);
    }

    void Update()
    {
        if (!activo) return;
        if (premioGirando && premioDial != null) premioDial.transform.Rotate(Vector3.up, velocidadGiroPremio * Time.deltaTime, Space.World);
        CalcularApertura(false);
    }

    // después de mover la cámara, para que la manito no tiemble al seguir la bolita
    void LateUpdate()
    {
        if (!activo) return;
        ActualizarManito();
    }

    // ---------------------------------------------------------------- manito

    void SenalarMundo(Transform objetivo) { modoManito = ModoManito.Mundo; manitoObjetivoMundo = objetivo; }
    void SenalarBarra(Slider barra, bool subir = false) { modoManito = ModoManito.Barra; manitoBarra = barra; manitoSube = subir; }
    void SenalarInterfaz(RectTransform objetivo) { modoManito = ModoManito.Interfaz; manitoObjetivoUI = objetivo; }
    void QuitarManito() { modoManito = ModoManito.Nada; }

    void ActualizarManito()
    {
        if (manito == null) return;
        var grupo = manito.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = manito.gameObject.AddComponent<CanvasGroup>();
        grupo.blocksRaycasts = false;
        bool ver = modoManito != ModoManito.Nada;
        if (ver && !manito.gameObject.activeSelf) { manito.gameObject.SetActive(true); grupo.alpha = 0f; }
        grupo.alpha = Mathf.MoveTowards(grupo.alpha, ver ? 1f : 0f, Time.deltaTime * 3f);
        if (!ver && grupo.alpha <= 0f) { manito.gameObject.SetActive(false); return; }
        if (!ver) return;

        Vector2 pantalla = Vector2.zero;
        float t = Time.time;
        // en las barras apunta hacia abajo; al volumen y a la compuerta apunta hacia la derecha
        manito.localRotation = Quaternion.Euler(0f, 0f, modoManito == ModoManito.Barra ? 0f : 90f);
        // junto a la compuerta la manito va un poco más pequeña para caber en celular
        manito.localScale = Vector3.one * (modoManito == ModoManito.Mundo ? 0.8f : 1f);
        if (modoManito == ModoManito.Interfaz && manitoObjetivoUI != null)
        {
            // a la izquierda del objetivo, a media altura, moviéndose hacia él
            Vector3[] esquinas = new Vector3[4];
            manitoObjetivoUI.GetWorldCorners(esquinas);
            Vector3 izquierdaMedio = (esquinas[0] + esquinas[1]) * 0.5f;
            pantalla = RectTransformUtility.WorldToScreenPoint(CamaraUI(), izquierdaMedio);
            pantalla.x -= Screen.height * (0.025f + 0.015f * Mathf.Sin(t * 5f));
        }
        else if (modoManito == ModoManito.Mundo && manitoObjetivoMundo != null && camara != null)
        {
            // a la izquierda de la compuerta, a media altura, moviéndose hacia ella
            Vector3 punto = manitoObjetivoMundo.position - camara.transform.right * separacionManitoCompuerta
                          + Vector3.up * alturaManitoCompuerta;
            pantalla = camara.WorldToScreenPoint(punto);
            pantalla.x -= Screen.height * (0.015f + 0.015f * Mathf.Sin(t * 5f));
        }
        else if (modoManito == ModoManito.Barra && manitoBarra != null && manitoBarra.handleRect != null)
        {
            // el dedo toca el mango y se desliza: a la izquierda para bajar, a la derecha para subir
            Vector3 mango = manitoBarra.handleRect.position;
            pantalla = RectTransformUtility.WorldToScreenPoint(CamaraUI(), mango);
            float ida = Mathf.Repeat(t * 0.7f, 1f);
            pantalla.x += (manitoSube ? 1f : -1f) * Screen.height * 0.18f * Mathf.SmoothStep(0f, 1f, ida);
        }
        var padre = (RectTransform)manito.parent;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, pantalla, CamaraUI(), out Vector2 local);
        // que la manito nunca se salga de la pantalla (celular)
        Rect zona = padre.rect;
        Vector2 tam = Vector2.Scale(manito.rect.size, manito.localScale);
        local.x = Mathf.Clamp(local.x, zona.xMin + tam.x * manito.pivot.x, zona.xMax - tam.x * (1f - manito.pivot.x));
        local.y = Mathf.Clamp(local.y, zona.yMin + tam.y * manito.pivot.y, zona.yMax - tam.y * (1f - manito.pivot.y));
        manito.anchoredPosition = local;
    }

    // ---------------------------------------------------------------- preparación

    void PrepararUI()
    {
        if (botonContinuar != null) botonContinuar.onClick.AddListener(PulsarContinuar);
        if (botonA != null) botonA.onClick.AddListener(() => { if (activo && eleccion == 0) { eleccion = 1; SonidosCap3.Click(); } });
        if (botonB != null) botonB.onClick.AddListener(() => { if (activo && eleccion == 0) { eleccion = 2; SonidosCap3.Click(); } });
        if (botonRecibirDial != null) botonRecibirDial.onClick.AddListener(() => { if (activo) dialRecibido = true; });
        if (premioDial != null) premioDial.SetActive(false);
        if (luzPremio != null) luzPremio.gameObject.SetActive(false);
        if (panelLogroDial != null) { panelLogroDial.alpha = 0f; panelLogroDial.blocksRaycasts = false; panelLogroDial.gameObject.SetActive(false); }
        if (barraCalma != null) barraCalma.onValueChanged.AddListener(v => calma = v);
        if (barraAmenaza != null) barraAmenaza.onValueChanged.AddListener(v => amenaza = v);
        if (barraAtencion != null) barraAtencion.onValueChanged.AddListener(v => atencion = v);
        if (textoNombre != null) { colorEtiquetaGuia = textoNombre.color; alineacionEtiquetaGuia = textoNombre.horizontalAlignment; posEtiquetaGuia = textoNombre.rectTransform.anchoredPosition; }
        foreach (var g in new[] { grupoPrediccion, grupoVolumen, filaCalma, filaAmenaza, filaAtencion, grupoRespira, avisoPerilla })
            if (g != null) { g.alpha = 0f; g.blocksRaycasts = false; g.gameObject.SetActive(false); }
        if (manito != null) manito.gameObject.SetActive(false);
    }

    void PrepararEscena()
    {
        if (hojaIzquierda != null) escalaHojaIzq = hojaIzquierda.localScale;
        if (hojaDerecha != null) escalaHojaDer = hojaDerecha.localScale;
        if (focoAlarma != null) { matFoco = focoAlarma.material; matFoco.EnableKeyword("_EMISSION"); }
        if (luzCompuerta != null) { matLuzCompuerta = luzCompuerta.material; matLuzCompuerta.EnableKeyword("_EMISSION"); }
    }

    void AplicarFondo()
    {
        if (camara != null) { camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = colorFondo; }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorFondo;
        RenderSettings.fogDensity = neblina;
    }

    Camera CamaraUI()
    {
        if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay) return null;
        return canvas.worldCamera;
    }

    IEnumerator MostrarGrupo(CanvasGroup g, bool mostrar)
    {
        if (g == null) yield break;
        if (mostrar) g.gameObject.SetActive(true);
        float desde = g.alpha, hasta = mostrar ? 1f : 0f, x = 0f, dur = mostrar ? 0.6f : 0.4f;
        while (x < dur)
        {
            x += Time.deltaTime;
            g.alpha = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / dur));
            yield return null;
        }
        g.alpha = hasta;
        g.blocksRaycasts = mostrar;
        g.interactable = mostrar;
        if (!mostrar) g.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------------- personajes

    void ColocarPersonajes()
    {
        if (jugador != null && puntoJugador != null) { jugador.transform.position = puntoJugador.position; MirarAlPuente(jugador.transform); }
        if (guia != null)
        {
            guia.gameObject.SetActive(true);
            if (puntoGuia != null) { guia.position = puntoGuia.position; MirarAlPuente(guia); }
        }
        ReproducirYa(animJugador, animIdleJugador);
        ReproducirYa(animGuia, animIdleGuia);
    }

    // Mira de frente al puente, apenas girado hacia la compuerta.
    void MirarAlPuente(Transform t)
    {
        if (mirarHacia == null) return;
        Vector3 p = t.position;
        Vector3 objetivo = new Vector3(Mathf.Lerp(p.x, mirarHacia.position.x, 0.25f), p.y, mirarHacia.position.z);
        Vector3 dir = objetivo - p;
        if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.LookRotation(dir);
    }

    static void MirarA(Transform t, Transform objetivo)
    {
        if (objetivo == null) return;
        Vector3 dir = objetivo.position - t.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.LookRotation(dir);
    }

    void Senalar()
    {
        if (animGuia != null && animGuia.isActiveAndEnabled && animGuia.HasState(0, Animator.StringToHash(animSenalarGuia)))
            StartCoroutine(AnimarYVolver(animGuia, animSenalarGuia, animIdleGuia, 3.4f));
    }

    static IEnumerator AnimarYVolver(Animator anim, string estado, string vuelta, float duracion)
    {
        anim.CrossFade(estado, 0.25f);
        yield return new WaitForSeconds(duracion);
        if (anim != null && anim.isActiveAndEnabled) anim.CrossFade(vuelta, 0.4f);
    }

    static bool TieneParametro(Animator anim, string nombre)
    {
        foreach (var p in anim.parameters) if (p.name == nombre) return true;
        return false;
    }

    // ---------------------------------------------------------------- cámara

    // la cámara avanza despacio hacia donde mira (sin girar)
    IEnumerator AcercarCamara(float distancia, float duracion)
    {
        if (camara == null || distancia <= 0f) yield break;
        Vector3 desde = camara.transform.position;
        Vector3 hasta = desde + camara.transform.forward * distancia;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            camara.transform.position = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracion));
            yield return null;
        }
        camara.transform.position = hasta;
    }

    IEnumerator MoverCamara(Transform destino, float duracion)
    {
        if (camara == null || destino == null) yield break;
        Vector3 p0 = camara.transform.position;
        Quaternion r0 = camara.transform.rotation;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duracion);
            camara.transform.SetPositionAndRotation(Vector3.Lerp(p0, destino.position, k), Quaternion.Slerp(r0, destino.rotation, k));
            yield return null;
        }
        camara.transform.SetPositionAndRotation(destino.position, destino.rotation);
    }

    // ---------------------------------------------------------------- diálogo (igual que los otros tramos)

    IEnumerator HablaGuia(string frase, bool gesticular = true)
    {
        if (gesticular) GuiaHablando(true);
        yield return Escribir("GUÍA", frase);
        GuiaHablando(false);
    }

    void GuiaHablando(bool hablando)
    {
        if (animGuia == null || !animGuia.isActiveAndEnabled) return;
        if (TieneParametro(animGuia, "Hablando")) animGuia.SetBool("Hablando", hablando);
    }

    IEnumerator Escribir(string nombre, string frase)
    {
        if (panelDialogo == null || textoDialogo == null) yield break;
        panelDialogo.SetActive(true);
        var grupoPanel = panelDialogo.GetComponent<CanvasGroup>();
        if (grupoPanel != null) grupoPanel.alpha = 1f;
        continuarPulsado = false;
        bool conBoton = !sinContinuar;
        sinContinuar = false;
        MostrarContinuar(conBoton && !RitmoDialogo.Automatico);   // en automático sale al terminar, y solo si hace falta
        bool conVoz = nombre == "GUÍA" && VozGuia.Decir(frase);
        if (!conVoz) VozGuia.Callar();
        RitmoDialogo.Empezar(frase, conVoz, textoDialogo);
        if (textoNombre != null)
        {
            textoNombre.text = nombre;
            textoNombre.color = colorEtiquetaGuia;
            textoNombre.horizontalAlignment = alineacionEtiquetaGuia;
            textoNombre.rectTransform.anchoredPosition = posEtiquetaGuia;
        }
        string texto = PalabrasResaltadas.Aplicar(frase.Replace("{nombre}", Progreso.NombreJugador).Replace("{o}", Progreso.Avatar == 2 ? "a" : "o"));
        textoDialogo.text = texto;
        textoDialogo.maxVisibleCharacters = 0;
        textoDialogo.ForceMeshUpdate();
        int total = textoDialogo.textInfo.characterCount;   // sin contar las etiquetas de color
        for (int i = 1; i <= total && !continuarPulsado && !RitmoDialogo.Saltado; i++)
        {
            textoDialogo.maxVisibleCharacters = i;
            yield return new WaitForSeconds(velocidadEscritura);
        }
        textoDialogo.maxVisibleCharacters = total;
    }

    // dice la frase y espera Continuar; si la frase está vacía (se quitó en el Inspector) se salta
    IEnumerator Decir(string frase, bool gesticular = true)
    {
        if (string.IsNullOrWhiteSpace(frase)) yield break;
        yield return HablaGuia(frase, gesticular);
        yield return EsperarContinuar();
    }

    IEnumerator EsperarContinuar()
    {
        if (botonContinuar == null) { yield return new WaitForSeconds(2.5f); yield break; }
        if (RitmoDialogo.Automatico)
        {
            yield return RitmoDialogo.Esperar();
            if (!RitmoDialogo.ConBoton) { VozGuia.Callar(); yield break; }   // sigue solo, como una película
        }
        if (!botonContinuar.gameObject.activeSelf) { continuarPulsado = false; MostrarContinuar(true); }
        RitmoDialogo.Llamar(botonContinuar);
        while (!continuarPulsado) yield return null;
        VozGuia.Callar();
        RitmoDialogo.Quieto(botonContinuar);
        var imagen = botonContinuar.GetComponent<Image>();
        Sprite original = imagen != null ? imagen.sprite : null;
        if (imagen != null && spriteCheck != null) imagen.sprite = spriteCheck;
        yield return CinematicaDescensoCap3.PopBoton((RectTransform)botonContinuar.transform, 0.3f);
        yield return new WaitForSeconds(0.35f);
        botonContinuar.gameObject.SetActive(false);
        if (imagen != null) imagen.sprite = original;
        continuarPulsado = false;
    }

    void MostrarContinuar(bool mostrar)
    {
        if (botonContinuar == null) return;
        if (!mostrar) { botonContinuar.gameObject.SetActive(false); return; }
        if (botonContinuar.gameObject.activeSelf) return;
        botonContinuar.transform.localScale = Vector3.one;
        botonContinuar.gameObject.SetActive(true);
        StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonContinuar.gameObject, 0.5f));
    }

    void PulsarContinuar() { if (activo) continuarPulsado = true; }

    void OcultarDialogo()
    {
        if (panelDialogo != null) panelDialogo.SetActive(false);
    }

    IEnumerator DesvanecerDialogo(float duracion)
    {
        if (panelDialogo == null || !panelDialogo.activeSelf) yield break;
        var grupo = panelDialogo.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = panelDialogo.AddComponent<CanvasGroup>();
        float t = 0f;
        while (t < duracion && panelDialogo.activeSelf)
        {
            t += Time.deltaTime;
            grupo.alpha = 1f - Mathf.Clamp01(t / duracion);
            yield return null;
        }
        panelDialogo.SetActive(false);
        grupo.alpha = 1f;
    }

    // ---------------------------------------------------------------- ayudas

    static IEnumerator Aparecer(Transform t, Vector3 escala, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / duracion);
            t.localScale = escala * Mathf.SmoothStep(0.6f, 1f, k) * (1f + 0.1f * Mathf.Sin(k * Mathf.PI));
            yield return null;
        }
        t.localScale = escala;
    }

    static IEnumerator Fundir(CanvasGroup grupo, float desde, float hasta, float duracion)
    {
        if (grupo == null) yield break;
        grupo.gameObject.SetActive(true);
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        grupo.alpha = hasta;
        grupo.blocksRaycasts = false;
    }

    static void ReproducirYa(Animator anim, string estado)
    {
        if (anim != null && anim.isActiveAndEnabled) anim.Play(estado, 0, 0f);
    }
}
