using System;
using System.Collections;
using System.Collections.Generic;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Capítulo 3 · Tramo 3 "Los tres sensores".
/// 1. Laboratorio con tres puertas (Mecánico, Térmico, Químico) y una neurona en el centro.
/// 2. Puzzle: arrastrar cada tarjeta (piedrita, café, limón) a la puerta de su sensor.
///    Si acierta: la puerta se abre y salen bolitas hacia la neurona. Si no: no se castiga, prueba otra.
/// 3. Todo o nada: toque suave (no llega al umbral), fuerte (dispara) y muy fuerte (dispara igual).
/// 4. Dial del umbral: al bajarlo, el toque suave ya dispara (conecta con la pregunta del vidrio).
/// 5. Cierre: "potencial de acción". Se inicia con Iniciar() (evento "Al Terminar" del Tramo 2).
/// </summary>
public class Tramo3Sensores : MonoBehaviour
{
    [Serializable]
    public class Puerta
    {
        public string nombre = "Mecánico";
        [Tooltip("Marco de la puerta (para saber dónde se suelta la tarjeta)")]
        public Renderer marco;
        [Tooltip("Hoja que se abre (baja hacia el piso)")]
        public Transform hoja;
        public Transform icono;
        [Tooltip("Objeto 3D del estímulo que aparece frente a la puerta al acertar")]
        public Transform estimulo;
        [Tooltip("Tarjeta (UI) que se arrastra a esta puerta")]
        public RectTransform tarjeta;
        public Color color = Color.white;
        [TextArea] public string frase;
        [NonSerialized] public bool abierta;
        [NonSerialized] public Vector2 posTarjeta;
        [NonSerialized] public Vector3 posHoja, escalaEstimulo;
    }

    [Header("Sonido")]
    public AudioClip musica;

    [Header("Ritmo entre escenas")]
    [Tooltip("Pausa al terminar el tramo, antes de pasar a la siguiente escena")]
    public float esperaAntesDeCambiar = 2f;

    [Header("Personajes")]
    public GameObject avatarHombre;
    public GameObject avatarMujer;
    public Transform guia;
    public Animator animGuia;
    public Transform puntoJugador;
    public Transform puntoGuia;
    [Tooltip("Hacia dónde miran los personajes (la neurona)")]
    public Transform mirarHacia;
    public string animIdleJugador = "Happy Idle";
    public string animDudaJugador = "Thoughtful Head Shake";
    public string animIdleGuia = "Fishing Idle";
    public string animSenalarGuia = "Pointing";
    public string etiquetaJugador = "TÚ";

    [Header("Escenario")]
    public GameObject escenario;
    [Tooltip("Cosas del tramo anterior que se apagan al empezar (ej. el escenario del Tramo 2)")]
    public GameObject[] ocultarAlEmpezar;
    public Color colorFondo = new Color(0.10f, 0.12f, 0.26f);
    public float neblina = 0.008f;

    [Header("Cámara")]
    public Camera camara;
    [Tooltip("Plano de llegada: cerca y bajo, mirando hacia arriba")]
    public Transform puntoCamaraInicio;
    [Tooltip("Plano general del laboratorio (se ven las tres puertas)")]
    public Transform puntoCamaraGeneral;
    [Tooltip("Plano cercano a las puertas mientras se arrastran las tarjetas")]
    public Transform puntoCamaraPuzzle;
    [Tooltip("Plano de la neurona y el medidor")]
    public Transform puntoCamaraMedidor;
    public float duracionCamara = 2.2f;

    [Header("Puertas (0 Mecánico, 1 Térmico, 2 Químico)")]
    public Puerta[] puertas = new Puerta[3];
    [Tooltip("Qué tanto baja la hoja al abrirse (metros)")]
    public float bajadaHoja = 12f;

    [Header("Neurona")]
    [Tooltip("Partes que brillan cuando la neurona dispara")]
    public Renderer[] brilloNeurona;
    public Transform destinoPulsos;
    public Transform chispaInicio;
    public Transform chispaFin;
    public SpriteRenderer chispa;
    public Material materialPulso;
    public float tamanoPulso = 0.45f;
    public Color colorDisparo = new Color(1f, 0.9f, 0.5f);

    [Header("Medidor")]
    [Tooltip("El medidor completo: se esconde en el puzzle y aparece cuando la guía lo presenta")]
    public Transform medidor;
    Vector3 escalaMedidor = Vector3.one;
    [Tooltip("Manito (UI) que señala la línea del umbral cuando la guía presenta el medidor")]
    public RectTransform manitoMedidor;
    bool manitoActiva;
    [Tooltip("Cuánto se hunden las puertas en el piso durante la prueba de la piedrita")]
    public float hundirPuertas = 16f;
    [Tooltip("Pivote del relleno (abajo): se escala en Y de 0 a 1")]
    public Transform pivoteRelleno;
    public Transform lineaUmbral;
    [Tooltip("Altura local de la línea cuando el umbral es 0 y cuando es 1 (en el espacio del medidor)")]
    public float lineaAlturaMin = 0.26f;
    public float lineaAlturaMax = 2.85f;
    [Range(0, 1)] public float umbralNormal = 0.66f;
    [Range(0, 1)] public float umbralBajo = 0.22f;
    [Range(0, 1)] public float umbralAlto = 0.9f;
    [Range(0, 1)] public float fuerzaSuave = 0.36f;
    [Range(0, 1)] public float fuerzaFuerte = 0.8f;
    [Range(0, 1)] public float fuerzaMuyFuerte = 1f;
    [Tooltip("Relleno y línea brillan para que se lean bien de lejos")]
    public Color colorRelleno = new Color(0.45f, 0.9f, 1f);
    public Color colorLinea = new Color(1f, 0.85f, 0.35f);

    [Header("Prueba de la piedrita (todo o nada)")]
    [Tooltip("Donde se pone la piedrita para presionar, a la vista junto a la neurona y el medidor")]
    public Transform puntoPiedritaPrueba;
    [Tooltip("Luz suave que ilumina la neurona y el medidor")]
    public Light luzCentro;
    [Tooltip("Luz amarilla que destella cuando la neurona dispara")]
    public Light luzDisparo;
    public float intensidadDisparo = 40f;

    [Header("UI de este tramo")]
    public CanvasGroup bandeja;
    public CanvasGroup panelToques;
    public Button botonSuave;
    public Button botonFuerte;
    public Button botonMuyFuerte;
    public CanvasGroup grupoDial;
    public RectTransform perillaDial;
    public RectTransform manitoGira;
    [Tooltip("Ángulo de la perilla para \"bajo\" (positivo = a la izquierda)")]
    public float anguloBajo = 60f;
    [Tooltip("Qué tan lejos del centro del dial recorre la manito el arco")]
    public float radioManito = 70f;

