using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Capítulo 4 · Sala 3 «Investigar las cuatro habitaciones». La alarmita se esconde detrás de una puerta. El guía y el
/// jugador las van abriendo solos: primer plano de la puerta, adentro está ella viviendo ese ruido, y el jugador solo
/// responde si a él también le pasa (o escribe lo suyo). Luego ella sale corriendo y se esconde en la siguiente.
/// </summary>
public class Cap4Sala3Habitaciones : MonoBehaviour
{
    [System.Serializable]
    public class Cuarto
    {
        public string nombre;
        [Tooltip("Se guarda con este nombre: Cap4_Ruido_<clave> (1 = sí, 2 = no, 3 = escribió lo suyo)")]
        public string clave;
        [Tooltip("Lo que hay detrás de la puerta: solo se enciende al abrirla")]
        public GameObject adentro;
        [Tooltip("Penumbra que se ve tras la puerta mientras el cuarto está apagado")]
        public GameObject penumbra;
        [Tooltip("La hoja, con el pivote en la bisagra")]
        public Transform hoja;
        public Transform manija;
        [Tooltip("Luz alrededor de la puerta mientras el guía la nombra")]
        public HaloPuertaCap4 halo;
        public Transform puntoAlarmita;
        [Tooltip("Opcional: por dónde brinca antes de llegar a su punto (por ejemplo, para subirse a la cama)")]
        public Transform puntoSalto;
        [Tooltip("Opcional: cámara adentro solo para este cuarto (medida desde el centro de su puerta, como las demás)")]
        public Transform camaraPropia;
        [Tooltip("Opcional: a dónde se aleja la cámara cuando entran el guía y el jugador (medida desde el centro de su puerta)")]
        public Transform camaraLlegan;
        [Tooltip("Lo que ella tiene en la mano o encima en este cuarto (opcional)")]
        public Transform objeto;
        public Light luz;
        public float fuerzaLuz = 60f;
        [ColorUsage(false)] public Color ambiente = new Color(0.45f, 0.5f, 0.66f);
        [Tooltip("El ruido del cuarto: se oye bajito en el pasillo y más fuerte adentro")]
        public AudioSource ruido;
        [Range(0f, 1f)] public float volumenRuido = 0.5f;

        [TextArea] public string frasePuerta;
        [TextArea] public string gritoAlarma;
        [TextArea] public string fraseGuia;
        [Tooltip("Opcional: una frase más del guía, que lleva a la pregunta")]
        [TextArea] public string fraseGuia2;
        [TextArea] public string respuestaSi;
        [TextArea] public string respuestaNo;
        public string gritoEscape;
        [Tooltip("Neblina del arco: con ella la puerta se queda abierta y deja ver un poquito del cuarto hasta que la cruzan")]
        public VeloPuertaCap4 velo;
        [Tooltip("Cuando la cámara va entrando (por ejemplo, que empiecen las voces)")]
        public UnityEvent alEntrar;
        [Tooltip("Cuando el guía y el jugador ya entraron, antes de que él hable (por ejemplo, prender la luz)")]
        public UnityEvent alRevelar;
        public float segundosRevelar;
        [Tooltip("Cuánto se mira el cuarto antes de que ella hable")]
        public float segundosMirar = 1.8f;
        [Tooltip("Cuánto se mira el cuarto ya en calma, antes de que ella se escape")]
        public float segundosCalma;
        [Tooltip("La luz blanca que llena la puerta cuando el cuarto ya se completó")]
        public LuzPuertaCap4 luzLista;
        [Tooltip("Cuando el jugador ya respondió (por ejemplo, que el cuarto se calme)")]
        public UnityEvent alResponder;
        [System.NonSerialized] public bool completado, abierta, encendida;
    }

    [Header("Escena")]
    public GameObject escenario;
    public GameObject escenarioAnterior;
    public Cuarto[] cuartos;
    [Tooltip("Dónde conversan en el pasillo, al llegar")]
    public Transform charlaJugador;
    public Transform charlaGuia;
    [Tooltip("De dónde vienen caminando")]
    public Transform inicioCaminata;
    public float velocidadCaminata = 4.6f;

    [Header("Cámaras del pasillo")]
    public Transform puntoCamaraInicio;
    public Transform puntoCamaraGeneral;

    [Header("En cada puerta (medidas desde el centro de la puerta)")]
    [Tooltip("Primer plano de la puerta")]
    public Transform camaraPuerta;
    [Tooltip("Adentro, mirando a la alarmita")]
    public Transform camaraAdentro;
    [Tooltip("De vuelta en el pasillo, para verla correr a la otra puerta")]
    public Transform camaraEscape;
    [Tooltip("Dónde se paran el guía (A) y el jugador (B) dentro del cuarto, y de dónde entran")]
    public Transform puntoGuia, puntoJugador, entraGuia, entraJugador;
    [Tooltip("Dónde esperan frente a la puerta, detrás de la cámara")]
    public Transform esperaGuia, esperaJugador;
    public float anguloAbierta = 150f;
    [Tooltip("Cuánto tarda en abrirse la puerta a la que ella va corriendo")]
    public float segundosAbrir = 1.7f;

