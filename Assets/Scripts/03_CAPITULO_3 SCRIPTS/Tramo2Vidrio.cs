using System;
using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Capítulo 3 · Tramo 2 "El vidrio".
/// 1. El jugador camina y pisa un vidrio: aparece su cuerpo por dentro, el nervio del pie se pone rojo
///    y los pulsos suben rápido hasta la cabeza. La barra de alarma sube y el ambiente se tiñe de rojo.
/// 2. Decisión: A "Retiro el vidrio" / B "Intento seguir y aguantar" (B no castiga: la alarma sigue alta y se vuelve a preguntar).
/// 3. Minijuego: primer plano del pie; mantener presionado el vidrio y arrastrarlo hacia arriba.
///    Con un solo toque también sale (no se dice, pero así nadie se queda atascado).
///    La barra NO premia la velocidad: mientras el vidrio sigue, se queda alta; al quitarlo baja poco a poco.
/// 4. Todo vuelve de rojo a azul (reposo) y el Guía deja la pregunta del capítulo 4.
/// Se inicia con Iniciar() (evento "Al Terminar" del Tramo 1).
/// </summary>
public class Tramo2Vidrio : MonoBehaviour
{
    [Header("Sonido")]
    [Tooltip("Suena al pisar el vidrio, cuando la alarma empieza")]
    public AudioClip musicaAlarma;
    [Tooltip("Vuelve al retirar el vidrio, mientras la alarma baja")]
    public AudioClip musicaCalma;
    public AudioClip sonidoVidrio;

    [Header("Ritmo entre escenas")]
    [Tooltip("Pausa al terminar el tramo, antes de pasar a la siguiente escena")]
    public float esperaAntesDeCambiar = 2f;
    [Tooltip("Cuánto se queda en negro al llegar, antes de mostrar el pasillo")]
    public float esperaEnNegro = 1f;

    [Header("Personajes")]
    public GameObject avatarHombre;
    public GameObject avatarMujer;
    public Transform guia;
    public Animator animGuia;
    [Tooltip("Dónde quedan los personajes (el jugador a la izquierda del punto y el Guía a la derecha)")]
    public Transform puntoPersonajes;
    public Vector3 separacionPersonajes = new Vector3(1.55f, 0f, 0f);
    [Tooltip("Hacia dónde mira el Guía")]
    public Transform mirarHacia;
    [Tooltip("Hacia dónde mira el jugador después de pisar (normalmente la figura)")]
    public Transform mirarJugadorHacia;
    [Tooltip("Desde dónde entra caminando el jugador")]
    public Transform inicioCaminata;
    public float velocidadCaminar = 0.85f;
    [Tooltip("El Guía no aparece en este tramo: acompaña solo con su voz (vuelve al terminar)")]
    public bool ocultarGuia = true;
    [Tooltip("Cámara que sigue al jugador al caminar: (derecha, arriba, atrás) respecto a su dirección")]
    public Vector3 offsetSeguir = new Vector3(1.4f, 1.6f, -3.4f);
    [Tooltip("A esta distancia del vidrio la cámara se adelanta para mostrar la pisada")]
    public float distanciaPlanoPisada = 2.4f;
    [Tooltip("Etiqueta del jugador en el diálogo")]
    public string etiquetaJugador = "TÚ";
    public Color colorEtiquetaJugador = new Color(1f, 0.87f, 0.52f);
    [Tooltip("Corrimiento del texto \"TÚ\" dentro de la casilla del nombre (x derecha, y arriba).")]
    public Vector2 offsetEtiquetaJugador = new Vector2(18f, 2f);
    public string animIdleJugador = "Happy Idle";
    public string animIdleGuia = "Fishing Idle";
    public string animCaminar = "Walking";
    public string animGolpe = "Getting Hit";

    [Header("Escenario")]
    public GameObject escenario;
    [Tooltip("Cosas del tramo anterior que se apagan al empezar (ej. el escenario del Tramo 1)")]
    public GameObject[] ocultarAlEmpezar;
    public Color colorCalma = new Color(0.06f, 0.08f, 0.18f);
    public Color colorAlarma = new Color(0.24f, 0.05f, 0.09f);
    public float neblina = 0.016f;
    [Tooltip("Luz roja que se enciende con la alarma")]
    public Light luzAlarma;
    public float intensidadLuzAlarma = 6f;

    [Header("Cámara")]
    public Camera camara;
    [Tooltip("Plano del cuerpo por dentro (la cámara gira hacia aquí después de pisar)")]
    public Transform puntoCamara;
    [Tooltip("Opcional: primer plano del pie fijo. Si está vacío se calcula solo junto al pie del jugador.")]
    public Transform puntoCamaraPie;
    [Tooltip("Qué tan lejos queda la cámara del pie (metros)")]
    public float distanciaCamaraPie = 1.5f;
    [Tooltip("Qué tan lejos queda la cámara del cerebro al empezar la bajada")]
    public float distanciaCamaraCerebro = 2.6f;
    [Tooltip("Segundos que tarda la cámara en bajar del cerebro al vidrio")]
    public float duracionBajada = 4f;
    [Tooltip("Manito (UI) que señala la barra cuando el Guía la explica")]
    public RectTransform manitoBarra;
    [Tooltip("Lento, para que la escena respire")]
    public float duracionCamara = 2.4f;
    [Tooltip("Segundos mirando el cuerpo antes de que hable el Guía")]
    public float pausaCuerpo = 0.6f;