    [Header("UI (la misma del capítulo)")]
    public Canvas canvas;
    public CanvasGroup fundidoNegro;
    public GameObject panelDialogo;
    public TMP_Text textoNombre;
    public TMP_Text textoDialogo;
    public Button botonContinuar;
    public Sprite spriteCheck;

    [Header("Frases ({o} = o/a según el avatar)")]
    [TextArea] public string fraseBienvenida = "Bienvenid{o} al laboratorio de sensores.";
    [TextArea] public string fraseSensores = "Tu piel tiene sensores distintos. Cada uno despierta con algo diferente.";
    [TextArea] public string frasePuertas = "Estas puertas son los sensores: uno nota la presión, otro el calor y otro ciertas sustancias.";
    [TextArea] public string fraseArrastrar = "¿Podrás identificar cuál puerta reconoce cada señal?";
    [TextArea] public string fraseError = "Ese sensor no reconoce eso. Prueba otra puerta.";
    [TextArea] public string fraseComoSeLlaman = "¿Sabes cómo se llaman estos sensores? Mucha gente les dice receptores del dolor.";
    [TextArea] public string fraseNociceptores = "¡Y ahí está el error! Su verdadero nombre es nociceptores.";
    [TextArea] public string fraseAvisan = "Ellos avisan de un posible peligro... Pero ellos solos no crean el dolor.";
    [TextArea] public string fraseTodos = "Los tres sensores le avisan a esta neurona. Mira cómo se enciende.";
    [TextArea] public string fraseMedidor = "Esta columna se llena como un vaso. La línea amarilla es el umbral: si el vaso llega ahí, la neurona dispara.";
    [TextArea] public string fraseProbarSuave = "Presiona la piedrita, suavecito.";
    [TextArea] public string fraseSuave = "No llegó a la línea. La neurona no dispara.";
    [TextArea] public string fraseProbarFuerte = "Ahora, más fuerte.";
    [TextArea] public string fraseFuerte = "¡Llegó a la línea! La neurona dispara.";
    [TextArea] public string fraseProbarMuyFuerte = "Ahora, con mucha fuerza.";
    [TextArea] public string fraseTodoONada = "¿Viste? La chispa es igual. Es todo o nada.";
    [TextArea] public string fraseDial = "Gira la perilla hacia «bajo» y mira qué pasa con la línea.";
    [TextArea] public string fraseProbarBajo = "Presiona suavecito otra vez.";
    [TextArea] public string fraseBajo = "¡Con muy poquito ya dispara! La alarma está más sensible.";
    [TextArea] public string fraseVidrio = "¿Te acuerdas del vidrio en el pie? Cuando lo quitamos, la alarma se apagó.";
    [TextArea] public string fraseAjustar = "Pero si la línea queda así de sensible, hasta pisar suave puede doler, aunque ya pasó.";
    [TextArea] public string fraseVidrio3 = "";
    [TextArea] public string fraseNormal = "La buena noticia: la línea puede volver a subir. Gira la perilla a «normal».";
    [TextArea] public string fraseReajuste = "¡Eso es! Tu cuerpo también puede reajustar su alarma.";
    [TextArea] public string fraseCierre = "A esa chispa los científicos la llaman potencial de acción.";
    [TextArea] public string fraseCierre2 = "¡Acabamos de crear una!";

    [Header("Tiempos")]
    public float duracionFundido = 1f;
    [Tooltip("Segundos en negro antes de mostrar el laboratorio")]
    public float esperaEnNegro = 1f;
    public float velocidadEscritura = 0.035f;

    [Header("Al terminar (ej: empezar el Tramo 4)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Salta la cinemática y los tramos 1 y 2, y empieza este tramo apenas se da Play.")]
    public bool probarDirecto = false;
    public CinematicaDescensoCap3 cinematica;
    public Tramo1RedEncendida tramo1;
    public Tramo2Vidrio tramo2;
    public bool repetirSiempreEnEditor = true;

    public const string ClaveCompletado = "Cap3_Tramo3_Completado";

    GameObject jugador;
    Animator animJugador;
    bool sinContinuar;   // la próxima frase se dice sin botón Continuar (pasa sola)
    bool continuarPulsado, iniciado, activo;
    int toque = -1;
    float nivel, umbral;
    readonly List<Material> matsNeurona = new List<Material>();
    readonly List<Color> emisionBase = new List<Color>();
    float brilloDisparo;
    Material matRelleno, matLinea;
    bool disparando;

    // puzzle
    bool arrastrando, enPuzzle;
    int elegida = -1;          // tarjeta tocada (sin arrastrar): falta tocar su puerta
    Vector2 dondeToco;
    // brillo de las puertas durante el puzzle: laten suave y la que está bajo el dedo se enciende
    List<Material>[] matsPuerta;
    List<Color>[] emisionPuerta;
    float[] brilloPuerta;
    int tarjetaAgarrada = -1, resultadoSoltar = -1, puertaSoltada = -1;
    Vector2 offsetAgarre;