    [Header("Alarmita")]
    public AlarmitaCap4 alarmita;
    public Transform alarmitaDesde;
    [Tooltip("Al llegar se pasa de largo hasta aquí, se devuelve y se mete en la primera puerta")]
    public Transform alarmitaPasa;
    public GameObject etiquetaAlarma;
    [Tooltip("Después de la última puerta se choca con la pared (medido desde el centro de esa puerta)")]
    public Vector3 paredChoque = new Vector3(-17.5f, 0.1f, 2.9f);

    [Header("Luz")]
    public Light luzPasillo;
    [ColorUsage(false)] public Color ambientePasillo = new Color(0.52f, 0.47f, 0.64f);
    public float fuerzaPasillo = 0.55f, fuerzaPasilloAdentro = 0.25f;

    [Header("Pregunta")]
    public Cap2PanelEscribir panel;
    public string pregunta = "¿A ti también te pasa?";
    public string opcionSi = "Sí, me pasa.", opcionNo = "A mí no.";

    [Header("Sonido")]
    public AudioClip musica;
    public AudioClip sonidoPortazo, sonidoCrujido, sonidoChoque;
    [Range(0f, 1f)] public float volumen = 0.7f;

    [Header("Frases")]
    [TextArea] public string fraseAlerta = "Hay cosas que mantienen a esta casa siempre alerta.";
    [TextArea] public string fraseInvestigar = "¡Vamos a investigar las cuatro habitaciones!";

    [Header("Al terminar")]
    [Header("El final: las cuatro puertas ya blancas")]
    [Tooltip("Desde dónde se ven las cuatro puertas completas")]
    public Transform camaraFinal;
    public Transform finalAlarmita, finalGuia, finalJugador;
    [Tooltip("Por dónde sale corriendo después del «¡Ni loca!»")]
    public Transform salidaAlarmita;
    public CanvasGroup letrero;
    public TMP_Text textoLetrero;
    [TextArea] public string fraseRuidos = "Cada cuarto le suma ruido a la casa: lo que no funcionó, la confusión, las presiones y el miedo.";
    [TextArea] public string fraseLena = "Son como leña para la alarma. ¡Pero nadie tiene la culpa!";
    [TextArea] public string fraseAhora = "Y ahora que sabes cuáles son, ya puedes hacer algo con ellos.";
    [Tooltip("Si dijo que no a todo, en vez de la anterior")]
    [TextArea] public string fraseTranquila = "¡Qué casa tan tranquila! Igual es bueno conocer estos ruidos.";
    [TextArea] public string fraseLetrero = "No es tu culpa. Son ruidos, y se pueden ir bajando.";
    public string fraseNiLoca = "¿Bajarme el volumen? ¡Ni loca!";
    public string fraseSeVa = "¡Ahí va otra vez! Ven, no la dejemos sola.";

    public UnityEvent alTerminar;

    public const string ClaveRuido = "Cap4_Ruido_";
    public const string ClaveCompletada = "Cap4_Sala3_Completada";

    DialogoCap2 D => DialogoCap2.I;
    Color[] ambienteAntes;
    Color ambienteMeta;
    int dentro = -1;
    float[] ruidoMeta;
    int siVeces;

    void Awake()
    {
        ruidoMeta = new float[cuartos.Length];
        foreach (var c in cuartos)
        {
            Mostrar(c, false);
            if (c.objeto != null) c.objeto.gameObject.SetActive(false);
            if (c.luz != null) c.luz.intensity = 0f;
        }
        panel.gameObject.SetActive(false);
        escenario.SetActive(false);
    }

    // al salir de la última puerta caminan en curva, lejos de la pared (CaminarJuntos va en línea recta)
    (Transform quien, Vector3 desde, Vector3 hasta)[] curvas;
    const float Curva = 5f;

    void LateUpdate()
    {
        if (curvas == null) return;
        foreach (var (quien, desde, hasta) in curvas)
        {
            Vector3 d = hasta - desde; d.y = 0f;
            float largo = d.magnitude;
            if (largo < 0.1f) continue;
            d /= largo;
            Vector3 n = new Vector3(-d.z, 0f, d.x);
            if (n.z < 0f) n = -n;   // siempre hacia el centro del pasillo
            float k = Mathf.Clamp01(Vector3.Dot(quien.position - desde, d) / largo);
            quien.position += n * (Curva * Mathf.Sin(k * Mathf.PI));
            Vector3 frente = d + n * (Curva * Mathf.PI / largo * Mathf.Cos(k * Mathf.PI));
            if (k < 0.97f) quien.rotation = Quaternion.LookRotation(frente);
        }
    }

