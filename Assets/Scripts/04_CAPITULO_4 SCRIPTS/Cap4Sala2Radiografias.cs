using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Capítulo 4 · Sala 2 «Las radiografías». Un cuarto de fisioterapia en penumbra: la pelota roza a la alarmita, llegan
/// dos radiografías y el jugador toca la de quien cree que tiene dolor. Ninguna es: no se puede saber mirándolas.
/// Los colores muestran la sorpresa (desgaste sin dolor, imagen limpia con dolor), decide qué haría un día con más
/// dolor (las dos valen), guarda un mito en el cajón y la alarmita se escapa por una puertita que sale al final.
/// </summary>
public class Cap4Sala2Radiografias : MonoBehaviour
{
    [Header("Escena")]
    public GameObject escenario;
    public GameObject escenarioAnterior;
    public Transform puntoPersonajes, inicioCaminata, finCaminata;
    public Vector3 separacion = new Vector3(1.9f, 0f, 0f);
    public float velocidadCaminata = 3.4f;
    [Tooltip("Dónde se paran para la pregunta del final (más al centro)")]
    public Transform puntoPregunta, puntoAlarmitaPregunta;
    public Vector3 separacionPregunta = new Vector3(1.6f, 0f, 0f);
    [Tooltip("Qué tanto miran hacia nosotros en la pregunta (0 = de lado, 1 = de frente)")]
    [Range(0f, 1f)] public float frenteGuia = 0.75f, frenteJugador = 0.6f;

    [Header("Cámaras")]
    public Transform puntoCamaraInicio;
    public Transform puntoCamaraGeneral, puntoCamaraPregunta;
    [Tooltip("Las dos radiografías mientras el guía habla (arriba del cuadro de diálogo)")]
    public Transform puntoCamaraRadiografias;
    [Tooltip("De frente y de cerca, para tocar una")]
    public Transform puntoCamaraElegir;
    [Tooltip("Primer plano de una sola radiografía: a qué distancia y cuánto más arriba de su centro")]
    public float distanciaDeCerca = 26f;
    public float altoDeCerca = 1f;
    public Transform puntoCamaraMito, puntoCamaraSubida;

    [Header("Alarmita")]
    public AlarmitaCap4 alarmita;
    public Transform alarmitaDesde, puntoAlarmita;
    [Tooltip("La etiqueta roja con su nombre, en el cuadro de diálogo")]
    public GameObject etiquetaAlarma;
    [Tooltip("La puertita alta: solo sale al final")]
    public Transform puertita;
    [Tooltip("Losas del camino de luz, en orden")]
    public Transform[] losas;
    [Tooltip("Escalones que salen de la pared, de abajo hacia arriba")]
    public Transform[] escalones;
    [Tooltip("Dónde va la cámara respecto a la alarmita: abajo y ya junto a la puertita")]
    public Vector3 camaraDetras = new Vector3(14f, 6f, 13f), camaraPuerta = new Vector3(7f, 7f, 21f);
    [Tooltip("Color que cubre la pantalla al pasar por la puertita")]
    public Color colorPuerta = new Color(0.98f, 0.855f, 0.675f);

    [Header("La pelota que la roza")]
    public Transform pelota;
    public Transform pelotaDesde, pelotaHasta;
    public float radioPelota = 2.9f, velocidadPelota = 7f;

    [Header("Radiografías (0 = izquierda en pantalla, imagen limpia; 1 = derecha, con desgaste)")]
    public Collider[] radiografias;
    [Tooltip("La lámina que llega y se ilumina")]
    public Renderer[] placas;
    [Tooltip("La misma lámina con los colores encendidos: se funde encima")]
    public Renderer[] laminasColor;
    [Tooltip("Brillo suave: el destello al tocar y el color al explicar")]
    public Renderer[] brillos;
    public Color[] colorBrillo = { new Color(0.2f, 0.95f, 0.65f, 0.2f), new Color(1f, 0.45f, 0.12f, 0.4f) };
    [Tooltip("Borde de luz que invita a elegir")]
    public Renderer[] bordes;
    public Color colorBorde = new Color(1f, 0.93f, 0.66f);
    [Tooltip("«Le duele mucho» y «No le duele»")]
    public GameObject[] carteles;
    [Tooltip("La equis suave de «esa no es»")]
    public GameObject[] marcas;
    [Tooltip("Luz azulita que cada radiografía echa sobre el cuarto")]
    public Light[] lucesPlaca;
    public float luzEncendida = 0.75f, luzPulso = 0.3f, luzTocada = 0.22f, fuerzaLuzPlaca = 75f;
    public RectTransform manito;
    [Tooltip("La pregunta arriba mientras elige")]
    public CanvasGroup preguntaArriba;
    public TMP_Text textoPreguntaArriba;