    [Header("Cuerpo por dentro")]
    [Tooltip("Figura del cuerpo (aparece al pisar el vidrio)")]
    public Transform figura;
    [Tooltip("Nervios que se encienden con la alarma (pie y columna-cabeza)")]
    public Renderer[] nerviosAlarma;
    [Tooltip("Pulsos del pie y de la columna (empiezan apagados)")]
    public PulsosRedNervios[] pulsosAlarma;
    [Tooltip("Base para el brillo de los nervios (se copia y se tiñe por código)")]
    public Material materialBrilloBase;
    [Tooltip("Base para las bolitas (se copia y se tiñe por código)")]
    public Material materialPulsoBase;
    public Color colorNervioAlarma = new Color(1f, 0.32f, 0.30f);
    public Color colorNervioCalma = new Color(0.55f, 0.95f, 1f);
    public Color colorPulsoAlarma = new Color(1f, 0.55f, 0.45f);
    public Color colorPulsoCalma = new Color(0.85f, 0.97f, 1f);
    public float velocidadPulsosAlarma = 4f;
    public float velocidadPulsosCalma = 0.9f;
    [Tooltip("Brillo suave sobre el cerebro (sprite): rojo con la alarma, azul en reposo")]
    public SpriteRenderer brilloCerebro;
    [Tooltip("Destello rojo de pantalla completa al pisar el vidrio")]
    public CanvasGroup destello;

    [Header("Vidrio")]
    [Tooltip("Vidrio en el suelo, donde el jugador lo pisa")]
    public GameObject vidrioSuelo;
    [Tooltip("Vidrio que queda clavado en el pie del jugador (se pega al hueso del pie al pisar)")]
    public Transform vidrioPie;
    [Tooltip("Tamaño del vidrio en el pie del jugador")]
    public float escalaVidrioPie = 1.1f;
    [Tooltip("Zona para agarrar el vidrio (más grande que el vidrio, fácil en celular)")]
    public Collider zonaVidrio;
    [Tooltip("Cuánto hay que subir el vidrio (en metros) para sacarlo")]
    public float distanciaSacar = 0.22f;
    [Tooltip("Manito 'mantén y arrastra' (sprite en el mundo)")]
    public SpriteRenderer manitoArrastre;
    public float esperaAyuda = 5f;

    [Header("Actividad (barra)")]
    [Range(0, 1)] public float actividadAlarma = 0.85f;
    [Range(0, 1)] public float actividadReposo = 0.12f;
    [Tooltip("Qué tan rápido sube la actividad (por segundo)")]
    public float subida = 0.35f;
    [Tooltip("Qué tan rápido baja: lento, para mostrar que vuelve poco a poco")]
    public float bajada = 0.11f;

    [Header("UI (la misma del capítulo)")]
    public CanvasGroup fundidoNegro;
    public GameObject panelDialogo;
    public TMP_Text textoNombre;
    public TMP_Text textoDialogo;
    public Button botonContinuar;
    public Sprite spriteCheck;
    public GameObject panelRespuestas;
    public TMP_Text textoPregunta;
    public Button[] botonesRespuesta;
    public TMP_Text[] textosRespuesta;
    public GameObject[] checksRespuesta;
    public Button botonConfirmar;
    [Tooltip("Barra de alarma (arriba)")]
    public CanvasGroup barraAlarma;
    public Image rellenoBarra;
    public RectTransform iconoAlarma;
    public Color colorBarraCalma = new Color(0.45f, 0.85f, 1f);
    public Color colorBarraAlarma = new Color(1f, 0.38f, 0.36f);

    [Header("Frases ({nombre} = nombre del jugador, {o} = o/a según el avatar)")]
    [TextArea] public string fraseCaminar = "Sigamos caminando por tu cuerpo.";
    [TextArea] public string fraseAy = "¡Ay! ¡Pisé un vidrio!";
    [TextArea] public string fraseNervios = "Mira tu cuerpo por dentro: tus nervios llevan el aviso del pie hasta el cerebro.";
    [TextArea] public string fraseBarra = "Esta barra muestra qué tan fuerte suena la alarma.";
    [TextArea] public string pregunta = "¿Qué haces?";
    public string respuestaA = "Retiro el vidrio.";
    public string respuestaB = "Intento seguir y aguantar.";
    [TextArea] public string fraseRespuestaB = "Aguantar no quita el peligro: la alarma sigue sonando fuerte.";
    [TextArea] public string fraseOtraVez = "Mientras el vidrio siga ahí, la alarma no baja.";
    [TextArea] public string fraseSacar = "Mantén presionado el vidrio y arrástralo hacia arriba.";
    [TextArea] public string fraseReposo = "Sin el vidrio, la alarma baja poco a poco hasta calmarse.";
    [TextArea] public string fraseAgudo = "Esto es dolor agudo: hay una causa presente.";
    [Tooltip("La pregunta que queda abierta al cerrar el tramo (el Tramo 3 empieza a responderla con el umbral).")]
    [TextArea] public string fraseCapitulo4 = "Pero… ¿y si el vidrio ya no estuviera y la alarma siguiera sonando?";
    [TextArea] public string fraseReflexion = "Te dejo esta pregunta para que la pienses.";

    [Header("Tiempos")]
    public float duracionFundido = 1f;
    public float velocidadEscritura = 0.035f;

    [Header("Al terminar (ej: empezar el Tramo 3)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Salta la cinemática y el Tramo 1, y empieza este tramo apenas se da Play.")]
    public bool probarDirecto = false;
    public CinematicaDescensoCap3 cinematica;
    public Tramo1RedEncendida tramo1;
    [Tooltip("Repetir el tramo aunque ya se haya completado.")]
    public bool repetirSiempreEnEditor = true;

    public const string ClaveCompletado = "Cap3_Tramo2_Completado";