    void Update()
    {
        if (!escenario.activeSelf || ambienteAntes == null) return;
        float suave = 1f - Mathf.Exp(-2.5f * Time.deltaTime);
        Color c = Color.Lerp(RenderSettings.ambientSkyColor, ambienteMeta, suave);
        Ambiente(c);
        luzPasillo.intensity = Mathf.Lerp(luzPasillo.intensity, dentro < 0 ? fuerzaPasillo : fuerzaPasilloAdentro, suave);
        for (int i = 0; i < cuartos.Length; i++)
        {
            var k = cuartos[i];
            if (k.luz != null) k.luz.intensity = Mathf.Lerp(k.luz.intensity, dentro == i || k.encendida ? k.fuerzaLuz : 0f, suave);
            if (k.ruido != null) k.ruido.volume = Mathf.Lerp(k.ruido.volume, ruidoMeta[i] * k.volumenRuido, suave);
        }
    }

    static void Ambiente(Color c)
    {
        RenderSettings.ambientSkyColor = c;
        RenderSettings.ambientEquatorColor = c * 0.94f;
        RenderSettings.ambientGroundColor = c * 0.8f;
    }

    /// <summary>Cambia la luz del cuarto donde están (por ejemplo, cuando se prende una lámpara).</summary>
    public void CambiarAmbiente(Color c) { if (dentro >= 0) ambienteMeta = c; }

    public void Empezar() => StartCoroutine(Secuencia());

    IEnumerator Secuencia()
    {
        int primera = 0;
#if UNITY_EDITOR
        // atajos del menú «Prueba Cap 4»: empieza justo cuando la alarmita se escapa de esa puerta
        int prueba = UnityEditor.EditorPrefs.GetInt(Cap4Llegada.ClavePrueba, 0) - 10;
        if (prueba >= 1 && prueba <= cuartos.Length) { yield return SaltarHasta(prueba - 1); primera = prueba; }
#endif
        if (primera == 0) yield return Llegar();
        for (int i = primera; i < cuartos.Length; i++)
        {
            if (cuartos[i].adentro == null) yield break;   // mientras se construyen los demás cuartos
            yield return AbrirPuerta(i);
            yield return Encontrarla(i);
            yield return Responder(i);
            yield return Escaparse(i);
        }
        if (camaraFinal != null) yield return Final();
        Progreso.Marcar(ClaveCompletada);
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- llegar

    /// Enciende el pasillo con su luz.
    void Preparar()
    {
        if (escenarioAnterior != null) escenarioAnterior.SetActive(false);
        ambienteAntes = new[] { RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor };
        ambienteMeta = ambientePasillo;
        Ambiente(ambientePasillo);
        luzPasillo.intensity = fuerzaPasillo;
        escenario.SetActive(true);
    }

#if UNITY_EDITOR
    /// Solo para probar: todos adentro del cuarto i, ya respondido, y ella se escapa.
    IEnumerator SaltarHasta(int i)
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        var c = cuartos[i];
        siVeces = 1;   // en la prueba, como si hubiera dicho que sí
        yield return D.CambiarEscena(() =>
        {
            Preparar();
            for (int k = 0; k < i; k++) { cuartos[k].completado = true; cuartos[k].hoja.gameObject.SetActive(false); cuartos[k].luzLista.Prender(); }
            Mostrar(c, true);
            Penumbras(i, false);
            Girar(c, anguloAbierta);
            dentro = i;
            ambienteMeta = c.ambiente;
            Ambiente(c.ambiente);
            if (c.objeto != null) c.objeto.gameObject.SetActive(true);
            alarmita.gameObject.SetActive(true);
            alarmita.transform.SetPositionAndRotation(c.puntoAlarmita.position, c.puntoAlarmita.rotation);
            alarmita.Animar(AlarmitaCap4.Animo.Asustada);
            // un pasito, para que los dos queden de pie
            Vector3 g = En(puntoGuia, i).position, j = En(puntoJugador, i).position, paso = Vector3.right * 1.5f;
            StartCoroutine(Cap4Comun.Hacer(D.CaminarJuntos(j + paso, j, g + paso, g, velocidadCaminata), () =>
            {
                if (dentro != i) return;
                StartCoroutine(Cap4Comun.Mirar(D.guia, alarmita.transform.position, 0.3f));
                StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, alarmita.transform.position, 0.3f));
            }));
            Pose ad = En(c.camaraPropia != null ? c.camaraPropia : camaraAdentro, i);
            D.PonerCamara(ad.position, ad.rotation);
        });
        yield return new WaitForSeconds(0.8f);
        yield return Escaparse(i);
    }