    [Header("Luz del cuarto")]
    public Light luzCuarto;
    [Tooltip("Lámpara cálida del rincón")]
    public Light lampara;
    [ColorUsage(false)] public Color ambienteCalma = new Color(0.44f, 0.48f, 0.68f);
    [ColorUsage(false)] public Color ambienteFoco = new Color(0.27f, 0.31f, 0.50f);
    public float cuartoCalma = 0.5f, cuartoFoco = 0.16f, lamparaCalma = 130f, lamparaFoco = 45f;

    [Header("El mito")]
    public Transform carta;
    public Collider cartaToque;
    public TMP_Text textoCarta;
    [Tooltip("El sello rojo «MITO» que le cae encima")]
    public Transform sello;
    [Tooltip("Luz cálida que deja el mueble como único protagonista")]
    public Light luzCajon;
    public float fuerzaLuzCajon = 220f;
    public Transform cajon;
    public float abrirCajon = 4.6f;

    [Header("Letrero")]
    public CanvasGroup letrero;
    public TMP_Text textoLetrero;

    [Header("Sonido")]
    public AudioClip musica;
    public AudioClip sonidoPelota, sonidoPlaca, sonidoColor, sonidoEsaNo;
    [Tooltip("Silbidito que baja, cae y se cierra el cajón")]
    public AudioClip sonidoMito;
    [Range(0f, 1f)] public float volumen = 0.75f;

    [Header("Frases")]
    public string gritoRoce = "¡Ay! ¡Me golpeó!";
    [TextArea] public string fraseRoce = "La pelota apenas la tocó... ¿Por qué se asustó tanto?";
    [TextArea] public string fraseSensible = "Sabes... al cuerpo también le pasa: a veces está tan sensible que algo suave duele mucho.";
    [TextArea] public string fraseDos = "Mira estas dos radiografías de espalda. A una persona le duele mucho... y a la otra, nada.";
    public string fraseQuien = "¿Podrás adivinar a cuál de las dos le duele la espalda?";
    [Tooltip("La que queda escrita arriba mientras elige")]
    public string fraseQuienArriba = "¿A cuál de las dos le duele la espalda?";
    public string fraseIntento1 = "Mmm... ¡no! Esa no es. Prueba con la otra.";
    [TextArea] public string fraseIntento2 = "¡Tampoco! Esa es la trampa: con solo mirarlas, nadie puede saberlo.";
    public string fraseHuesos = "La radiografía muestra los huesos, pero el dolor no se ve ahí.";
    public string fraseDesgaste = "Esta persona tiene un desgaste... y no le duele nada.";
    public string fraseLimpia = "Y aquí todo se ve bien... pero a esta persona le duele mucho.";
    [TextArea] public string fraseInforme = "Por eso mismo, un informe no es una sentencia. Y tampoco prueba que tu dolor no sea real.";
    public string pregunta = "Imagina que hoy tenías cosas por hacer,\npero amaneciste con más dolor. ¿Qué harías?";
    public string opcionA = "Reduzco la actividad y descanso.";
    public string opcionB = "Hago una parte, dentro de mi plan.";
    [TextArea] public string respuestaA = "¡Tiene sentido! Descansar hoy te alivia. Pero... ¿qué pasaría si haces lo mismo tres semanas seguidas?";
    [TextArea] public string respuestaB = "¡Claro! Puede que hoy lo sientas un poco más, pero sigues en movimiento, poco a poco.";
    [Tooltip("La dice después de cualquiera de las dos respuestas")]
    public string fraseCasa = "¡Con cada cosa que haces, la casa recibe información nueva!";
    public string mito = "Si no sale en la radiografía, el dolor no existe";
    public string fraseMito = "Mucha gente cree esto... ¡pero es un mito! Toca la tarjeta.";
    public string fraseCajon = "¡Este mito se va al cajón!";
    public string fraseLetrero = "Tu dolor es real. No todo lo que duele se ve en un examen.";
    public string fraseSeVa = "¡Ay, se nos escapa otra vez! ¡Sigámosla!";