    GameObject jugador;
    Animator animJugador;
    bool sinContinuar;   // la próxima frase se dice sin botón Continuar (pasa sola)
    bool continuarPulsado, iniciado, confirmado, activo;
    int opcionElegida = -1;
    bool aguantarVisto;
    float actividad, objetivoActividad;
    Material brillo, pulso;
    Vector3 escalaFigura = Vector3.one;

    // minijuego
    bool sacando, agarrado, vidrioFuera;
    float subidaVidrio, ultimoToque, pantallaInicio;
    bool saleSolo;
    Vector3 localVidrio;
    Color colorEtiquetaGuia = Color.white;
    HorizontalAlignmentOptions alineacionEtiquetaGuia = HorizontalAlignmentOptions.Left;
    Vector2 posEtiquetaGuia;

    void Awake()
    {
#if UNITY_EDITOR
        if (probarDirecto)
        {
            if (cinematica != null) cinematica.enabled = false;
            if (tramo1 != null) tramo1.enabled = false;
        }
#endif
    }

    void Start()
    {
        jugador = Progreso.Avatar == 2 ? avatarMujer : avatarHombre;
        animJugador = jugador != null ? jugador.GetComponent<Animator>() : null;
        PrepararUI();
        PrepararCuerpo();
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

    /// <summary>Empieza el tramo (se conecta al "Al Terminar" del Tramo 1).</summary>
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

    // ---------------------------------------------------------------- secuencia

    IEnumerator Secuencia()
    {
        // 1. Fundido al pasillo: el jugador camina solo, despacio, y la cámara lo sigue
        SonidosCap3.Whoosh();
        yield return Fundir(fundidoNegro, fundidoNegro != null ? fundidoNegro.alpha : 0f, 1f, duracionFundido);
        foreach (var g in ocultarAlEmpezar) if (g != null) g.SetActive(false);
        if (escenario != null) escenario.SetActive(true);
        activo = true;
        actividad = objetivoActividad = 0f;
        AplicarActividad();
        if (figura != null) figura.gameObject.SetActive(false);
        if (vidrioSuelo != null) vidrioSuelo.SetActive(true);
        if (vidrioPie != null) vidrioPie.gameObject.SetActive(false);
        bool guiaVisible = guia != null && guia.gameObject.activeSelf;
        if (ocultarGuia && guia != null) guia.gameObject.SetActive(false);   // el Guía acompaña solo con su voz

        Vector3 destino = puntoPersonajes.position;
        bool raizOriginal = animJugador != null && animJugador.applyRootMotion;
        if (animJugador != null) animJugador.applyRootMotion = false;   // la caminata la mueve el script
        if (jugador != null && inicioCaminata != null)
        {
            jugador.transform.position = inicioCaminata.position;
            MirarA(jugador.transform, destino);
        }
        ReproducirYa(animJugador, animCaminar);
        Caminando(true);   // el animador vuelve a idle si el bool "Walking" está apagado
        if (camara != null) camara.gameObject.SetActive(true);
        SeguirJugador(1f);
        yield return new WaitForSeconds(esperaEnNegro);   // un momento en negro: el cambio de lugar no es de golpe
        yield return Fundir(fundidoNegro, 1f, 0f, duracionFundido);

        sinContinuar = true;   // se dice mientras camina
        StartCoroutine(HablaGuia(fraseCaminar));
        if (jugador != null)
        {
            bool planoPisada = false;
            while (Vector3.Distance(jugador.transform.position, destino) > 0.02f)
            {
                // Los últimos pasos antes del vidrio son más lentos y suaves
                float falta = Vector3.Distance(jugador.transform.position, destino);
                float ritmo = Mathf.Lerp(0.55f, 1f, Mathf.InverseLerp(0f, 1.5f, falta));
                if (animJugador != null) animJugador.speed = Mathf.Lerp(0.75f, 1f, Mathf.InverseLerp(0.55f, 1f, ritmo));
                jugador.transform.position = Vector3.MoveTowards(jugador.transform.position, destino, velocidadCaminar * ritmo * Time.deltaTime);
                // Cerca del vidrio la cámara se adelanta despacio para que se vea bien la pisada
                if (!planoPisada && falta < distanciaPlanoPisada)
                {
                    planoPisada = true;
                    StartCoroutine(OrbitarCamara(PlanoPisada(destino), 1.3f * distanciaPlanoPisada / Mathf.Max(0.1f, velocidadCaminar)));
                }
                if (!planoPisada) SeguirJugador(Time.deltaTime * 1.5f);   // suave, sin tirones
                yield return null;
            }
        }
        if (animJugador != null) animJugador.speed = 1f;
        yield return VozGuia.EsperarFin();   // el guía termina su frase antes de pisar el vidrio
        OcultarDialogo();

        // 2. Pisa el vidrio: destello rojo, "¡Ay!" y la alarma empieza a subir
        CinematicaDescensoCap3.Sonido(sonidoVidrio);
        CinematicaDescensoCap3.Musica(musicaAlarma);
        if (vidrioSuelo != null) vidrioSuelo.SetActive(false);
        if (animJugador != null && animJugador.isActiveAndEnabled) animJugador.CrossFade(animGolpe, 0.15f);
        Caminando(false);
        StartCoroutine(Destello());
        yield return new WaitForSeconds(0.35f);
        objetivoActividad = actividadAlarma;
        StartCoroutine(Fundir(barraAlarma, 0f, 1f, 0.8f));
        yield return Escribir(NombreJugador(), fraseAy);
        yield return EsperarContinuar();
        OcultarDialogo();

        // 3. Aparece el cuerpo por dentro: la cámara se acerca al cerebro y baja despacio
        //    siguiendo el nervio hasta el vidrio clavado en el pie (se ve el camino del aviso)
        foreach (var p in pulsosAlarma) if (p != null) p.enabled = true;
        StartCoroutine(AparecerFigura());
        if (animJugador != null && animJugador.isActiveAndEnabled) animJugador.CrossFade(animIdleJugador, 0.6f);
        if (jugador != null && figura != null) MirarSuave(jugador.transform, figura);
        yield return new WaitForSeconds(1.8f);   // el cuerpo termina de aparecer al fondo del pasillo
        yield return MoverCamaraA(PuntoCamaraCerebro(), duracionCamara);
        yield return new WaitForSeconds(0.8f);
        yield return MoverCamaraA(PuntoCamaraPie(true), duracionBajada);
        yield return new WaitForSeconds(pausaCuerpo);

        yield return HablaGuia(fraseNervios);
        yield return EsperarContinuar();
        if (iconoAlarma != null) StartCoroutine(Rebote(iconoAlarma, 0.4f));
        MostrarManitoBarra(true);
        if (barraAlarma != null) StartCoroutine(Rebote(barraAlarma.transform, 0.5f));
        yield return HablaGuia(fraseBarra);
        yield return EsperarContinuar();
        MostrarManitoBarra(false);

        // 4. Decisión (B no castiga: la alarma sigue alta y se vuelve a preguntar)
        yield return HablaGuia(pregunta);
        yield return EsperarContinuar();
        while (true)
        {
            yield return Preguntar();
            if (opcionElegida == 0) break;
            aguantarVisto = true;
            objetivoActividad = Mathf.Min(1f, actividadAlarma + 0.1f);
            yield return HablaGuia(fraseRespuestaB);
            yield return EsperarContinuar();
            objetivoActividad = actividadAlarma;
            yield return HablaGuia(fraseOtraVez + " " + pregunta);
            yield return EsperarContinuar();
        }

        // 5. Minijuego: primer plano del pie del cuerpo (ya está ahí) y se saca el vidrio
        OcultarDialogo();
        yield return MoverCamaraA(PuntoCamaraPie(false), 1.2f);
        yield return HablaGuia(fraseSacar);
        yield return EsperarContinuar();
        OcultarDialogo();
        yield return SacarVidrio();

        // 6. Reposo: vuelve al cuerpo, la actividad baja poco a poco y todo pasa de rojo a azul
        CinematicaDescensoCap3.Musica(musicaCalma);
        objetivoActividad = actividadReposo;
        yield return new WaitForSeconds(0.8f);
        if (puntoCamara != null) yield return MoverCamara(puntoCamara, duracionCamara);
        sinContinuar = true;   // Continuar aparece cuando la alarma ya bajó
        yield return HablaGuia(fraseReposo);
        while (actividad > actividadReposo + 0.03f) yield return null;
        yield return EsperarContinuar();

        // 7. Cierre
        yield return HablaGuia(fraseAgudo);
        yield return EsperarContinuar();
        yield return HablaGuia(fraseCapitulo4);
        yield return EsperarContinuar();
        if (!string.IsNullOrEmpty(fraseReflexion))
        {
            yield return HablaGuia(fraseReflexion);
            yield return EsperarContinuar();
        }
        OcultarDialogo();
        yield return Fundir(barraAlarma, 1f, 0f, 0.6f);
        // un respiro antes de irse a negro, para que no sea de golpe
        yield return new WaitForSeconds(esperaAntesDeCambiar);
        SonidosCap3.Whoosh();
        // se va a negro aquí mismo: la guía y el jugador se reacomodan ya en negro,
        // así no se ve un salto antes de pasar al laboratorio
        yield return Fundir(fundidoNegro, fundidoNegro != null ? fundidoNegro.alpha : 0f, 1f, duracionFundido);
        if (ocultarGuia && guia != null) guia.gameObject.SetActive(guiaVisible);
        if (animJugador != null) animJugador.applyRootMotion = raizOriginal;
        activo = false;   // deja de pintar el fondo y la niebla: el siguiente tramo pone los suyos

        Progreso.Marcar(ClaveCompletado);
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- actividad (barra, color, pulsos)

    void Update()
    {
        if (!activo) return;
        float paso = (objetivoActividad > actividad ? subida : bajada) * Time.deltaTime;
        actividad = Mathf.MoveTowards(actividad, objetivoActividad, paso);
        AplicarActividad();
        if (sacando) ActualizarArrastre();
    }

    void AplicarActividad()
    {
        // k: 0 = reposo (azul), 1 = alarma (rojo)
        float k = Mathf.InverseLerp(actividadReposo, actividadAlarma, actividad);
        // mientras está alta, la barra "late" un poquito: la alarma sigue sonando
        float latido = k > 0.6f ? 0.015f * Mathf.Sin(Time.time * 7f) : 0f;
        if (rellenoBarra != null)
        {
            rellenoBarra.fillAmount = Mathf.Clamp01(actividad + latido);
            rellenoBarra.color = Color.Lerp(colorBarraCalma, colorBarraAlarma, k);
        }
        if (iconoAlarma != null) iconoAlarma.localRotation = Quaternion.Euler(0f, 0f, k > 0.6f ? 12f * Mathf.Sin(Time.time * 14f) * k : 0f);

        Color fondo = Color.Lerp(colorCalma, colorAlarma, k);
        if (camara != null) { camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = fondo; }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = fondo;
        RenderSettings.fogDensity = neblina;
        if (luzAlarma != null) luzAlarma.intensity = intensidadLuzAlarma * k;

        if (brillo != null) Colorear(brillo, Color.Lerp(colorNervioCalma, colorNervioAlarma, k), 2.2f);
        if (pulso != null) Colorear(pulso, Color.Lerp(colorPulsoCalma, colorPulsoAlarma, k), 2.5f);
        float vel = Mathf.Lerp(velocidadPulsosCalma, velocidadPulsosAlarma, k);
        foreach (var p in pulsosAlarma) if (p != null) p.velocidad = vel;

        if (brilloCerebro != null)
        {
            Color c = Color.Lerp(colorNervioCalma, colorNervioAlarma, k);
            // late más rápido y más fuerte con la alarma
            c.a = Mathf.Lerp(0.45f, 0.75f, k) + 0.15f * Mathf.Sin(Time.time * Mathf.Lerp(2f, 7f, k));
            brilloCerebro.color = c;
            if (camara != null) brilloCerebro.transform.rotation = camara.transform.rotation;
        }
    }

    void Caminando(bool si)
    {
        if (animJugador == null || !animJugador.isActiveAndEnabled) return;
        foreach (var p in animJugador.parameters)
            if (p.name == "Walking" && p.type == AnimatorControllerParameterType.Bool) { animJugador.SetBool("Walking", si); return; }
    }

    IEnumerator Destello()
    {
        if (destello == null) yield break;
        destello.gameObject.SetActive(true);
        yield return Fundir(destello, 0f, 0.5f, 0.08f);
        yield return Fundir(destello, 0.5f, 0f, 0.6f);
    }

    static void Colorear(Material m, Color c, float fuerzaBrillo)
    {
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_EmissionColor")) m.SetColor("_EmissionColor", c * fuerzaBrillo);
    }

    void PrepararCuerpo()
    {
        if (materialBrilloBase != null)
        {
            brillo = new Material(materialBrilloBase);
            foreach (var r in nerviosAlarma) if (r != null) r.sharedMaterial = brillo;
        }
        if (materialPulsoBase != null) pulso = new Material(materialPulsoBase);
        foreach (var p in pulsosAlarma)
        {
            if (p == null) continue;
            p.enabled = false;
            if (pulso != null) p.materialPulso = pulso;   // antes de encenderse, así sus bolitas usan el material teñible
        }
        if (figura != null) escalaFigura = figura.localScale;
        if (manitoArrastre != null) manitoArrastre.gameObject.SetActive(false);
        if (manitoBarra != null) manitoBarra.gameObject.SetActive(false);
        if (vidrioPie != null) localVidrio = vidrioPie.localPosition;   // clavado en el pie del cuerpo
    }

    IEnumerator AparecerFigura()
    {
        if (figura == null) yield break;
        figura.gameObject.SetActive(true);
        float t = 0f, dur = 1.6f;   // aparece despacio
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur);
            float e = 1f - Mathf.Pow(1f - k, 3f);   // sale rápido y se asienta suave
            figura.localScale = escalaFigura * Mathf.Lerp(0.6f, 1f, e);
            yield return null;
        }
        figura.localScale = escalaFigura;
        if (vidrioPie != null) vidrioPie.gameObject.SetActive(true);
    }