    // dial
    bool enDial, girando;
    float anguloDial, anguloPrevio;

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
            if (tramo2 != null) tramo2.enabled = false;
        }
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

    /// <summary>Empieza el tramo (se conecta al "Al Terminar" del Tramo 2).</summary>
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
        // 0. Llegada al laboratorio (si el tramo anterior ya dejó la pantalla en negro, no se repite el fundido)
        if (fundidoNegro == null || fundidoNegro.alpha < 0.99f)
            yield return Fundir(fundidoNegro, fundidoNegro != null ? fundidoNegro.alpha : 0f, 1f, duracionFundido);
        foreach (var g in ocultarAlEmpezar) if (g != null) g.SetActive(false);
        if (escenario != null) escenario.SetActive(true);
        activo = true;
        AplicarFondo();
        bool raizOriginal = animJugador != null && animJugador.applyRootMotion;
        if (animJugador != null) animJugador.applyRootMotion = false;
        ColocarPersonajes();
        umbral = umbralNormal;
        nivel = 0f;
        AplicarMedidor();
        Transform primerPlano = puntoCamaraInicio != null ? puntoCamaraInicio : puntoCamaraGeneral;
        if (camara != null && primerPlano != null)
        {
            camara.gameObject.SetActive(true);
            camara.transform.SetPositionAndRotation(primerPlano.position, primerPlano.rotation);
        }
        // un momento en negro para que el cambio de lugar no sea de golpe
        yield return new WaitForSeconds(esperaEnNegro);
        yield return Fundir(fundidoNegro, 1f, 0f, duracionFundido);

        yield return HablaGuia(fraseBienvenida);
        yield return EsperarContinuar();
        if (puntoCamaraInicio != null && puntoCamaraGeneral != null)
        {
            OcultarDialogo();
            yield return MoverCamara(puntoCamaraGeneral, duracionCamara * 1.3f);
        }
        Senalar();
        yield return HablaGuia(fraseSensores);
        yield return EsperarContinuar();
        if (!string.IsNullOrEmpty(frasePuertas))
        {
            yield return HablaGuia(frasePuertas);
            yield return EsperarContinuar();
        }

        // 1. Puzzle de las tres puertas
        yield return HablaGuia(fraseArrastrar);
        yield return EsperarContinuar();
        OcultarDialogo();
        if (puntoCamaraPuzzle != null) yield return MoverCamara(puntoCamaraPuzzle, duracionCamara * 0.8f);
        yield return Puzzle();
        yield return NombrarSensores();

        // 2. Todo o nada
        yield return HablaGuia(fraseTodos);
        yield return EsperarContinuar();
        OcultarDialogo();
        // la piedrita viaja hasta la neurona para que la prueba se vea de cerca
        var piedra = puertas.Length > 0 ? puertas[0].estimulo : null;
        if (piedra != null && puntoPiedritaPrueba != null)
            StartCoroutine(Saltar(piedra, puntoPiedritaPrueba.position, duracionCamara));
        // el medidor aparece justo cuando la guía lo presenta
        if (medidor != null)
        {
            medidor.gameObject.SetActive(true);
            StartCoroutine(Aparecer(medidor, escalaMedidor, 0.7f));
        }
        // las puertas se hunden en el piso para que la neurona se vea bien
        MoverPuertas(-hundirPuertas);
        // el limón y la taza se van suave para que en la prueba solo estén la piedrita, la neurona y el medidor
        for (int i = 1; i < puertas.Length; i++)
            if (puertas[i].estimulo != null) StartCoroutine(Desaparecer(puertas[i].estimulo, 0.6f));
        if (luzCentro != null) StartCoroutine(SubirLuz(luzCentro, luzCentro.intensity * 1.6f, duracionCamara));
        if (puntoCamaraMedidor != null) yield return MoverCamara(puntoCamaraMedidor, duracionCamara);
        Senalar();
        // una manito señala la línea amarilla mientras la guía la explica
        manitoActiva = true;
        if (manitoMedidor != null) StartCoroutine(ManitoMedidor());
        yield return HablaGuia(fraseMedidor);
        yield return EsperarContinuar();
        manitoActiva = false;

        yield return HablaGuia(fraseProbarSuave);
        yield return EsperarContinuar();
        yield return PedirToque(0);
        yield return Estimular(fuerzaSuave);
        yield return HablaGuia(fraseSuave);
        yield return EsperarContinuar();

        yield return HablaGuia(fraseProbarFuerte);
        yield return EsperarContinuar();
        yield return PedirToque(1);
        yield return Estimular(fuerzaFuerte);
        yield return HablaGuia(fraseFuerte);
        yield return EsperarContinuar();

        yield return HablaGuia(fraseProbarMuyFuerte);
        yield return EsperarContinuar();
        yield return PedirToque(2);
        yield return Estimular(fuerzaMuyFuerte);
        yield return HablaGuia(fraseTodoONada);
        yield return EsperarContinuar();

        // 3. El dial del umbral
        yield return HablaGuia(fraseDial);
        yield return EsperarContinuar();
        OcultarDialogo();
        yield return GirarDial(anguloBajo, true);
        // el dial se va suave: con el umbral ya bajo se ve todo (botón, piedrita, medidor y disparo)
        yield return new WaitForSeconds(0.5f);
        yield return OcultarDial();
        yield return HablaGuia(fraseProbarBajo);
        yield return EsperarContinuar();
        yield return PedirToque(0);
        yield return Estimular(fuerzaSuave);
        yield return HablaGuia(fraseBajo);
        yield return EsperarContinuar();
        // la historia del vidrio: recuerdo → línea sensible → por qué duele → buena noticia
        foreach (var f in new[] { fraseVidrio, fraseAjustar, fraseVidrio3, fraseNormal })
        {
            if (string.IsNullOrEmpty(f)) continue;
            yield return HablaGuia(f);
            yield return EsperarContinuar();
        }
        OcultarDialogo();
        yield return GirarDial(0f, false);
        yield return new WaitForSeconds(0.4f);
        yield return OcultarDial();
        if (!string.IsNullOrEmpty(fraseReajuste))
        {
            yield return HablaGuia(fraseReajuste);
            yield return EsperarContinuar();
            OcultarDialogo();
        }

        // 4. Cierre
        MoverPuertas(hundirPuertas);
        for (int i = 1; i < puertas.Length; i++)
            if (puertas[i].estimulo != null)
            {
                puertas[i].estimulo.gameObject.SetActive(true);
                StartCoroutine(Aparecer(puertas[i].estimulo, puertas[i].escalaEstimulo, 0.6f));
            }
        if (puntoCamaraGeneral != null) yield return MoverCamara(puntoCamaraGeneral, duracionCamara);
        yield return HablaGuia(fraseCierre);
        yield return EsperarContinuar();
        // la demostración de la chispa se ve sin el diálogo encima
        OcultarDialogo();
        yield return Celebrar();
        yield return HablaGuia(fraseCierre2);
        yield return EsperarContinuar();
        OcultarDialogo();
        // una pausita antes de irse a negro, para que no sea de golpe
        yield return new WaitForSeconds(esperaAntesDeCambiar);
        SonidosCap3.Whoosh();
        yield return Fundir(fundidoNegro, fundidoNegro != null ? fundidoNegro.alpha : 0f, 1f, duracionFundido);
        if (animJugador != null) animJugador.applyRootMotion = raizOriginal;

        Progreso.Marcar(ClaveCompletado);
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- puzzle

    IEnumerator Puzzle()
    {
        int abiertas = 0;
        foreach (var p in puertas) if (p != null && p.abierta) abiertas++;
        MostrarBandeja(true);
        enPuzzle = true;
        while (abiertas < puertas.Length)
        {
            resultadoSoltar = -1;
            while (resultadoSoltar < 0) yield return null;
            int tarjeta = tarjetaAgarrada;
            tarjetaAgarrada = -1;
            if (resultadoSoltar == 0) { RegresarTarjeta(tarjeta); continue; }   // la soltó lejos de las puertas

            enPuzzle = false;
            if (resultadoSoltar == 1)
            {
                // acertó
                SonidosCap3.Campanita();
                var p = puertas[tarjeta];
                p.tarjeta.gameObject.SetActive(false);
                MostrarBandeja(false);
                yield return AbrirPuerta(p);
                abiertas++;
                if (!string.IsNullOrEmpty(p.frase))
                {
                    yield return HablaGuia(p.frase);
                    yield return EsperarContinuar();
                    OcultarDialogo();
                }
            }
            else
            {
                // se equivocó: no castiga, solo lo invita a probar otra puerta
                RegresarTarjeta(tarjeta);
                MostrarBandeja(false);
                if (animJugador != null && animJugador.isActiveAndEnabled) StartCoroutine(AnimarYVolver(animJugador, animDudaJugador, animIdleJugador, 2.6f));
                yield return HablaGuia(fraseError);
                yield return EsperarContinuar();
                OcultarDialogo();
            }
            if (abiertas < puertas.Length) MostrarBandeja(true);
            enPuzzle = true;
        }
        enPuzzle = false;
        MostrarBandeja(false);
    }

    /// Con las tres puertas abiertas, el guía dice cómo se llaman los sensores y qué hacen (idea central del Excel).
    IEnumerator NombrarSensores()
    {
        yield return HablaGuia(fraseComoSeLlaman);
        yield return EsperarContinuar();
        foreach (var p in puertas) if (p.icono != null) StartCoroutine(Rebote(p.icono, 0.5f, true));
        yield return HablaGuia(fraseNociceptores);
        yield return EsperarContinuar();
        // los tres mandan su aviso a la neurona mientras el guía lo explica
        foreach (var p in puertas) StartCoroutine(Pulsos(SalidaPulsos(p), p.color, 6));
        yield return HablaGuia(fraseAvisan);
        yield return EsperarContinuar();
    }

    Vector3 SalidaPulsos(Puerta p)
    {
        return p.marco != null ? new Vector3(p.marco.bounds.center.x, p.marco.bounds.min.y + 1.5f, p.marco.bounds.center.z) : transform.position;
    }

    void ActualizarArrastre()
    {
        var puntero = Pointer.current;
        if (puntero == null) return;
        Vector2 pos = puntero.position.ReadValue();
        Camera camUI = CamaraUI();

        if (!arrastrando && puntero.press.wasPressedThisFrame)
        {
            for (int i = 0; i < puertas.Length; i++)
            {
                var t = puertas[i].tarjeta;
                if (t == null || !t.gameObject.activeInHierarchy) continue;
                if (RectTransformUtility.RectangleContainsScreenPoint(t, pos, camUI))
                {
                    Elegir(-1);
                    arrastrando = true;
                    dondeToco = pos;
                    tarjetaAgarrada = i;
                    RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)t.parent, pos, camUI, out Vector2 local);
                    offsetAgarre = t.anchoredPosition - local;
                    t.SetAsLastSibling();
                    t.localScale = Vector3.one * 1.12f;
                    break;
                }
            }
            // sin arrastrar: ya tocó una tarjeta y ahora toca la puerta
            if (!arrastrando && elegida >= 0)
            {
                int tocada = PuertaEnPantalla(pos);
                if (tocada >= 0 && !puertas[tocada].abierta)
                {
                    tarjetaAgarrada = elegida;
                    Elegir(-1);
                    puertaSoltada = tocada;
                    resultadoSoltar = tocada == tarjetaAgarrada ? 1 : 2;
                }
                return;
            }
        }

        if (!arrastrando) return;
        var tarjeta = puertas[tarjetaAgarrada].tarjeta;
        if (puntero.press.isPressed)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)tarjeta.parent, pos, camUI, out Vector2 local);
            tarjeta.anchoredPosition = local + offsetAgarre;
        }
        else
        {
            arrastrando = false;
            tarjeta.localScale = Vector3.one;
            if (Vector2.Distance(pos, dondeToco) < Screen.height * 0.03f)   // solo la tocó: queda elegida y las puertas se iluminan
            {
                RegresarTarjeta(tarjetaAgarrada);
                Elegir(tarjetaAgarrada);
                tarjetaAgarrada = -1;
                SonidosCap3.Click();
                return;
            }
            int puerta = PuertaEnPantalla(pos);
            puertaSoltada = puerta;
            resultadoSoltar = puerta < 0 || puertas[puerta].abierta ? 0 : (puerta == tarjetaAgarrada ? 1 : 2);
        }
    }

    void Elegir(int i)
    {
        if (elegida >= 0 && puertas[elegida].tarjeta != null) puertas[elegida].tarjeta.localScale = Vector3.one;
        elegida = i;
        if (i >= 0) puertas[i].tarjeta.localScale = Vector3.one * 1.16f;
    }

    /// <summary>Qué puerta está bajo el dedo (rectángulo en pantalla de la puerta, un poco más grande).</summary>
    int PuertaEnPantalla(Vector2 pantalla)
    {
        if (camara == null) return -1;
        int mejor = -1;
        float mejorDist = float.MaxValue;
        for (int i = 0; i < puertas.Length; i++)
        {
            var r = puertas[i].marco;
            if (r == null) continue;
            Bounds b = r.bounds;
            Vector2 min = new Vector2(float.MaxValue, float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            bool delante = false;
            for (int k = 0; k < 8; k++)
            {
                Vector3 esquina = b.center + Vector3.Scale(b.extents, new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1));
                Vector3 s = camara.WorldToScreenPoint(esquina);
                if (s.z > 0f) delante = true;
                min = Vector2.Min(min, s); max = Vector2.Max(max, s);
            }
            if (!delante) continue;
            float margen = Screen.height * 0.06f;
            min -= Vector2.one * margen; max += Vector2.one * margen;
            if (pantalla.x < min.x || pantalla.x > max.x || pantalla.y < min.y || pantalla.y > max.y) continue;
            float d = Vector2.Distance(pantalla, (min + max) * 0.5f);
            if (d < mejorDist) { mejorDist = d; mejor = i; }
        }
        return mejor;
    }

    void RegresarTarjeta(int i)
    {
        if (i < 0 || i >= puertas.Length || puertas[i].tarjeta == null) return;
        StartCoroutine(MoverTarjeta(puertas[i].tarjeta, puertas[i].posTarjeta, 0.3f));
    }

    IEnumerator MoverTarjeta(RectTransform t, Vector2 destino, float duracion)
    {
        Vector2 desde = t.anchoredPosition;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            t.anchoredPosition = Vector2.Lerp(desde, destino, Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
        t.anchoredPosition = destino;
    }

    void MostrarBandeja(bool mostrar)
    {
        if (bandeja == null) return;
        StartCoroutine(Fundir(bandeja, bandeja.alpha, mostrar ? 1f : 0f, 0.3f));
        bandeja.blocksRaycasts = false;
    }

    IEnumerator AbrirPuerta(Puerta p)
    {
        SonidosCap3.Puerta();
        p.abierta = true;
        if (p.icono != null) StartCoroutine(Rebote(p.icono, 0.5f, true));
        if (p.estimulo != null)
        {
            p.estimulo.gameObject.SetActive(true);
            StartCoroutine(Aparecer(p.estimulo, p.escalaEstimulo, 0.5f));
        }
        if (p.hoja != null) StartCoroutine(MoverMundo(p.hoja, p.posHoja, p.posHoja + Vector3.down * bajadaHoja, 1.4f));
        yield return new WaitForSeconds(0.6f);
        yield return Pulsos(SalidaPulsos(p), p.color, 6);
        StartCoroutine(BrilloNeurona(0.5f, 0.9f));
    }

    // ---------------------------------------------------------------- todo o nada

    IEnumerator PedirToque(int cual)
    {
        OcultarDialogo();
        toque = -1;
        if (botonSuave != null) botonSuave.gameObject.SetActive(cual == 0);
        if (botonFuerte != null) botonFuerte.gameObject.SetActive(cual == 1);
        if (botonMuyFuerte != null) botonMuyFuerte.gameObject.SetActive(cual == 2);
        var b = cual == 0 ? botonSuave : cual == 1 ? botonFuerte : botonMuyFuerte;
        if (panelToques != null) { panelToques.gameObject.SetActive(true); panelToques.interactable = true; panelToques.blocksRaycasts = true; yield return Fundir(panelToques, 0f, 1f, 0.3f); panelToques.blocksRaycasts = true; }
        while (toque < 0)
        {
            // late suave para que se note dónde tocar
            if (b != null) b.transform.localScale = Vector3.one * (1f + 0.04f * Mathf.Sin(Time.time * 4f));
            yield return null;
        }
        if (b != null) { b.transform.localScale = Vector3.one; yield return Rebote(b.transform, 0.25f, false); }
        if (panelToques != null) { panelToques.interactable = false; yield return Fundir(panelToques, 1f, 0f, 0.25f); panelToques.gameObject.SetActive(false); }
    }

    void Tocar(int cual) { if (activo && toque < 0) toque = cual; }

    /// <summary>La piedrita presiona con cierta fuerza: el medidor sube; si pasa la línea, la neurona dispara (siempre igual).</summary>
    IEnumerator Estimular(float fuerza)
    {
        var mec = puertas.Length > 0 ? puertas[0] : null;
        Transform piedra = mec != null ? mec.estimulo : null;
        if (piedra != null) yield return Presionar(piedra, fuerza);
        Vector3 desde = piedra != null ? piedra.position + Vector3.up * 0.6f
                      : mec != null && mec.marco != null ? mec.marco.bounds.center : transform.position;
        StartCoroutine(Pulsos(desde, mec != null ? mec.color : Color.white, Mathf.RoundToInt(Mathf.Lerp(2f, 8f, fuerza))));
        yield return new WaitForSeconds(0.5f);
        yield return LlevarNivel(fuerza, 0.9f);
        if (fuerza >= umbral)
        {
            yield return new WaitForSeconds(0.15f);
            disparando = true;
            yield return LlevarNivel(1f, 0.18f);   // todo o nada: siempre llega arriba
            StartCoroutine(BrilloNeurona(1f, 1.6f));
            StartCoroutine(DestelloLuz());
            yield return Chispa();
            yield return new WaitForSeconds(0.6f);
            disparando = false;
        }
        else yield return new WaitForSeconds(1.2f);   // se queda un momento bajo la línea: se nota que no alcanzó
        yield return LlevarNivel(0f, 1.2f);
    }

    IEnumerator LlevarNivel(float hasta, float duracion)
    {
        float desde = nivel, x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            nivel = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / duracion));
            AplicarMedidor();
            yield return null;
        }
        nivel = hasta;
        AplicarMedidor();
    }

    void AplicarMedidor()
    {
        if (pivoteRelleno != null) pivoteRelleno.localScale = new Vector3(1f, Mathf.Max(0.001f, nivel), 1f);
        if (matRelleno != null)
        {
            Color c = disparando ? colorDisparo : colorRelleno;
            matRelleno.SetColor("_BaseColor", c);
            matRelleno.SetColor("_EmissionColor", c * (disparando ? 3f : 1.6f));
        }
        if (lineaUmbral != null)
        {
            Vector3 p = lineaUmbral.localPosition;
            p.y = Mathf.Lerp(lineaAlturaMin, lineaAlturaMax, umbral);
            lineaUmbral.localPosition = p;
        }
    }

    IEnumerator Chispa()
    {
        if (chispa == null || chispaInicio == null || chispaFin == null) yield break;
        chispa.gameObject.SetActive(true);
        SonidosCap3.Chispa();
        Vector3 escala = chispa.transform.localScale;
        float x = 0f, dur = 0.7f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur);
            chispa.transform.position = Vector3.Lerp(chispaInicio.position, chispaFin.position, k);
            if (camara != null) chispa.transform.rotation = camara.transform.rotation;
            chispa.transform.localScale = escala * (1f + 0.25f * Mathf.Sin(Time.time * 30f));
            yield return null;
        }
        // destello al final del axón
        x = 0f;
        while (x < 0.35f)
        {
            x += Time.deltaTime;
            chispa.transform.localScale = escala * Mathf.Lerp(1.6f, 0f, x / 0.35f);
            yield return null;
        }
        chispa.transform.localScale = escala;
        chispa.gameObject.SetActive(false);
    }

    /// <summary>La piedrita sube y cae sobre el piso: más fuerza = sube más alto y aplasta más.</summary>
    IEnumerator Presionar(Transform piedra, float fuerza)
    {
        Vector3 p0 = piedra.position, e0 = piedra.localScale;
        float alto = Mathf.Lerp(0.6f, 2.2f, fuerza);
        float x = 0f, subir = 0.45f, caer = Mathf.Lerp(0.3f, 0.16f, fuerza);
        while (x < subir)
        {
            x += Time.deltaTime;
            piedra.position = p0 + Vector3.up * (alto * Mathf.SmoothStep(0f, 1f, x / subir));
            yield return null;
        }
        x = 0f;
        while (x < caer)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / caer);
            piedra.position = p0 + Vector3.up * (alto * (1f - k * k));
            yield return null;
        }
        // aplastón al tocar el piso
        SonidosCap3.Soltar(fuerza);
        x = 0f;
        float aplasta = Mathf.Lerp(0.12f, 0.35f, fuerza);
        while (x < 0.3f)
        {
            x += Time.deltaTime;
            float s = Mathf.Sin(Mathf.Clamp01(x / 0.3f) * Mathf.PI);
            piedra.position = p0;
            piedra.localScale = Vector3.Scale(e0, new Vector3(1f + aplasta * s, 1f - aplasta * s, 1f + aplasta * s));
            yield return null;
        }
        piedra.localScale = e0;
        piedra.position = p0;
    }

    IEnumerator Saltar(Transform t, Vector3 destino, float duracion)
    {
        Vector3 desde = t.position;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / duracion);
            t.position = Vector3.Lerp(desde, destino, k) + Vector3.up * (3f * Mathf.Sin(k * Mathf.PI));
            yield return null;
        }
        t.position = destino;
    }

    IEnumerator SubirLuz(Light luz, float hasta, float duracion)
    {
        float desde = luz.intensity, x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            luz.intensity = Mathf.Lerp(desde, hasta, x / duracion);
            yield return null;
        }
        luz.intensity = hasta;
    }

    IEnumerator DestelloLuz()
    {
        if (luzDisparo == null) yield break;
        luzDisparo.enabled = true;
        float x = 0f;
        while (x < 1.2f)
        {
            x += Time.deltaTime;
            luzDisparo.intensity = intensidadDisparo * (1f - Mathf.Clamp01(x / 1.2f));
            yield return null;
        }
        luzDisparo.intensity = 0f;
    }

    // ---------------------------------------------------------------- dial

    IEnumerator GirarDial(float objetivo, bool haciaBajo)
    {
        if (grupoDial == null || perillaDial == null) { umbral = haciaBajo ? umbralBajo : umbralNormal; AplicarMedidor(); yield break; }
        // aparece suave en el centro: se desvanece hacia adentro y crece un poquito
        grupoDial.gameObject.SetActive(true);
        if (grupoDial.alpha < 1f)
        {
            float tAparecer = 0f, dur = 0.6f;
            while (tAparecer < dur)
            {
                tAparecer += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, tAparecer / dur);
                grupoDial.alpha = k;
                grupoDial.transform.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, k);
                yield return null;
            }
            grupoDial.alpha = 1f;
            grupoDial.transform.localScale = Vector3.one;
        }
        grupoDial.blocksRaycasts = false;
        if (manitoGira != null)
        {
            manitoGira.gameObject.SetActive(true);
            // la flecha de la imagen gira a la derecha: para ir a "bajo" (izquierda) se voltea
            Vector3 e = manitoGira.localScale;
            e.x = Mathf.Abs(e.x) * (haciaBajo ? -1f : 1f);
            manitoGira.localScale = e;
        }
        enDial = true;
        float tolerancia = haciaBajo ? 8f : 6f;
        float inicioManito = anguloDial, tiempo = 0f;
        while (true)
        {
            bool listo = haciaBajo ? anguloDial >= objetivo - tolerancia : Mathf.Abs(anguloDial - objetivo) <= tolerancia;
            if (listo && !girando) break;
            // la manito recorre el arco desde donde está la perilla hasta la marca: enseña hacia dónde girar
            if (manitoGira != null && manitoGira.gameObject.activeSelf)
            {
                tiempo += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, Mathf.PingPong(tiempo / 1.3f, 1f));
                float a = Mathf.Lerp(inicioManito, objetivo, k) * Mathf.Deg2Rad;
                manitoGira.anchoredPosition = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)) * radioManito;
            }
            yield return null;
        }
        enDial = false;
        if (manitoGira != null) manitoGira.gameObject.SetActive(false);
        // se acomoda justo en la marca
        float desde = anguloDial, x = 0f;
        while (x < 0.25f)
        {
            x += Time.deltaTime;
            anguloDial = Mathf.Lerp(desde, objetivo, x / 0.25f);
            AplicarDial();
            yield return null;
        }
        anguloDial = objetivo;
        AplicarDial();
        if (perillaDial != null) yield return Rebote(perillaDial, 0.25f, false);
    }

    IEnumerator OcultarDial()
    {
        if (grupoDial == null || !grupoDial.gameObject.activeSelf) yield break;
        float desde = grupoDial.alpha, x = 0f, dur = 0.5f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / dur);
            grupoDial.alpha = Mathf.Lerp(desde, 0f, k);
            grupoDial.transform.localScale = Vector3.one * Mathf.Lerp(1f, 0.9f, k);
            yield return null;
        }
        grupoDial.alpha = 0f;
        grupoDial.transform.localScale = Vector3.one;
        grupoDial.gameObject.SetActive(false);
    }

    void ActualizarDial()
    {
        var puntero = Pointer.current;
        if (puntero == null || perillaDial == null) return;
        Vector2 pos = puntero.position.ReadValue();
        Camera camUI = CamaraUI();
        Vector2 centro = RectTransformUtility.WorldToScreenPoint(camUI, perillaDial.position);
        float angulo = Mathf.Atan2(pos.y - centro.y, pos.x - centro.x) * Mathf.Rad2Deg - 90f;   // 0 = arriba, positivo = izquierda

        if (!girando && puntero.press.wasPressedThisFrame)
        {
            // vale tocar sobre la perilla o cerca de ella (fácil con el dedo)
            var rt = grupoDial.transform as RectTransform;
            if (RectTransformUtility.RectangleContainsScreenPoint(rt, pos, camUI) || Vector2.Distance(pos, centro) < Screen.height * 0.2f)
            {
                girando = true;
                anguloPrevio = angulo;
                if (manitoGira != null) manitoGira.gameObject.SetActive(false);
            }
        }
        if (!girando) return;
        if (puntero.press.isPressed)
        {
            float delta = Mathf.DeltaAngle(anguloPrevio, angulo);
            anguloPrevio = angulo;
            anguloDial = Mathf.Clamp(anguloDial + delta, -anguloBajo, anguloBajo);
            AplicarDial();
        }
        else girando = false;
    }

    void AplicarDial()
    {
        if (perillaDial != null) perillaDial.localEulerAngles = new Vector3(0f, 0f, anguloDial);
        // izquierda (+) baja el umbral, derecha (-) lo sube
        float k = anguloDial / Mathf.Max(1f, anguloBajo);
        umbral = k >= 0f ? Mathf.Lerp(umbralNormal, umbralBajo, k) : Mathf.Lerp(umbralNormal, umbralAlto, -k);
        AplicarMedidor();
    }

    // ---------------------------------------------------------------- efectos

    IEnumerator Pulsos(Vector3 desde, Color color, int cantidad)
    {
        Vector3 hasta = destinoPulsos != null ? destinoPulsos.position : transform.position;
        float viaje = 1.1f;
        for (int i = 0; i < cantidad; i++)
        {
            StartCoroutine(UnPulso(desde, hasta, color, viaje));
            yield return new WaitForSeconds(0.12f);
        }
        yield return new WaitForSeconds(viaje);
    }

    IEnumerator UnPulso(Vector3 desde, Vector3 hasta, Color color, float duracion)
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
        Vector3 medio = (desde + hasta) * 0.5f + Vector3.up * 2.5f;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / duracion);
            Vector3 a = Vector3.Lerp(desde, medio, k), b = Vector3.Lerp(medio, hasta, k);
            bola.transform.position = Vector3.Lerp(a, b, k);
            yield return null;
        }
        if (r.material != null) Destroy(r.material);
        Destroy(bola);
    }

    IEnumerator BrilloNeurona(float fuerza, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            brilloDisparo = fuerza * (1f - Mathf.Clamp01(x / duracion));
            AplicarBrillo();
            yield return null;
        }
        brilloDisparo = 0f;
        AplicarBrillo();
    }

    void AplicarBrillo()
    {
        for (int i = 0; i < matsNeurona.Count; i++)
            if (matsNeurona[i] != null) matsNeurona[i].SetColor("_EmissionColor", emisionBase[i] + colorDisparo * (2.5f * brilloDisparo));
    }

    IEnumerator Celebrar()
    {
        if (animGuia != null && TieneParametro(animGuia, "Aplaudir")) animGuia.SetBool("Aplaudir", true);
        StartCoroutine(BrilloNeurona(1f, 1.6f));
        yield return Chispa();
        yield return new WaitForSeconds(1.4f);
        if (animGuia != null && TieneParametro(animGuia, "Aplaudir")) animGuia.SetBool("Aplaudir", false);
    }

    void Update()
    {
        if (!activo) return;
        if (enPuzzle) ActualizarArrastre();
        if (enDial) ActualizarDial();
        ActualizarBrilloPuertas();
        if (chispa != null && chispa.gameObject.activeSelf && camara != null) chispa.transform.rotation = camara.transform.rotation;
        // la línea del umbral late suave para que se note dónde está
        if (matLinea != null)
        {
            float latido = 1.4f + 0.9f * (0.5f + 0.5f * Mathf.Sin(Time.time * 3f));
            matLinea.SetColor("_BaseColor", colorLinea);
            matLinea.SetColor("_EmissionColor", colorLinea * latido);
        }
    }

    // ---------------------------------------------------------------- preparación

    void PrepararEscena()
    {
        foreach (var p in puertas)
        {
            if (p == null) continue;
            if (p.hoja != null) p.posHoja = p.hoja.position;
            if (p.estimulo != null) { p.escalaEstimulo = p.estimulo.localScale; p.estimulo.gameObject.SetActive(false); }
            if (p.tarjeta != null) p.posTarjeta = p.tarjeta.anchoredPosition;
        }
        foreach (var r in brilloNeurona)
        {
            if (r == null) continue;
            foreach (var m in r.materials)   // copias propias para no tocar los materiales del proyecto
            {
                if (!m.HasProperty("_EmissionColor")) continue;
                m.EnableKeyword("_EMISSION");
                matsNeurona.Add(m);
                emisionBase.Add(m.GetColor("_EmissionColor"));
            }
        }
        if (chispa != null) chispa.gameObject.SetActive(false);
        if (medidor != null) { escalaMedidor = medidor.localScale; medidor.gameObject.SetActive(false); }
        matsPuerta =new List<Material>[puertas.Length];
        emisionPuerta = new List<Color>[puertas.Length];
        brilloPuerta = new float[puertas.Length];
        for (int i = 0; i < puertas.Length; i++)
        {
            matsPuerta[i] = new List<Material>();
            emisionPuerta[i] = new List<Color>();
            var p = puertas[i];
            if (p == null) continue;
            var rs = new List<Renderer>();
            if (p.marco != null) rs.Add(p.marco);
            if (p.hoja != null) { var rh = p.hoja.GetComponent<Renderer>(); if (rh != null) rs.Add(rh); }
            foreach (var r in rs)
                foreach (var m in r.materials)   // copias propias
                {
                    if (!m.HasProperty("_EmissionColor")) continue;
                    m.EnableKeyword("_EMISSION");
                    matsPuerta[i].Add(m);
                    emisionPuerta[i].Add(m.GetColor("_EmissionColor"));
                }
        }
        // copias propias para que el relleno y la línea brillen sin tocar los materiales del modelo
        matRelleno = MaterialBrillante(pivoteRelleno);
        matLinea = MaterialBrillante(lineaUmbral);
        if (luzDisparo != null) { luzDisparo.intensity = 0f; luzDisparo.color = colorDisparo; }
    }

    void ActualizarBrilloPuertas()
    {
        if (matsPuerta == null) return;
        int bajoDedo = -1;
        if (enPuzzle && arrastrando && Pointer.current != null) bajoDedo = PuertaEnPantalla(Pointer.current.position.ReadValue());
        for (int i = 0; i < puertas.Length; i++)
        {
            var p = puertas[i];
            if (p == null) continue;
            float meta = 0f;
            if (enPuzzle && !p.abierta)
                meta = i == bajoDedo ? 1f : (elegida >= 0 ? 0.45f + 0.25f * Mathf.Sin(Time.time * 4f) : arrastrando ? 0.35f : 0.12f + 0.12f * (0.5f + 0.5f * Mathf.Sin(Time.time * 2.4f + i)));
            brilloPuerta[i] = Mathf.MoveTowards(brilloPuerta[i], meta, Time.deltaTime * 4f);
            for (int k = 0; k < matsPuerta[i].Count; k++)
                matsPuerta[i][k].SetColor("_EmissionColor", emisionPuerta[i][k] + p.color * (0.9f * brilloPuerta[i]));
        }
    }

    static Material MaterialBrillante(Transform t)
    {
        var r = t != null ? t.GetComponent<Renderer>() : null;
        if (r == null) return null;
        var mats = r.materials;
        foreach (var m in mats) { m.EnableKeyword("_EMISSION"); }
        return mats.Length > 0 ? mats[mats.Length - 1] : null;   // la última es la parte que brilla ("Luz" en la línea)
    }

    void PrepararUI()
    {
        if (botonContinuar != null) botonContinuar.onClick.AddListener(PulsarContinuar);
        if (botonSuave != null) botonSuave.onClick.AddListener(() => Tocar(0));
        if (botonFuerte != null) botonFuerte.onClick.AddListener(() => Tocar(1));
        if (botonMuyFuerte != null) botonMuyFuerte.onClick.AddListener(() => Tocar(2));
        if (textoNombre != null) { colorEtiquetaGuia = textoNombre.color; alineacionEtiquetaGuia = textoNombre.horizontalAlignment; posEtiquetaGuia = textoNombre.rectTransform.anchoredPosition; }
        foreach (var g in new[] { bandeja, panelToques, grupoDial })
            if (g != null) { g.alpha = 0f; g.blocksRaycasts = false; g.gameObject.SetActive(false); }
        if (manitoGira != null) manitoGira.gameObject.SetActive(false);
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

    // ---------------------------------------------------------------- personajes

    void ColocarPersonajes()
    {
        if (jugador != null && puntoJugador != null) { jugador.transform.position = puntoJugador.position; MirarA(jugador.transform, mirarHacia); }
        if (guia != null)
        {
            guia.gameObject.SetActive(true);
            if (puntoGuia != null) { guia.position = puntoGuia.position; MirarA(guia, mirarHacia); }
        }
        ReproducirYa(animJugador, animIdleJugador);
        ReproducirYa(animGuia, animIdleGuia);
    }

    void MirarA(Transform t, Transform objetivo)
    {
        if (objetivo == null) return;
        Vector3 dir = objetivo.position - t.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.LookRotation(dir);
    }

    void Senalar()
    {
        if (animGuia != null && animGuia.isActiveAndEnabled) StartCoroutine(AnimarYVolver(animGuia, animSenalarGuia, animIdleGuia, 3.4f));
    }

    IEnumerator AnimarYVolver(Animator anim, string estado, string vuelta, float duracion)
    {
        if (!TieneEstado(anim, estado)) yield break;
        anim.CrossFade(estado, 0.25f);
        yield return new WaitForSeconds(duracion);
        if (anim != null && anim.isActiveAndEnabled) anim.CrossFade(vuelta, 0.4f);
    }

    static bool TieneEstado(Animator anim, string estado)
    {
        return anim != null && anim.isActiveAndEnabled && anim.HasState(0, Animator.StringToHash(estado));
    }

    static bool TieneParametro(Animator anim, string nombre)
    {
        foreach (var p in anim.parameters) if (p.name == nombre) return true;
        return false;
    }

    // ---------------------------------------------------------------- cámara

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

    IEnumerator HablaGuia(string frase)
    {
        GuiaHablando(true);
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

    // ---------------------------------------------------------------- ayudas

    static IEnumerator Rebote(Transform t, float duracion, bool mantenerEscala)
    {
        Vector3 baseEscala = mantenerEscala ? t.localScale : Vector3.one;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            t.localScale = baseEscala * (1f + 0.08f * Mathf.Sin(Mathf.Clamp01(x / duracion) * Mathf.PI));
            yield return null;
        }
        t.localScale = baseEscala;
    }

    static IEnumerator Aparecer(Transform t, Vector3 escala, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / duracion);
            float e = 1f + 0.12f * Mathf.Sin(k * Mathf.PI) ;
            t.localScale = escala * Mathf.SmoothStep(0f, 1f, k) * e;
            yield return null;
        }
        t.localScale = escala;
    }

    IEnumerator ManitoMedidor()
    {
        var grupo = manitoMedidor.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = manitoMedidor.gameObject.AddComponent<CanvasGroup>();
        grupo.blocksRaycasts = false;
        grupo.alpha = 0f;
        manitoMedidor.gameObject.SetActive(true);
        Camera camUI = CamaraUI();
        float t = 0f;
        while (manitoActiva || grupo.alpha > 0f)
        {
            t += Time.deltaTime;
            grupo.alpha = Mathf.MoveTowards(grupo.alpha, manitoActiva ? 1f : 0f, Time.deltaTime * 3f);
            if (camara != null && lineaUmbral != null)
            {
                // la manito está de lado, a la derecha, y su dedo señala la punta amarilla de la línea
                var r = lineaUmbral.GetComponent<Renderer>();
                Vector2 pantalla = camara.WorldToScreenPoint(lineaUmbral.position);
                if (r != null)
                {
                    Bounds b = r.bounds;
                    float mejorX = float.MinValue;
                    for (int k = 0; k < 8; k++)
                    {
                        Vector3 esquina = b.center + Vector3.Scale(b.extents, new Vector3((k & 1) == 0 ? -1 : 1, (k & 2) == 0 ? -1 : 1, (k & 4) == 0 ? -1 : 1));
                        Vector3 s = camara.WorldToScreenPoint(esquina);
                        if (s.x > mejorX) { mejorX = s.x; pantalla.x = s.x; }
                    }
                    pantalla.y = camara.WorldToScreenPoint(b.center).y;
                }
                pantalla.x += Screen.height * (0.02f + 0.015f * Mathf.Sin(t * 5f));
                RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)manitoMedidor.parent, pantalla, camUI, out Vector2 local);
                manitoMedidor.anchoredPosition = local;
            }
            yield return null;
        }
        manitoMedidor.gameObject.SetActive(false);
    }

    void MoverPuertas(float dy)
    {
        foreach (var p in puertas)
        {
            if (p == null) continue;
            foreach (var t in new[] { p.marco != null ? p.marco.transform : null, p.hoja, p.icono })
                if (t != null) StartCoroutine(MoverMundo(t, t.position, t.position + Vector3.up * dy, 1.1f));
        }
    }

    static IEnumerator Desaparecer(Transform t, float duracion)
    {
        Vector3 desde = t.localScale;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            t.localScale = desde * (1f - Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
        t.localScale = desde;
        t.gameObject.SetActive(false);
    }

    static IEnumerator MoverMundo(Transform t, Vector3 desde, Vector3 hasta, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            t.position = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
        t.position = hasta;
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