    [Header("Al terminar (Sala 3)")]
    public UnityEvent alTerminar;

    public const string ClaveDecision = "Cap4_Decision";          // 1 = descansa, 2 = hace una parte
    public const string ClaveCompletada = "Cap4_Sala2_Completada";

    static readonly int Tinte = Shader.PropertyToID("_BaseColor");
    DialogoCap2 D => DialogoCap2.I;
    float[] luz, luzMeta, pulso, color, colorMeta;
    MaterialPropertyBlock bloque;
    Color[] ambienteAntes;
    float foco, focoMeta, cajonMeta;
    int tocada = -1;

    void Awake()
    {
        int n = placas.Length;
        luz = new float[n]; luzMeta = new float[n]; pulso = new float[n]; color = new float[n]; colorMeta = new float[n];
        bloque = new MaterialPropertyBlock();
        for (int i = 0; i < n; i++)
        {
            placas[i].gameObject.SetActive(false);
            brillos[i].gameObject.SetActive(false);
            carteles[i].SetActive(false); marcas[i].SetActive(false);
            bordes[i].gameObject.SetActive(false);
            lucesPlaca[i].intensity = 0f;
        }
        foreach (var l in losas) l.gameObject.SetActive(false);
        foreach (var e in escalones) e.gameObject.SetActive(false);
        puertita.gameObject.SetActive(false);
        carta.gameObject.SetActive(false);
        manito.gameObject.SetActive(false);
        preguntaArriba.gameObject.SetActive(false);
        escenario.SetActive(false);   // se enciende al empezar (cada lugar tiene su propia luz)
    }

    void Update()
    {
        if (!escenario.activeSelf || ambienteAntes == null) return;
        float suave = 1f - Mathf.Exp(-4f * Time.deltaTime);
        for (int i = 0; i < placas.Length; i++)
        {
            luz[i] = Mathf.Lerp(luz[i], luzMeta[i] + luzPulso * pulso[i], suave);
            float k = Mathf.LerpUnclamped(0.14f, 1f, luz[i] / luzEncendida);   // apagada se ve oscurita, encendida con todo su color
            Pintar(placas[i], new Color(k, k, k));
            color[i] = Mathf.MoveTowards(color[i], colorMeta[i], Time.deltaTime / 0.9f);
            laminasColor[i].enabled = color[i] > 0f;
            Pintar(laminasColor[i], new Color(k, k, k, Mathf.SmoothStep(0f, 1f, color[i])));
            lucesPlaca[i].intensity = fuerzaLuzPlaca * luz[i];
        }
        // el cuarto baja su luz cuando hay que mirar las radiografías
        foco = Mathf.Lerp(foco, focoMeta, 1f - Mathf.Exp(-1.6f * Time.deltaTime));
        luzCajon.intensity = Mathf.Lerp(luzCajon.intensity, cajonMeta * fuerzaLuzCajon, 1f - Mathf.Exp(-2f * Time.deltaTime));
        Ambiente();
    }

    void Ambiente()
    {
        Color c = Color.Lerp(ambienteCalma, ambienteFoco, foco);
        RenderSettings.ambientSkyColor = c;
        RenderSettings.ambientEquatorColor = c * 0.94f;
        RenderSettings.ambientGroundColor = c * 0.8f;
        luzCuarto.intensity = Mathf.Lerp(cuartoCalma, cuartoFoco, foco);
        lampara.intensity = Mathf.Lerp(lamparaCalma, lamparaFoco, foco);
    }

    public void Empezar() => StartCoroutine(Secuencia());