    // ---------------------------------------------------------------- minijuego

    IEnumerator SacarVidrio()
    {
        vidrioFuera = false;
        agarrado = saleSolo = false;
        subidaVidrio = 0f;
        if (vidrioPie != null) vidrioPie.gameObject.SetActive(true);
        MostrarManito(true);
        sacando = true;
        while (!vidrioFuera) yield return null;
        sacando = false;
        MostrarManito(false);
        StartCoroutine(VueloVidrio());
    }

    void ActualizarArrastre()
    {
        var puntero = Pointer.current;
        if (puntero == null || vidrioPie == null || camara == null) return;
        Vector2 pos = puntero.position.ReadValue();

        if (!agarrado && !saleSolo && puntero.press.wasPressedThisFrame && TocaVidrio(pos))
        {
            agarrado = true;
            pantallaInicio = pos.y - subidaVidrio / MetrosPorPixel();
            MostrarManito(false);
        }

        if (agarrado)
        {
            if (puntero.press.isPressed)
            {
                subidaVidrio = Mathf.Clamp((pos.y - pantallaInicio) * MetrosPorPixel(), 0f, distanciaSacar);
                if (subidaVidrio >= distanciaSacar) { vidrioFuera = true; agarrado = false; }
            }
            else { agarrado = false; saleSolo = true; }   // un toque, o soltarlo a medias: termina de salir solo
        }
        else if (saleSolo)
        {
            subidaVidrio = Mathf.MoveTowards(subidaVidrio, distanciaSacar, distanciaSacar * 2.2f * Time.deltaTime);
            if (subidaVidrio >= distanciaSacar) vidrioFuera = true;
        }

        // Un temblorcito mientras está agarrado (cuesta un poquito sacarlo)
        Vector3 temblor = agarrado || saleSolo ? camara.transform.right * (0.01f * Mathf.Sin(Time.time * 40f)) : Vector3.zero;
        vidrioPie.position = BaseVidrio() + camara.transform.up * subidaVidrio + temblor;

        if (!agarrado && !saleSolo && manitoArrastre != null && !manitoArrastre.gameObject.activeSelf && Time.time - ultimoToque > esperaAyuda)
            MostrarManito(true);
    }