#endif

    /// Se ven las cuatro puertas abiertas, la alarmita se mete por la primera y ¡pum!, se cierran todas.
    IEnumerator Llegar()
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        Vector3 j = charlaJugador.position, g = charlaGuia.position, atras = inicioCaminata.position - (j + g) * 0.5f;
        bool llegaron = false, escondida = false;
        yield return D.CambiarEscena(() =>
        {
            Preparar();
            // las hojas no se ven hasta que se cierran de golpe: al principio son solo arcos oscuros
            foreach (var c in cuartos) { Girar(c, 100f); c.hoja.gameObject.SetActive(false); }
            D.PonerCamara(puntoCamaraInicio);
            alarmita.gameObject.SetActive(true);
            alarmita.transform.position = alarmitaDesde.position;
            alarmita.Animar(AlarmitaCap4.Animo.Asustada);
            StartCoroutine(Cap4Comun.Hacer(Esconderse(0, alarmitaDesde.position, alarmitaPasa), () => escondida = true));
            StartCoroutine(Cap4Comun.Hacer(D.CaminarJuntos(j + atras, j, g + atras, g, velocidadCaminata), () => llegaron = true));
        });
        while (!escondida) yield return null;
        for (int i = 1; i < cuartos.Length; i++) { StartCoroutine(Portazo(i)); yield return new WaitForSeconds(0.28f); }
        for (int i = 0; i < ruidoMeta.Length; i++) ruidoMeta[i] = 0.12f;   // se oyen bajito detrás de las puertas
        yield return new WaitForSeconds(0.5f);
        yield return D.MoverCamara(puntoCamaraGeneral, 2.8f);
        while (!llegaron) yield return null;
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, j + charlaJugador.forward * 9f, 0.8f));
        StartCoroutine(Cap4Comun.Mirar(D.guia, g + charlaGuia.forward * 9f, 0.8f));
        yield return D.Guia(fraseAlerta);
        yield return D.Guia(fraseInvestigar);
    }

    /// Corre hasta la puerta, entra, se arrincona donde la hoja no la toca y la cierra de golpe.
    IEnumerator Esconderse(int i, Vector3 desde, Transform pasa = null)
    {
        Vector3 p = Puerta(i).position;
        alarmita.transform.position = desde;
        if (pasa != null)
        {
            // una sola curva redonda que gira antes de la puerta y entra por el centro (sin rozar el marco)
            yield return alarmita.CorrerCurva(new[] { p + new Vector3(10f, 0.25f, 12.5f), p + new Vector3(3.5f, 0.2f, 9.5f), p + new Vector3(0.6f, 0.15f, 4f),
                p + new Vector3(0.6f, 0.15f, -1.5f), p + new Vector3(2.5f, 0.1f, -7f), p + new Vector3(8.2f, 0.1f, -14f) }, 13f, null, 1.1f);
        }
        else yield return alarmita.CorrerCurva(new[] { p + new Vector3(-4f, 0.2f, 8f), p + new Vector3(0f, 0.15f, 0f), p + new Vector3(2.5f, 0.1f, -7f), p + new Vector3(8.2f, 0.1f, -14f) }, 13f, null, 1.1f);
        yield return Portazo(i);
        alarmita.gameObject.SetActive(false);
    }

    /// De un cuarto al otro en una sola media luna: sale por su puerta, da la vuelta redonda y entra por la siguiente.
    IEnumerator Huir(int i, int sigue)
    {
        Vector3 p = Puerta(i).position, q = Puerta(sigue).position;
        var s = cuartos[sigue];
        bool lista = s.velo != null && s.adentro != null;
        float m = (q.x - p.x) * 0.5f;
        Vector3 a = p + new Vector3(-2.5f, 0.1f, -5f), b = p + new Vector3(-3.2f, 0.15f, 1f), c = p + new Vector3(m * 0.55f, 0.2f, 6.4f), medio = p + new Vector3(m, 0.2f, 8.2f);
        Vector3 d = q + new Vector3(-m * 0.5f, 0.2f, 6.4f), e = q + new Vector3(1.4f, 0.15f, 0.5f), f = q + new Vector3(0f, 0.1f, -6f);
        if (lista) yield return alarmita.CorrerCurva(s.puntoSalto != null ? new[] { a, b, c, medio, d, e, f, s.puntoSalto.position, s.puntoAlarmita.position } : new[] { a, b, c, medio, d, e, f, s.puntoAlarmita.position }, 13f, s.puntoAlarmita.position + s.puntoAlarmita.forward * 9f, 1.1f);
        else
        {
            // ese cuarto todavía no existe: se arrincona y la cierra de golpe
            yield return alarmita.CorrerCurva(new[] { a, b, c, medio, d, e, f, q + new Vector3(8.2f, 0.1f, -14f) }, 13f, null, 1.1f);
            yield return Portazo(sigue);
            alarmita.gameObject.SetActive(false);
        }
    }

    /// Ya no quedan puertas: sale corriendo, se choca suavecito con la pared y queda mareada.
    IEnumerator Chocar(Vector3 p)
    {
        Vector3 pared = p + paredChoque;
        yield return alarmita.CorrerCurva(new[] { p + new Vector3(-2.5f, 0.1f, -5f), p + new Vector3(-3.2f, 0.15f, 1f), p + new Vector3(-9f, 0.2f, 7.5f), pared + new Vector3(2.5f, 0f, 3f), pared }, 13f, null, 1.1f);
        CinematicaDescensoCap3.Sonido(sonidoChoque, volumen);
        alarmita.Empujar(Vector3.forward);
        alarmita.mareada = true;
        yield return alarmita.CorrerCurva(new[] { pared + new Vector3(0.4f, 0f, 2.2f) }, 7f, null, 0.5f);
        yield return alarmita.Mirar(D.camara.transform.position, 0.7f);
        yield return new WaitForSeconds(1.2f);
        alarmita.mareada = false;
    }

    IEnumerator Abrir(Cuarto c, float segundos)
    {
        CinematicaDescensoCap3.Sonido(sonidoCrujido, volumen);
        for (float x = 0f; x < segundos; x += Time.deltaTime) { Girar(c, anguloAbierta * Mathf.SmoothStep(0f, 1f, x / segundos)); yield return null; }
        Girar(c, anguloAbierta);
        c.encendida = true;   // la luz del cuarto, cuando la hoja ya pasó (si no, le pega un destello)
    }

    IEnumerator OcultarEn(float espera) { yield return new WaitForSeconds(espera); yield return D.OcultarDialogo(); }

    // ---------------------------------------------------------------- puertas

    static void Mostrar(Cuarto c, bool si)
    {
        if (c.adentro != null) c.adentro.SetActive(si);
        if (c.penumbra != null) c.penumbra.SetActive(!si || c.adentro == null);
    }

    /// Adentro no se deben ver por los lados las cajas oscuras de las otras puertas.
    void Penumbras(int menos, bool si)
    {
        for (int k = 0; k < cuartos.Length; k++)
            if (k != menos && cuartos[k].penumbra != null) cuartos[k].penumbra.SetActive(si && !cuartos[k].completado);
    }

    /// El cuarto quedó listo: cuando la cámara ya salió, una luz blanca llena toda la puerta y detrás se apaga todo.
    IEnumerator Iluminar(int i)
    {
        var c = cuartos[i];
        c.completado = true;
        while (D.camara.transform.position.z < Puerta(i).position.z + 4f) yield return null;
        c.luzLista.Prender();
        while (!c.luzLista.Llena) yield return null;
        // ya nadie los ve: esperan detrás de la cámara (en el último cuarto no: salen caminando detrás de ella)
        if (!AlFinal(i))
        {
            D.guia.position = En(esperaGuia, i).position;
            D.Jugador.transform.position = En(esperaJugador, i).position;
        }
        c.hoja.gameObject.SetActive(false);
        if (c.adentro != null) c.adentro.SetActive(false);
    }

    Transform Puerta(int i) => cuartos[i].hoja.parent;

    static void Girar(Cuarto c, float angulo) => c.hoja.localRotation = Quaternion.Euler(0f, angulo, 0f);

    IEnumerator Portazo(int i)
    {
        float a = Angulo(i);
        cuartos[i].hoja.gameObject.SetActive(true);
        for (float x = 0f; x < 0.22f; x += Time.deltaTime) { Girar(cuartos[i], Mathf.Lerp(a, 0f, x * x / 0.0484f)); yield return null; }
        Girar(cuartos[i], 0f);
        CinematicaDescensoCap3.Sonido(sonidoPortazo, volumen);
        for (float x = 0f; x < 0.3f; x += Time.deltaTime) { Girar(cuartos[i], 4f * Mathf.Sin(x / 0.3f * Mathf.PI) * (1f - x / 0.3f)); yield return null; }
        Girar(cuartos[i], 0f);
    }

    float Angulo(int i) => Mathf.Repeat(cuartos[i].hoja.localEulerAngles.y, 360f);

    Pose En(Transform relativo, int i)
    {
        Vector3 centro = Puerta(i).position;
        return new Pose(centro + relativo.localPosition, relativo.localRotation);
    }

    /// El guía la presenta, la cámara llega de cerca, gira la manija y la puerta se abre despacito.
    IEnumerator AbrirPuerta(int i)
    {
        var c = cuartos[i];
        ruidoMeta[i] = 0.45f;
        Pose cerca = En(camaraPuerta, i);
        if (c.halo != null) c.halo.prendido = true;
        StartCoroutine(D.MoverCamara(cerca.position, cerca.rotation, 2.6f));
        yield return D.Guia(c.frasePuerta);
        yield return D.OcultarDialogo();

        // ya no se ven: esperan detrás de la cámara y entran después de ella
        D.guia.position = En(esperaGuia, i).position;
        D.Jugador.transform.position = En(esperaJugador, i).position;
        Penumbras(i, false);
        Pose ad = En(c.camaraPropia != null ? c.camaraPropia : camaraAdentro, i);
        if (c.abierta)
        {
            // ya estaba abierta y ella ya está adentro: la neblina se abre mientras la cruzamos
            c.abierta = c.encendida = false;
            if (c.halo != null) c.halo.prendido = false;
            ruidoMeta[i] = 1f;
            ambienteMeta = c.ambiente;
            dentro = i;
            StartCoroutine(D.MoverCamara(ad.position, ad.rotation, 2.4f));
            yield return new WaitForSeconds(0.5f);
            c.velo.puesto = false;
            yield return new WaitForSeconds(0.9f);
            c.alEntrar?.Invoke();
            yield return new WaitForSeconds(1f + c.segundosMirar);
            yield break;
        }
        Mostrar(c, true);
        alarmita.gameObject.SetActive(true);
        alarmita.transform.position = c.puntoAlarmita.position;
        alarmita.Animar(AlarmitaCap4.Animo.Asustada);
        alarmita.transform.rotation = c.puntoAlarmita.rotation;
        if (c.objeto != null) c.objeto.gameObject.SetActive(true);
        Quaternion quieta = c.manija.localRotation;
        for (float x = 0f; x < 0.7f; x += Time.deltaTime) { c.manija.localRotation = quieta * Quaternion.Euler(0f, 0f, -50f * Mathf.Sin(x / 0.7f * Mathf.PI)); yield return null; }
        c.manija.localRotation = quieta;
        CinematicaDescensoCap3.Sonido(sonidoCrujido, volumen);
        if (c.halo != null) c.halo.prendido = false;
        ruidoMeta[i] = 1f;
        ambienteMeta = c.ambiente;
        dentro = i;
        bool entro = false;
        for (float x = 0f; x < 1.9f; x += Time.deltaTime)
        {
            Girar(c, anguloAbierta * Mathf.SmoothStep(0f, 1f, x / 1.9f));
            if (!entro && x > 1f) { entro = true; StartCoroutine(D.MoverCamara(ad.position, ad.rotation, 2.6f)); }
            yield return null;
        }
        Girar(c, anguloAbierta);
        c.alEntrar?.Invoke();
        yield return new WaitForSeconds(c.segundosMirar);
    }

    // ---------------------------------------------------------------- adentro

    /// Ella grita su problema; el guía y el jugador entran, y él le responde tranquilo.
    IEnumerator Encontrarla(int i)
    {
        var c = cuartos[i];
        StartCoroutine(alarmita.Sonar(1.1f, 0.7f));
        yield return D.HablaVoz("Alarma", c.gritoAlarma, etiquetaAlarma);
        yield return D.OcultarDialogo();
        Pose g0 = En(entraGuia, i), g1 = En(puntoGuia, i), j0 = En(entraJugador, i), j1 = En(puntoJugador, i);
        if (c.camaraLlegan != null) { Pose lejos = En(c.camaraLlegan, i); StartCoroutine(D.MoverCamara(lejos.position, lejos.rotation, 1.8f)); }
        yield return D.CaminarJuntos(j0.position, j1.position, g0.position, g1.position, velocidadCaminata);
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, alarmita.transform.position, 0.6f));
        StartCoroutine(Cap4Comun.Mirar(D.guia, alarmita.transform.position, 0.6f));
        if (c.segundosRevelar > 0f)
        {
            yield return new WaitForSeconds(0.5f);
            c.alRevelar?.Invoke();
            yield return new WaitForSeconds(c.segundosRevelar);
        }
        yield return D.Guia(c.fraseGuia);
        if (!string.IsNullOrEmpty(c.fraseGuia2)) yield return D.Guia(c.fraseGuia2);
        yield return D.OcultarDialogo();
    }

    /// «¿A ti también te pasa?»: sí, no, o escribir lo suyo. Cada cuarto tiene su propia respuesta.
    IEnumerator Responder(int i)
    {
        var c = cuartos[i];
        yield return panel.Preguntar(pregunta, new[] { opcionSi, opcionNo }, true);
        bool no = !panel.Escribio && panel.Texto == DialogoCap2.Completar(opcionNo);
        Progreso.GuardarNumero(ClaveRuido + c.clave, panel.Escribio ? 3 : no ? 2 : 1);
        if (panel.Escribio) PlayerPrefs.SetString(ClaveRuido + c.clave + "_Texto", panel.Texto);
        if (!no) { ruidoMeta[i] = 0.5f; siVeces++; }
        c.alResponder?.Invoke();
        yield return D.Guia(no ? c.respuestaNo : c.respuestaSi);
        yield return D.OcultarDialogo();
        if (c.segundosCalma > 0f) yield return new WaitForSeconds(c.segundosCalma);
    }

    /// Suelta lo que tiene, pasa corriendo al lado de la cámara y se esconde en la puerta que sigue.
    IEnumerator Escaparse(int i)
    {
        var c = cuartos[i];
        int sigue = i + 1;
        alarmita.mareada = false;
        if (alarmita.Actual != AlarmitaCap4.Animo.Asustada) alarmita.Animar(AlarmitaCap4.Animo.Asustada);
        Vector3 p = Puerta(i).position;
        if (c.objeto != null) StartCoroutine(Soltar(c.objeto));
        bool escondida = false;
        if (sigue < cuartos.Length) StartCoroutine(Cap4Comun.Hacer(Huir(i, sigue), () => escondida = true));
        else if (finalAlarmita != null) StartCoroutine(Cap4Comun.Hacer(SalirAlFinal(p), () => escondida = true));
        else StartCoroutine(Cap4Comun.Hacer(Chocar(p), () => escondida = true));
        Pose fuera = sigue >= cuartos.Length && camaraFinal != null ? new Pose(camaraFinal.position, camaraFinal.rotation) : En(camaraEscape, i);
        dentro = -1;
        ambienteMeta = ambientePasillo;
        ruidoMeta[i] = 0f;
        yield return new WaitForSeconds(0.25f);
        if (AlFinal(i)) { StartCoroutine(CamaraAlFinal(p)); StartCoroutine(SalenDetras(i)); }
        else
        {
            // en arco: primero sale derecho por la puerta y después se va de lado (así no roza la columna)
            Vector3 ahora = D.camara.transform.position;
            StartCoroutine(D.MoverCamara(fuera.position, fuera.rotation, 1.9f, new Vector3(fuera.position.x, (ahora.y + fuera.position.y) * 0.5f, ahora.z)));
        }
        StartCoroutine(Iluminar(i));
        StartCoroutine(D.HablaVozYSigue("Alarma", c.gritoEscape, etiquetaAlarma));
        yield return new WaitForSeconds(1.3f);
        Penumbras(i, true);
        if (sigue < cuartos.Length && cuartos[sigue].velo != null && cuartos[sigue].adentro != null)
        {
            var s = cuartos[sigue];
            s.velo.Poner(segundosAbrir * 0.65f);
            while (!c.luzLista.Llena) yield return null;   // que por el arco no se asome el cuarto anterior
            Mostrar(s, true);
            Penumbras(sigue, false);
            s.abierta = true;
            StartCoroutine(Abrir(s, segundosAbrir));
            StartCoroutine(OcultarEn(0.5f));   // que se vea bien cómo entra
            // apenas cruza la puerta, el guía sigue
            while (alarmita.transform.position.z > Puerta(sigue).position.z - 3f) yield return null;
            yield break;
        }
        if (sigue < cuartos.Length)
        {
            for (float x = 0f; x < 1.2f; x += Time.deltaTime) { Girar(cuartos[sigue], 100f * Mathf.SmoothStep(0f, 1f, x / 1.2f)); yield return null; }
            StartCoroutine(D.OcultarDialogo());   // que se vea bien cómo entra
            while (!escondida) yield return null;
        }
        else
        {
            StartCoroutine(OcultarEn(0.5f));
            while (!escondida) yield return null;
        }
        while (!c.luzLista.Llena) yield return null;
        yield return new WaitForSeconds(0.5f);
    }

    // ---------------------------------------------------------------- el final

    /// Ellos salen detrás de ella por la última puerta, se ven las cuatro puertas ya blancas, el guía explica
    /// y ella, ni loca, sale corriendo otra vez.
    /// Sale derechito de la última puerta y se para en su sitio, mirando hacia la cámara.
    IEnumerator SalirAlFinal(Vector3 p)
    {
        // salta de la cama por un lado (sin atravesarla) y sale por el otro lado de la cámara (sin atravesarla)
        yield return alarmita.CorrerCurva(new[] { p + new Vector3(-6.8f, 6.3f, -24.5f), p + new Vector3(-10f, 0.1f, -20.5f), p + new Vector3(-9.5f, 0.1f, -12f),
            p + new Vector3(-8f, 0.1f, -5.5f), p + new Vector3(-3f, 0.15f, 1.5f), finalAlarmita.position }, 13f, null, 1.1f);
        yield return alarmita.Mirar(D.camara.transform.position, 0.5f);
    }

    /// Mirar «de serie»: hacia el otro, pero un poco abiertos hacia la cámara, para que se les vea la cara.
    Vector3 Abierto(Vector3 hacia, float cuanto) => Vector3.Lerp(hacia, camaraFinal.position, cuanto);

    bool AlFinal(int i) => i == cuartos.Length - 1 && finalAlarmita != null && camaraFinal != null;
    bool salieron;

    /// Cuando ella llega a la puerta, la cámara sale del cuarto en un solo movimiento suave hasta ver las cuatro puertas.
    IEnumerator CamaraAlFinal(Vector3 puerta)
    {
        while (alarmita.transform.position.z < puerta.z - 4f) yield return null;
        yield return D.MoverCamara(camaraFinal.position, camaraFinal.rotation, 2.8f);
    }

    /// El guía y el jugador salen caminando detrás de ella: hasta la puerta y de ahí a su sitio.
    IEnumerator SalenDetras(int i)
    {
        salieron = false;
        // en el cuarto se quedan mirándola; cuando la luz blanca ya tapa la puerta, salen de ella caminando
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, Puerta(i).position, 0.6f));
        StartCoroutine(Cap4Comun.Mirar(D.guia, Puerta(i).position, 0.6f));
        while (!cuartos[i].luzLista.Llena) yield return null;
        Vector3 lado = Vector3.right * 1.6f, puerta = Puerta(i).position + new Vector3(0f, 0.25f, -1.5f);
        curvas = new[] { (D.Jugador.transform, puerta - lado, finalJugador.position), (D.guia, puerta + lado, finalGuia.position) };
        yield return D.CaminarJuntos(puerta - lado, finalJugador.position, puerta + lado, finalGuia.position, 8f, 0f, 1.3f);
        curvas = null;
        salieron = true;
    }

    IEnumerator Final()
    {
        while (!salieron) yield return null;
        Vector3 ella = alarmita.transform.position, ellos = (finalGuia.position + finalJugador.position) * 0.5f;
        // la jugadora queda como la puso Vale: mirando hacia donde mira su punto
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, finalJugador.position + finalJugador.forward * 9f, 0.5f));
        StartCoroutine(Cap4Comun.Mirar(D.guia, Abierto(ella, 0.45f), 0.5f));
        yield return alarmita.Mirar(Abierto(ellos, 0.6f), 0.5f);
        yield return D.Guia(fraseRuidos);
        yield return D.Guia(fraseLena);
        yield return D.Guia(siVeces > 0 ? fraseAhora : fraseTranquila);
        yield return D.OcultarDialogo();
        if (letrero != null) yield return Cap4Comun.MostrarLetrero(letrero, textoLetrero, fraseLetrero);

        yield return alarmita.Mirar(D.camara.transform.position, 0.4f);
        alarmita.Animar(AlarmitaCap4.Animo.Asustada);
        StartCoroutine(alarmita.Sonar(1.1f, 0.7f));
        yield return D.HablaVoz("Alarma", fraseNiLoca, etiquetaAlarma);
        bool fuera = false;
        if (salidaAlarmita != null) StartCoroutine(Cap4Comun.Hacer(alarmita.CorrerCurva(new[] { salidaAlarmita.position }, 19f, null, 1.2f), () => fuera = true));
        else fuera = true;
        yield return new WaitForSeconds(0.25f);
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, salidaAlarmita != null ? salidaAlarmita.position : alarmita.transform.position, 0.5f));
        StartCoroutine(Cap4Comun.Mirar(D.guia, salidaAlarmita != null ? salidaAlarmita.position : alarmita.transform.position, 0.5f));
        if (!string.IsNullOrEmpty(fraseSeVa)) yield return D.GuiaYSigue(fraseSeVa);
        while (!fuera) yield return null;
        alarmita.gameObject.SetActive(false);
        yield return D.OcultarDialogo();
    }

    /// Se le escapa de las manitos y el viento se lo lleva dando vueltas.
    static IEnumerator Soltar(Transform t)
    {
        var tormenta = t.GetComponentInParent<TormentaCap4>();
        if (tormenta != null) tormenta.suelto = true;
        Vector3 p = t.position, f = p + new Vector3(-34f, 20f, -42f);
        Quaternion r = t.rotation;
        var piel = t.GetComponentInChildren<Renderer>();
        float piso = piel.bounds.min.y;
        for (float x = 0f; x < 1f; x += Time.deltaTime / 2.4f)
        {
            t.position = Vector3.Lerp(p, f, x * x) + Vector3.up * (4f * Mathf.Sin(x * Mathf.PI));
            t.rotation = r * Quaternion.Euler(140f * x, 60f * x, 300f * x);
            // que ninguna punta se meta en el suelo mientras da vueltas
            float hunde = Mathf.Lerp(piso, 0.4f, x / 0.12f) - piel.bounds.min.y;
            if (hunde > 0f) t.position += Vector3.up * hunde;
            yield return null;
        }
        t.gameObject.SetActive(false);
    }
}