    IEnumerator Secuencia()
    {
        yield return Entrar();
        yield return Roce();
        yield return LleganRadiografias();
        yield return Elegir();
        yield return Explicar();
        yield return Decidir();
        yield return GuardarMito();
        yield return Cap4Comun.MostrarLetrero(letrero, textoLetrero, fraseLetrero);
        Progreso.Marcar(ClaveCompletada);
        yield return Escapar();
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- llegar

    /// Entran caminando detrás de la alarmita y la cámara llega con ellos, de cerca.
    IEnumerator Entrar()
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        Vector3 lado = puntoPersonajes.rotation * separacion, atras = inicioCaminata.position - puntoPersonajes.position;
        Vector3 j = puntoPersonajes.position - lado, g = puntoPersonajes.position + lado;
        bool llegaron = false, llegoAlarmita = false;
        yield return D.CambiarEscena(() =>
        {
            if (escenarioAnterior != null) escenarioAnterior.SetActive(false);
            ambienteAntes = new[] { RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor };
            Ambiente();
            escenario.SetActive(true);
            D.PonerCamara(puntoCamaraInicio);
            D.ColocarPersonajes(puntoPersonajes, separacion, null, null);
            alarmita.transform.position = alarmitaDesde.position;
            luzCajon.intensity = 0f;
            alarmita.Animar(AlarmitaCap4.Animo.Contenta);   // llega tranquila, para que se note el susto de la pelota
            pelota.position = pelotaDesde.position;
            StartCoroutine(Cap4Comun.Hacer(D.CaminarJuntos(j + atras, j, g + atras, g, velocidadCaminata), () => llegaron = true));
            StartCoroutine(Cap4Comun.Hacer(alarmita.Correr(new[] { puntoAlarmita.position }, 6f, puntoCamaraGeneral.position), () => llegoAlarmita = true));
        });
        yield return D.MoverCamara(puntoCamaraGeneral, 3.6f);
        while (!llegaron || !llegoAlarmita) yield return null;
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, alarmita.transform.position));
        yield return Cap4Comun.Mirar(D.guia, alarmita.transform.position);
    }

    /// Una pelota rueda despacito, apenas la toca, y ella lo siente muchísimo.
    IEnumerator Roce()
    {
        yield return Rodar(pelotaDesde.position, pelotaHasta.position, velocidadPelota, 0.45f, true);
        // en el mismo instante en que la toca: se asusta, suena, brinca a un lado y grita
        CinematicaDescensoCap3.Sonido(sonidoPelota, volumen);
        alarmita.Animar(AlarmitaCap4.Animo.Asustada);
        alarmita.mirada = pelota;
        StartCoroutine(alarmita.Sonar(1.6f));
        Vector3 lejos = alarmita.transform.position - pelota.position; lejos.y = 0f;
        StartCoroutine(alarmita.Correr(new[] { alarmita.transform.position + lejos.normalized * 2f }, 7f, puntoCamaraGeneral.position));
        StartCoroutine(Rodar(pelota.position, Vector3.Lerp(pelota.position, pelotaDesde.position, 0.85f), 4f, 1f));
        yield return D.HablaVoz("Alarma", gritoRoce, etiquetaAlarma);
        yield return D.Guia(fraseRoce);
        alarmita.mirada = null;
        yield return D.Guia(fraseSensible);
        yield return D.OcultarDialogo();
    }

    /// frenado: 0 = llega con toda la velocidad, 1 = se detiene suavecito al final.
    /// hastaTocarla: para justo cuando roza una manito (o el cuerpo) de la alarmita, sin atravesarla.
    IEnumerator Rodar(Vector3 desde, Vector3 hasta, float velocidad, float frenado, bool hastaTocarla = false)
    {
        Vector3 dir = hasta - desde;
        float largo = dir.magnitude, dur = largo / velocidad, antes = 0f;
        Vector3 eje = Vector3.Cross(Vector3.up, dir.normalized);
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            float k = x / dur; k = Mathf.Lerp(k, 1f - (1f - k) * (1f - k), frenado);
            pelota.position = Vector3.Lerp(desde, hasta, k);
            pelota.Rotate(eje, (k - antes) * largo / radioPelota * Mathf.Rad2Deg, Space.World);
            antes = k;
            if (hastaTocarla && TocaAlarmita()) yield break;
            yield return null;
        }
        pelota.position = hasta;
    }

    bool TocaAlarmita()
    {
        const float manita = 0.42f, barriga = 2.5f;
        foreach (var b in alarmita.brazos)   // la manito está en la punta del brazo
            if (Vector3.Distance(pelota.position, b.TransformPoint(0f, -0.16f, 0f)) <= radioPelota + manita) return true;
        return Vector3.Distance(pelota.position, alarmita.cuerpo.position) <= radioPelota + barriga;
    }

    // ---------------------------------------------------------------- las radiografías

    /// Baja la luz del cuarto, la cámara se acerca y cada lámina llega volando a su caja de luz.
    IEnumerator LleganRadiografias()
    {
        focoMeta = 1f;
        bool cerca = false;
        StartCoroutine(Cap4Comun.Hacer(D.MoverCamara(puntoCamaraRadiografias, 3.2f), () => cerca = true));
        yield return new WaitForSeconds(1.4f);
        for (int i = 0; i < placas.Length; i++) yield return PonerPlaca(i);
        while (!cerca) yield return null;
        yield return D.Guia(fraseDos);
        yield return D.Guia(fraseQuien);
        yield return D.OcultarDialogo();
    }

    IEnumerator PonerPlaca(int i)
    {
        var p = placas[i].transform;
        Vector3 fin = p.localPosition, ini = fin + new Vector3(i == 0 ? 16f : -16f, 10f, 13f);
        Quaternion giro = Quaternion.Euler(-14f, i == 0 ? 24f : -24f, i == 0 ? -10f : 10f);
        p.gameObject.SetActive(true);
        CinematicaDescensoCap3.Sonido(sonidoPlaca, volumen);
        for (float x = 0f; x < 0.62f; x += Time.deltaTime)   // encaja justo con el «toc» del sonido
        {
            float k = Mathf.SmoothStep(0f, 1f, x / 0.62f);
            p.localPosition = Vector3.Lerp(ini, fin, k);
            p.localRotation = Quaternion.Slerp(giro, Quaternion.identity, k);
            yield return null;
        }
        p.localPosition = fin; p.localRotation = Quaternion.identity;
        // la luz titila y se queda
        luz[i] = 0.5f;
        yield return new WaitForSeconds(0.14f);
        luzMeta[i] = luzEncendida;
        yield return new WaitForSeconds(0.75f);
    }

    /// De frente y de cerca: toca una, no es; toca la otra, tampoco.
    IEnumerator Elegir()
    {
        yield return D.MoverCamara(puntoCamaraElegir, 1.6f);
        yield return EsperarToque(-1);
        int primera = tocada;
        yield return EsaNo(primera, fraseIntento1);
        yield return D.MoverCamara(puntoCamaraElegir, 1.2f);
        yield return EsperarToque(primera);
        yield return EsaNo(tocada, fraseIntento2);
        yield return new WaitForSeconds(0.3f);
    }

    IEnumerator EsaNo(int i, string frase)
    {
        yield return new WaitForSeconds(0.35f);
        CinematicaDescensoCap3.Sonido(sonidoEsaNo, volumen);
        luzMeta[i] = luzTocada;
        StartCoroutine(Cap4Comun.Crecer(marcas[i].transform));
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(D.MoverCamara(puntoCamaraRadiografias, 1.2f));
        yield return D.Guia(frase);
        yield return D.OcultarDialogo();
    }

    /// Se van las equis, vuelve la luz y los colores cuentan la sorpresa, una por una.
    IEnumerator Explicar()
    {
        foreach (var m in marcas) StartCoroutine(Encoger(m.transform));
        for (int i = 0; i < luzMeta.Length; i++) luzMeta[i] = luzEncendida;
        yield return D.Guia(fraseHuesos);
        yield return Revelar(1, fraseDesgaste);
        yield return Revelar(0, fraseLimpia);
        for (int i = 0; i < luzMeta.Length; i++) luzMeta[i] = luzEncendida;
        yield return D.Guia(fraseInforme);
        yield return D.OcultarDialogo();
    }

    /// Primero se ve grande y sin nada encima: se encienden los colores y sale el cartel. Después habla el guía.
    IEnumerator Revelar(int i, string frase)
    {
        yield return D.OcultarDialogo();
        luzMeta[1 - i] = luzTocada;
        luzMeta[i] = luzEncendida;
        var r = radiografias[i].transform;
        yield return D.MoverCamara(r.position + r.forward * distanciaDeCerca + Vector3.up * altoDeCerca, Quaternion.LookRotation(-r.forward), 1.8f);
        CinematicaDescensoCap3.Sonido(sonidoColor, volumen);
        colorMeta[i] = 1f;
        StartCoroutine(Iluminar(i));
        yield return new WaitForSeconds(1.7f);
        SonidosCap3.Pop();
        yield return Cap4Comun.Crecer(carteles[i].transform);
        yield return new WaitForSeconds(1.4f);
        yield return D.MoverCamara(puntoCamaraRadiografias, 1.4f);
        yield return D.Guia(frase);
    }

    IEnumerator Iluminar(int i)
    {
        brillos[i].gameObject.SetActive(true);
        for (float x = 0f; brillos[i] != null && brillos[i].gameObject.activeInHierarchy; x += Time.deltaTime)
        {
            Color c = colorBrillo[i];
            c.a *= Mathf.InverseLerp(luzTocada, luzEncendida, luz[i]) * Mathf.Clamp01(x / 0.8f) * (0.82f + 0.18f * Mathf.Cos(x * 2.2f));   // respira despacito
            Pintar(brillos[i], c);
            yield return null;
        }
    }

    void Pintar(Renderer r, Color c) { bloque.SetColor(Tinte, c); r.SetPropertyBlock(bloque); }

    /// El destello blanco que avisa «sí, tocaste esta».
    IEnumerator Destello(int i)
    {
        var b = brillos[i];
        var marco = radiografias[i].transform;
        b.gameObject.SetActive(true);
        for (float x = 0f; x < 0.5f; x += Time.deltaTime)
        {
            float k = Mathf.Sin(x / 0.5f * Mathf.PI);
            Pintar(b, new Color(0.85f, 0.95f, 1f, 0.75f * k));
            Color c = Color.Lerp(colorBorde, Color.white, k); c.a = 1f - Mathf.Clamp01((x - 0.3f) / 0.2f);
            Pintar(bordes[i], c);
            marco.localScale = Vector3.one * (1f + 0.025f * k);
            yield return null;
        }
        marco.localScale = Vector3.one;
        b.gameObject.SetActive(false);
        bordes[i].gameObject.SetActive(false);
    }

    static IEnumerator Encoger(Transform t)
    {
        Vector3 escala = t.localScale;
        for (float x = 0f; x < 0.3f; x += Time.deltaTime) { t.localScale = escala * Mathf.SmoothStep(1f, 0f, x / 0.3f); yield return null; }
        t.gameObject.SetActive(false);
        t.localScale = escala;
    }

    /// Espera a que toque una. Se encienden los bordes, una y otra, como invitando a escoger.
    /// Si pasan unos segundos sin tocar, la manito ayuda desde abajo (nunca tapa la imagen).
    IEnumerator EsperarToque(int yaTocada)
    {
        textoPreguntaArriba.text = fraseQuienArriba;
        preguntaArriba.gameObject.SetActive(true);
        StartCoroutine(DialogoCap2.Fundir(preguntaArriba, 0f, 1f, 0.5f));
        var grupo = manito.GetComponent<CanvasGroup>();
        grupo.alpha = 0f;
        manito.gameObject.SetActive(true);
        for (int i = 0; i < bordes.Length; i++) bordes[i].gameObject.SetActive(i != yaTocada);
        float tiempo = 0f;
        tocada = -1;
        while (tocada < 0)
        {
            tiempo += Time.deltaTime;
            const float turno = 1.5f;
            int cual = yaTocada >= 0 ? 1 - yaTocada : (int)(tiempo / turno) % 2;
            float t = tiempo % turno, aviso = 0.5f - 0.5f * Mathf.Cos(tiempo * 2f * Mathf.PI / turno);
            for (int i = 0; i < pulso.Length; i++)
            {
                pulso[i] = i == cual ? aviso : 0f;
                Color c = colorBorde; c.a = Mathf.Clamp01(tiempo / 0.4f) * Mathf.Lerp(0.25f, 1f, pulso[i]);
                Pintar(bordes[i], c);
                radiografias[i].transform.localScale = Vector3.one * (1f + 0.02f * pulso[i]);
            }
            manito.position = EnPantalla(radiografias[cual].transform.position + Vector3.down * (12.6f + 1.1f * aviso));
            manito.localRotation = Quaternion.Euler(0f, 0f, 180f);   // desde abajo, señalando hacia arriba
            manito.localScale = Vector3.one * 0.7f;   // cabe entera debajo de la radiografía
            grupo.alpha = tiempo < RitmoDialogo.EsperaManito ? 0f : yaTocada >= 0 ? Mathf.Clamp01((tiempo - RitmoDialogo.EsperaManito) / 0.3f) : Mathf.Clamp01(Mathf.Min(t, turno - t) / 0.25f);
            int i2 = Tocado(radiografias);
            if (i2 >= 0 && i2 != yaTocada) tocada = i2;
            yield return null;
        }
        SonidosCap3.Click();
        manito.gameObject.SetActive(false);
        for (int i = 0; i < pulso.Length; i++)
        {
            pulso[i] = 0f;
            radiografias[i].transform.localScale = Vector3.one;
            if (i != tocada) bordes[i].gameObject.SetActive(false);
        }
        StartCoroutine(Destello(tocada));
        StartCoroutine(Cap4Comun.Apagar(preguntaArriba, 0.3f));
    }

    int Tocado(params Collider[] cosas)
    {
        var puntero = Pointer.current;
        if (puntero == null || !puntero.press.wasPressedThisFrame) return -1;
        var rayo = D.camara.ScreenPointToRay(puntero.position.ReadValue());
        for (int i = 0; i < cosas.Length; i++) if (cosas[i].Raycast(rayo, out _, 500f)) return i;
        return -1;
    }

    Vector3 EnPantalla(Vector3 mundo)
    {
        var lienzo = manito.GetComponentInParent<Canvas>().rootCanvas;
        Camera camUI = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
        RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)manito.parent, D.camara.WorldToScreenPoint(mundo), camUI, out Vector3 p);
        return p;
    }

    // ---------------------------------------------------------------- la decisión y el mito

    /// Qué haría un día con más dolor (las dos respuestas son razonables).
    IEnumerator Decidir()
    {
        focoMeta = 0f;
        alarmita.Animar(AlarmitaCap4.Animo.Contenta);   // ya se le pasó el susto
        // mientras la cámara mira arriba, se acomodan los tres al centro y de cara a nosotros
        float guiaAntes = D.aperturaGuia, jugadorAntes = D.aperturaJugador;
        D.aperturaGuia = frenteGuia; D.aperturaJugador = frenteJugador;
        D.ColocarPersonajes(puntoPregunta, separacionPregunta, null, null);
        alarmita.transform.position = puntoAlarmitaPregunta.position;
        StartCoroutine(D.Encarar(0.1f, puntoCamaraPregunta));
        StartCoroutine(alarmita.Mirar(puntoCamaraPregunta.position, 0.1f));
        yield return D.MoverCamara(puntoCamaraPregunta, 2.8f);
        yield return D.Guia(pregunta);
        yield return D.Preguntar(pregunta, opcionA, opcionB);
        Progreso.GuardarNumero(ClaveDecision, D.Respuesta + 1);
        yield return D.Guia(D.Respuesta == 0 ? respuestaA : respuestaB);
        yield return D.GuiaYSigue(fraseCasa);
        yield return D.OcultarDialogo();
        D.aperturaGuia = guiaAntes; D.aperturaJugador = jugadorAntes;
    }

    /// Se apaga todo menos el mueble. Sale la carta; al tocarla le cae el sello «MITO» y se va al cajón.
    IEnumerator GuardarMito()
    {
        textoCarta.text = "«" + mito + "»";
        sello.gameObject.SetActive(false);
        Vector3 cerrado = cajon.localPosition, abierto = cerrado + Vector3.forward * abrirCajon;
        focoMeta = 1f; cajonMeta = 1f;
        for (int i = 0; i < luzMeta.Length; i++) { luzMeta[i] = 0.12f; brillos[i].gameObject.SetActive(false); }
        yield return D.MoverCamara(puntoCamaraMito, 2.4f);
        SonidosCap3.Pop();
        StartCoroutine(Cap4Comun.Crecer(carta));
        yield return D.GuiaYSigue(fraseMito);
        yield return D.OcultarDialogo();   // se quita el cuadro para ver bien la carta

        manito.gameObject.SetActive(true);
        manito.GetComponent<CanvasGroup>().alpha = 1f;
        manito.localRotation = Quaternion.Euler(0f, 0f, -90f);
        manito.localScale = new Vector3(-1.35f, 1.35f, 1f);
        Vector3 quieta = carta.position, escala = carta.localScale;
        float x = 0f;
        do
        {
            x += Time.deltaTime;
            float aviso = 0.5f - 0.5f * Mathf.Cos(x * 2f * Mathf.PI / 0.9f);
            carta.position = quieta + Vector3.up * (0.25f * Mathf.Sin(x * 2f));
            manito.position = EnPantalla(carta.TransformPoint(new Vector3(-9.9f - 0.8f * aviso, -1.5f, 0f)));   // por el lado del mueble
            yield return null;
        }
        while (Tocado(cartaToque) < 0);
        manito.gameObject.SetActive(false);
        SonidosCap3.Click();

        // cae el sello y la carta da un brinquito
        Vector3 tam = sello.localScale;
        sello.gameObject.SetActive(true);
        for (x = 0f; x < 0.18f; x += Time.deltaTime) { sello.localScale = tam * Mathf.Lerp(2.4f, 1f, x / 0.18f); yield return null; }
        sello.localScale = tam;
        CinematicaDescensoCap3.Sonido(sonidoPelota, volumen);
        yield return DialogoCap2.Rebote(carta, 0.35f);
        yield return new WaitForSeconds(0.9f);

        // se abre el cajón, la carta sube, queda encima y baja adentro
        SonidosCap3.Puerta();
        yield return Deslizar(cerrado, abierto, 0.7f);
        SonidosCap3.Whoosh();
        Vector3 desde = carta.position, hasta = cajon.TransformPoint(new Vector3(0f, -0.5f, -2.4f)), arriba = hasta + Vector3.up * 7.5f;
        for (x = 0f; x < 1f; x += Time.deltaTime)
        {
            // primero sube y se adelanta; solo entonces pasa de lado, para no meterse por la esquina del mueble
            float sube = Mathf.SmoothStep(0f, 1f, x / 0.5f), pasa = Mathf.SmoothStep(0f, 1f, (x - 0.2f) / 0.8f);
            carta.position = new Vector3(Mathf.Lerp(desde.x, arriba.x, pasa), Mathf.Lerp(desde.y, arriba.y, sube) + 1.8f * Mathf.Sin(x * Mathf.PI), Mathf.Lerp(desde.z, arriba.z, sube));
            carta.localRotation = Quaternion.Euler(0f, 0f, 8f * Mathf.Sin(pasa * Mathf.PI));
            carta.localScale = escala * Mathf.Lerp(1f, 0.5f, pasa);
            yield return null;
        }
        carta.localRotation = Quaternion.identity;
        carta.localScale = escala * 0.5f;   // cabe entera en el cajón
        CinematicaDescensoCap3.Sonido(sonidoMito, volumen);   // va al compás de la caída y del cajón
        for (x = 0f; x < 1f; x += Time.deltaTime / 0.45f) { carta.position = Vector3.Lerp(arriba, hasta, x * x); yield return null; }
        carta.gameObject.SetActive(false);
        carta.position = quieta; carta.localScale = escala; carta.localRotation = Quaternion.identity;
        yield return Deslizar(abierto, cerrado, 0.35f);
        yield return D.GuiaYSigue(fraseCajon);
        yield return D.OcultarDialogo();
    }

    IEnumerator DecirSeVa()
    {
        yield return D.GuiaYSigue(fraseSeVa);
        yield return D.OcultarDialogo();
    }

    IEnumerator Deslizar(Vector3 a, Vector3 b, float duracion)
    {
        for (float x = 0f; x < duracion; x += Time.deltaTime) { cajon.localPosition = Vector3.Lerp(a, b, Mathf.SmoothStep(0f, 1f, x / duracion)); yield return null; }
        cajon.localPosition = b;
    }

    // ---------------------------------------------------------------- la escapada

    /// Arriba del mueble sale una puertita que no estaba y de la pared salen escalones. La alarmita se escapa, los dos
    /// se quedan mirándola y la cámara va detrás de ella hasta la puerta, igual que en la Sala 1.
    IEnumerator Escapar()
    {
        focoMeta = 0f; cajonMeta = 0.5f;
        for (int i = 0; i < luzMeta.Length; i++) luzMeta[i] = 0.4f;
        yield return D.MoverCamara(puntoCamaraSubida, 2.2f);
        CinematicaDescensoCap3.Sonido(sonidoColor, volumen);
        yield return Cap4Comun.Crecer(puertita);
        alarmita.Animar(AlarmitaCap4.Animo.Asustada);
        StartCoroutine(Cap4Comun.SacarEscalones(escalones, Vector3.left * 11f));
        StartCoroutine(DecirSeVa());
        yield return alarmita.Sonar(1.3f);   // un momentico quieta, para alcanzar a leer la frase
        yield return Cap4Comun.HuirPorPuerta(alarmita, losas, puertita, camaraDetras, camaraPuerta, colorPuerta);
        RenderSettings.ambientSkyColor = ambienteAntes[0];
        RenderSettings.ambientEquatorColor = ambienteAntes[1];
        RenderSettings.ambientGroundColor = ambienteAntes[2];
        ambienteAntes = null;
    }
}