    bool TocaVidrio(Vector2 pantalla)
    {
        if (zonaVidrio == null) return true;
        Physics.SyncTransforms();
        foreach (var hit in Physics.RaycastAll(camara.ScreenPointToRay(pantalla), 500f))
            if (hit.collider == zonaVidrio) return true;
        // Generoso con el dedo: vale tocar cerca del vidrio o sobre la manito que lo señala
        float radio = Screen.height * 0.22f;
        Vector3 v = camara.WorldToScreenPoint(CentroVidrio());
        if (v.z > 0f && Vector2.Distance(pantalla, v) < radio) return true;
        if (manitoArrastre != null && manitoArrastre.gameObject.activeInHierarchy)
        {
            Vector3 m = camara.WorldToScreenPoint(manitoArrastre.transform.position);
            if (m.z > 0f && Vector2.Distance(pantalla, m) < radio) return true;
        }
        return false;
    }

    float MetrosPorPixel()
    {
        float d = Vector3.Dot(vidrioPie.position - camara.transform.position, camara.transform.forward);
        float altoMundo = 2f * Mathf.Max(d, 0.1f) * Mathf.Tan(camara.fieldOfView * 0.5f * Mathf.Deg2Rad);
        return altoMundo / Mathf.Max(1, Screen.height);
    }

    void MostrarManito(bool mostrar)
    {
        if (manitoArrastre == null) return;
        manitoArrastre.gameObject.SetActive(mostrar);
        if (mostrar) ultimoToque = Time.time;
        else ultimoToque = Time.time;
    }

    void LateUpdate()
    {
        // La manito sube despacio sobre el vidrio, mostrando el gesto de arrastrar
        if (manitoArrastre == null || !manitoArrastre.gameObject.activeSelf || vidrioPie == null || camara == null) return;
        float ciclo = Mathf.Repeat(Time.time * 0.7f, 1f);
        float subir = Mathf.SmoothStep(0f, 1f, ciclo) * distanciaSacar * 0.6f;
        manitoArrastre.transform.rotation = camara.transform.rotation;
        // la punta del dedo va sobre el centro del vidrio (por delante de él) y sube con el gesto
        manitoArrastre.transform.position = CentroVidrio() + camara.transform.up * subir - camara.transform.forward * 0.25f;
        Color c = manitoArrastre.color;
        c.a = ciclo < 0.8f ? 1f : Mathf.InverseLerp(1f, 0.8f, ciclo);
        manitoArrastre.color = c;
    }

    IEnumerator VueloVidrio()
    {
        Vector3 desde = vidrioPie.position;
        Vector3 escala = vidrioPie.localScale;
        float t = 0f, dur = 0.6f;
        while (t < dur)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / dur);
            vidrioPie.position = desde + camara.transform.up * (distanciaSacar * 1.2f * k) + camara.transform.right * (distanciaSacar * 0.6f * k);
            vidrioPie.Rotate(0f, 0f, 360f * Time.deltaTime, Space.Self);
            vidrioPie.localScale = escala * (1f - k);
            yield return null;
        }
        vidrioPie.gameObject.SetActive(false);
        vidrioPie.localScale = escala;
        vidrioPie.localPosition = localVidrio;
    }

    IEnumerator MoverCamara(Transform destino, float duracion)
    {
        if (destino == null) yield break;
        yield return MoverCamaraA(new Pose(destino.position, destino.rotation), duracion);
    }

    IEnumerator MoverCamaraA(Pose destino, float duracion)
    {
        if (camara == null) yield break;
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

    /// <summary>
    /// Lleva la cámara rodeando al jugador (en arco, sin atravesarlo) hasta el destino,
    /// mirando siempre al jugador mientras gira; al final queda con la rotación del destino.
    /// </summary>
    IEnumerator OrbitarCamara(Pose destino, float duracion)
    {
        if (camara == null || jugador == null) { yield return MoverCamaraA(destino, duracion); yield break; }
        Transform j = jugador.transform;
        Vector3 c0 = j.position;
        Vector3 o0 = camara.transform.position - c0;
        Quaternion r0 = camara.transform.rotation;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duracion);
            Vector3 centro = j.position;
            Vector3 o1 = destino.position - centro;
            // el arco gira en horizontal; la altura y la distancia cambian poco a poco
            Vector3 h0 = new Vector3(o0.x, 0f, o0.z), h1 = new Vector3(o1.x, 0f, o1.z);
            Vector3 h = Vector3.Slerp(h0, h1, k);
            Vector3 pos = Vector3.Lerp(c0, centro, k) + h + Vector3.up * Mathf.Lerp(o0.y, o1.y, k);
            if (k >= 1f) pos = destino.position;
            Quaternion mirarJugador = Quaternion.LookRotation((centro + Vector3.up * Mathf.Lerp(1.1f, -0.2f, k)) - pos);
            Quaternion rot = Quaternion.Slerp(Quaternion.Slerp(r0, mirarJugador, Mathf.Clamp01(k * 3f)), destino.rotation, k * k);
            camara.transform.SetPositionAndRotation(pos, rot);
            yield return null;
        }
        camara.transform.SetPositionAndRotation(destino.position, destino.rotation);
    }

    /// <summary>Cámara detrás y a un lado del jugador, mirando hacia donde camina.</summary>
    void SeguirJugador(float suavidad)
    {
        if (camara == null || jugador == null) return;
        Transform j = jugador.transform;
        Vector3 objetivo = j.position + j.right * offsetSeguir.x + Vector3.up * offsetSeguir.y + j.forward * offsetSeguir.z;
        Quaternion mirar = Quaternion.LookRotation((j.position + Vector3.up * 1.1f + j.forward * 2.5f) - objetivo);
        float k = Mathf.Clamp01(suavidad);
        camara.transform.SetPositionAndRotation(Vector3.Lerp(camara.transform.position, objetivo, k),
                                                Quaternion.Slerp(camara.transform.rotation, mirar, k));
    }

    /// <summary>Pega el vidrio al costado del pie derecho del jugador (sigue al pie aunque se mueva).</summary>
    void ClavarVidrioEnPie()
    {
        if (vidrioPie == null || animJugador == null || !animJugador.isHuman) return;
        Transform pie = animJugador.GetBoneTransform(HumanBodyBones.RightFoot);
        Transform punta = animJugador.GetBoneTransform(HumanBodyBones.RightToes);
        if (pie == null) return;
        Transform j = jugador.transform;
        // cerca de la punta del zapato (el pantalón no lo tapa) y a ras del suelo
        Vector3 centro = punta != null ? Vector3.Lerp(pie.position, punta.position, 0.9f) : pie.position;
        centro.y = j.position.y + 0.05f;
        vidrioPie.SetParent(pie, true);
        vidrioPie.localScale = Vector3.one;
        vidrioPie.localScale = Vector3.one * escalaVidrioPie / Mathf.Max(0.0001f, vidrioPie.lossyScale.x);
        // la punta entra por el costado de afuera del pie; el vidrio asoma hacia afuera y un poco hacia arriba
        vidrioPie.rotation = Quaternion.LookRotation(j.forward, (j.right * 0.8f + Vector3.up * 0.6f).normalized);
        vidrioPie.position = centro + j.right * 0.05f;
        localVidrio = vidrioPie.localPosition;
        vidrioPie.gameObject.SetActive(true);
    }

    Vector3 BaseVidrio()
    {
        return vidrioPie.parent != null ? vidrioPie.parent.TransformPoint(localVidrio) : vidrioPie.position;
    }

    /// <summary>
    /// Primer plano del vidrio clavado en el pie del cuerpo, desde el frente del cuerpo.
    /// Con diálogo el vidrio queda en la mitad de arriba de la pantalla (el panel tapa la de abajo);
    /// en el minijuego la cámara se acerca más y el vidrio queda al centro.
    /// </summary>
    Pose PuntoCamaraPie(bool conDialogo)
    {
        if (puntoCamaraPie != null) return new Pose(puntoCamaraPie.position, puntoCamaraPie.rotation);
        Transform fg = figura != null ? figura : transform;
        Vector3 f = CentroVidrio();
        Vector3 frente = fg.forward; frente.y = 0f; frente.Normalize();
        Vector3 lado = Vector3.Cross(Vector3.up, frente);
        float d = conDialogo ? distanciaCamaraPie : distanciaCamaraPie * 0.7f;
        // casi de frente y a la altura del pie (no desde arriba)
        Vector3 pos = f + frente * d + Vector3.up * d * 0.18f - lado * d * 0.12f;
        Vector3 mirar = conDialogo ? f + Vector3.down * d * 0.3f : f;
        return new Pose(pos, Quaternion.LookRotation(mirar - pos));
    }

    /// <summary>Centro visible del vidrio (no la punta, que está dentro del pie).</summary>
    Vector3 CentroVidrio()
    {
        if (vidrioPie == null) return figura != null ? figura.position : transform.position;
        var r = vidrioPie.GetComponentInChildren<Renderer>();
        return r != null && r.enabled && vidrioPie.gameObject.activeInHierarchy ? r.bounds.center : BaseVidrio();
    }

    /// <summary>Plano de la pisada: adelante del jugador y un poco al costado, mirando sus pies y el vidrio.</summary>
    Pose PlanoPisada(Vector3 punto)
    {
        Transform j = jugador != null ? jugador.transform : transform;
        Vector3 frente = j.forward; frente.y = 0f; frente.Normalize();
        Vector3 lado = Vector3.Cross(Vector3.up, frente);
        // baja y mirando un poco por debajo de los pies: pies y vidrio quedan arriba del panel de diálogo
        // en diagonal (adelante y a la derecha): se ven los pies sin que la cámara dé media vuelta
        Vector3 pos = punto + frente * 2.3f + Vector3.up * 0.75f + lado * 2.1f;
        return new Pose(pos, Quaternion.LookRotation((punto + Vector3.down * 0.55f) - pos));
    }

    /// <summary>Primer plano del cerebro del cuerpo (desde donde baja la cámara siguiendo el nervio).</summary>
    Pose PuntoCamaraCerebro()
    {
        Transform fg = figura != null ? figura : transform;
        Vector3 cabeza = brilloCerebro != null ? brilloCerebro.transform.position : fg.position + Vector3.up * 4.4f;
        Vector3 frente = fg.forward; frente.y = 0f; frente.Normalize();
        Vector3 pos = cabeza + frente * distanciaCamaraCerebro + Vector3.down * 0.3f;
        return new Pose(pos, Quaternion.LookRotation(cabeza - pos));
    }

    void MostrarManitoBarra(bool mostrar)
    {
        if (manitoBarra == null) return;
        manitoBarra.gameObject.SetActive(mostrar);
        if (mostrar) StartCoroutine(MoverManitoBarra());
    }

    IEnumerator MoverManitoBarra()
    {
        Vector2 inicio = manitoBarra.anchoredPosition;
        while (manitoBarra != null && manitoBarra.gameObject.activeSelf)
        {
            // va y viene suave hacia la barra (la manito la señala de lado)
            manitoBarra.anchoredPosition = inicio + Vector2.right * (10f * (0.5f + 0.5f * Mathf.Sin(Time.time * 3f)));
            yield return null;
        }
        if (manitoBarra != null) manitoBarra.anchoredPosition = inicio;
    }

    // ---------------------------------------------------------------- decisión

    IEnumerator Preguntar()
    {
        OcultarDialogo();
        opcionElegida = -1;
        confirmado = false;
        if (textoPregunta != null) textoPregunta.text = pregunta;
        string[] textos = { respuestaA, respuestaB };
        for (int i = 0; i < botonesRespuesta.Length; i++)
        {
            // "aguantar" (B) ya se vio: la segunda vez solo queda "retirar el vidrio"
            bool usada = i < textos.Length && !(i == 1 && aguantarVisto);
            if (botonesRespuesta[i] != null) botonesRespuesta[i].gameObject.SetActive(usada);
            if (usada && i < textosRespuesta.Length && textosRespuesta[i] != null) textosRespuesta[i].text = textos[i];
            if (i < checksRespuesta.Length && checksRespuesta[i] != null) checksRespuesta[i].SetActive(false);
        }
        if (botonConfirmar != null) botonConfirmar.gameObject.SetActive(false);
        if (panelRespuestas != null) yield return CinematicaDescensoCap3.FundirPanel(panelRespuestas, true, 0.6f);
        while (!confirmado) yield return null;
        if (botonConfirmar != null) yield return Rebote(botonConfirmar.transform, 0.25f);
        if (panelRespuestas != null) yield return CinematicaDescensoCap3.FundirPanel(panelRespuestas, false, 0.4f);
    }

    void Seleccionar(int i)
    {
        if (!activo || panelRespuestas == null || !panelRespuestas.activeSelf || confirmado) return;
        opcionElegida = i;
        SonidosCap3.Click();
        for (int j = 0; j < checksRespuesta.Length; j++)
            if (checksRespuesta[j] != null) checksRespuesta[j].SetActive(j == i);
        if (i < checksRespuesta.Length && checksRespuesta[i] != null) StartCoroutine(Rebote(checksRespuesta[i].transform, 0.22f));
        if (botonConfirmar != null && !botonConfirmar.gameObject.activeSelf)
        {
            botonConfirmar.gameObject.SetActive(true);
            StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonConfirmar.gameObject, 0.4f));
        }
    }

    void Confirmar()
    {
        if (activo && panelRespuestas != null && panelRespuestas.activeSelf && opcionElegida >= 0) { confirmado = true; SonidosCap3.Click(); }
    }

    // ---------------------------------------------------------------- personajes

    void MirarA(Transform t, Vector3 punto)
    {
        Vector3 dir = punto - t.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.LookRotation(dir);
    }

    void MirarSuave(Transform t, Transform objetivo)
    {
        if (objetivo != null) StartCoroutine(GirarHacia(t, objetivo.position, 1.4f));
    }

    IEnumerator GirarHacia(Transform t, Vector3 punto, float duracion)
    {
        Vector3 dir = punto - t.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) yield break;
        Quaternion r0 = t.rotation, r1 = Quaternion.LookRotation(dir);
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            t.rotation = Quaternion.Slerp(r0, r1, Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
        t.rotation = r1;
    }

    string NombreJugador()
    {
        return etiquetaJugador;
    }

    // ---------------------------------------------------------------- diálogo (igual que el Tramo 1)

    IEnumerator HablaGuia(string frase)
    {
        GuiaHablando(true);
        yield return Escribir("GUÍA", frase);
        GuiaHablando(false);
    }

    void GuiaHablando(bool hablando)
    {
        if (animGuia == null || !animGuia.isActiveAndEnabled) return;
        foreach (var p in animGuia.parameters)
            if (p.name == "Hablando") { animGuia.SetBool("Hablando", hablando); return; }
    }

    IEnumerator Escribir(string nombre, string frase)
    {
        if (panelDialogo == null || textoDialogo == null) yield break;
        panelDialogo.SetActive(true);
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
            bool esJugador = nombre == etiquetaJugador;
            textoNombre.color = esJugador ? colorEtiquetaJugador : colorEtiquetaGuia;
            // "TÚ" es corto: centrado dentro de la casilla inclinada se ve derecho
            textoNombre.horizontalAlignment = alineacionEtiquetaGuia;   // "TÚ" en la casilla igual que "GUÍA"
            textoNombre.rectTransform.anchoredPosition = posEtiquetaGuia + (esJugador ? offsetEtiquetaJugador : Vector2.zero);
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

    void PulsarContinuar() => continuarPulsado = true;

    void OcultarDialogo()
    {
        if (panelDialogo != null) panelDialogo.SetActive(false);
    }

    void PrepararUI()
    {
        // Botones compartidos: se agrega un oyente propio sin quitar los demás (solo cuenta mientras este tramo está activo).
        if (botonContinuar != null) botonContinuar.onClick.AddListener(PulsarContinuar);
        for (int i = 0; i < botonesRespuesta.Length; i++)
        {
            int n = i;
            if (botonesRespuesta[i] != null) botonesRespuesta[i].onClick.AddListener(() => Seleccionar(n));
        }
        if (botonConfirmar != null) botonConfirmar.onClick.AddListener(Confirmar);
        if (textoNombre != null) { colorEtiquetaGuia = textoNombre.color; alineacionEtiquetaGuia = textoNombre.horizontalAlignment; posEtiquetaGuia = textoNombre.rectTransform.anchoredPosition; }
        if (destello != null) { destello.alpha = 0f; destello.blocksRaycasts = false; destello.interactable = false; }
        if (barraAlarma != null) { barraAlarma.alpha = 0f; barraAlarma.blocksRaycasts = false; barraAlarma.interactable = false; barraAlarma.gameObject.SetActive(true); }
    }

    // ---------------------------------------------------------------- ayudas

    static IEnumerator Rebote(Transform t, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float escala = 1f + 0.08f * Mathf.Sin(Mathf.Clamp01(x / duracion) * Mathf.PI);
            t.localScale = Vector3.one * escala;
            yield return null;
        }
        t.localScale = Vector3.one;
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
