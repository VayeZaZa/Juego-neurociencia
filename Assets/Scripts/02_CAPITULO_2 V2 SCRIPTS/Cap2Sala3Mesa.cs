using System.Collections;
using System.Collections.Generic;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2 (versión 2.0), Sala 3 «La mesa de pesos».
/// En primera persona: el jugador está sentado a la mesa y ve de frente a las seis voces (no salen ni él ni el guía).
/// Las conoce una por una, desliza su carita en tres barras hacia la voz que más pesa, y la sala cambia según el resultado:
/// Miedo + Memoria = oscura y pequeña; Motivación + Atención = abierta y luminosa; lo demás = tranquila.
/// </summary>
public class Cap2Sala3Mesa : MonoBehaviour
{
    [System.Serializable]
    public class Voz
    {
        public string nombre;
        [TextArea] public string frase;
        public Color color = Color.white;
        [Tooltip("El modelo de la voz (flota y crece según sus puntos)")]
        public Transform modelo;
        [Tooltip("Su letrero con nombre, que se puede tocar")]
        public Button letrero;
        [Tooltip("Chulito que sale cuando ya se escuchó")]
        public GameObject chulito;
        [Tooltip("Resplandor de su color, detrás de ella")]
        public Renderer halo;
        [Tooltip("Su nombre en la casilla del diálogo, con su color (está dentro de Panel Dialogo)")]
        public GameObject etiquetaNombre;
        [Tooltip("Efecto que suena al tocarla, antes de que hable")]
        public AudioClip sonido;
    }

    // orden de las voces en todas las listas: Sensibilidad, Atención, Miedo, Memoria, Motivación, Estrés
    const int Sensibilidad = 0, Atencion = 1, Miedo = 2, Memoria = 3, Motivacion = 4, Estres = 5;

    [Header("Sonido")]
    public AudioClip musica;

    [Header("Escena")]
    public GameObject escenario;
    [Tooltip("Primer plano al entrar (un poco más atrás)")]
    public Transform puntoCamaraInicio;
    [Tooltip("Sentado a la mesa, de frente a las seis voces")]
    public Transform puntoCamaraMesa;
    public float duracionEntrada = 3f;

    [Header("Las voces (Sensibilidad, Atención, Miedo, Memoria, Motivación, Estrés)")]
    public Voz[] voces = new Voz[6];
    [Tooltip("Primer plano de cada voz: distancia y altura de la cámara respecto a ella")]
    public float distanciaVoz = 4.6f;
    public float alturaVoz = 0.35f;
    [Tooltip("Cuánto más abajo de la voz mira la cámara (para que no la tape el diálogo)")]
    public float bajarMirada = 1.05f;
    [Tooltip("Cuánto más abajo de la voz va su letrero")]
    public float bajarLetrero = 2.1f;
    public float flotar = 0.12f;
    [Tooltip("Material transparente de las voces, para cuando se desvanecen")]
    public Material materialFade;
    [Tooltip("Se dibuja antes del transparente para que no se vean las caras de adentro")]
    public Material materialProfundidad;
    [Range(0f, 1f)] public float volumenSonidos = 0.75f;

    [Header("La sala cambia")]
    public Light luzSala;
    [Tooltip("Luz cálida sobre la mesa")]
    public Light luzMesa;
    [Tooltip("Todo el cuarto: con miedo se cierra sobre la mesa, con motivación se abre")]
    public Transform cuarto;
    [Tooltip("Lámparas del cuarto")]
    public Light[] lamparas = new Light[0];
    [Tooltip("Cúpula que oscurece o calienta el cielo")]
    public Renderer cupula;
    [Tooltip("Piezas que brillan solas (aro y apliques): se apagan con el miedo")]
    public Renderer[] lucecitas = new Renderer[0];
    [Tooltip("Vidrios de las ventanas: se oscurecen con el miedo")]
    public Renderer[] vidrios = new Renderer[0];
    public CanvasGroup vineta;
    public Color cieloOscuro = new Color(0.07f, 0.05f, 0.16f, 0.97f);
    public Color cieloLuz = new Color(1f, 0.97f, 0.88f, 0.22f);

    [Header("Interfaz")]
    public CanvasGroup letreros;
    [Tooltip("Manito que señala la siguiente voz por conocer (el dibujo apunta hacia abajo)")]
    public RectTransform manito;
    [Tooltip("Cuánto más arriba del centro de la voz queda la punta del dedo")]
    public float alturaManito = 0.75f;
    public Sprite letreroNormal;
    public Sprite letreroOido;
    public Cap2PanelPesos panelPesos;
    public CanvasGroup bannerFrase;
    public TMP_Text textoBanner;
    public Vector2 posBanner = new Vector2(0f, 70f);

    [Header("Frases (guion aprobado el 15-dic-2026)")]
    [TextArea] public string[] frasesInicio =
    {
        "Bienvenid{o} a la sala de juntas. Aquí se decide cuánto te duele algo.",
        "En esta mesa se sientan seis voces que viven en ti. Ninguna es mala: todas quieren cuidarte.",
        "Toca a cada una para conocerla.",
    };
    [TextArea] public string[] frasesPalabras =
    {
        "Ya las conoces. Pero hay algo más que se sienta en esta mesa: las palabras que escuchas.",
        "Si alguien te dice «tienes la espalda de una persona de ochenta años», Miedo y Memoria no lo olvidan.",
        "¿A ti te han dicho algo así sobre tu dolor? Piénsalo un momento.",
    };
    [TextArea] public string fraseBarras = "Ahora mueve cada barra hacia la voz que más reconoces en ti. ¡No hay respuestas malas!";
    [TextArea] public string[] frasesMiedo =
    {
        "La sala se puso oscura y pequeña. Así se siente el mundo cuando Miedo y Memoria hablan más fuerte.",
        "¿Te has sentido así algún día? Le pasa a mucha gente, y puede cambiar.",
    };
    [TextArea] public string fraseMotivacion = "¡Mira cuánta luz! Cuando Motivación y Atención pesan más, el dolor ocupa menos espacio.";
    [TextArea] public string fraseOtro = "Hoy cada voz encontró su lugar en la mesa. Por eso la sala quedó tranquila.";
    [TextArea] public string fraseResultado = "Por eso un mismo golpe puede doler distinto cada día: depende de qué voz pesa más.";
    [TextArea] public string fraseEscuchar = "No tienes que callar a ninguna. Puedes aprender a escucharlas de otra manera.";
    [TextArea] public string fraseCierre = "Ninguna voz sobra. Lo que cambia es el peso.";

    [Header("Al terminar (Sala 4)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Empieza directo en esta sala al dar Play (se salta todo lo anterior)")]
    public bool probarDirecto = false;
    public Cap2Prologo prologo;
    public Cap2Sala1Tablero sala1;
    public Cap2Sala2Ferrari sala2;

    public const string ClaveBarras = "Cap2v2_Sala3_Barras";   // Motivación-Estrés, Sensibilidad-Miedo, Atención-Memoria (0 a 100)
    public const string ClaveCompletada = "Cap2v2_Sala3_Completada";

    DialogoCap2 D => DialogoCap2.I;
    bool iniciada, activa, tocando;
    int tocada = -1, hablando = -1;
    readonly bool[] oidas = new bool[6];

    // estado de la sala (-1 = miedo, 0 = neutra, 1 = motivación)
    float ambiente, ambienteMeta, velAmbiente;
    readonly float[] escala = { 1f, 1f, 1f, 1f, 1f, 1f };
    readonly float[] escalaMeta = { 1f, 1f, 1f, 1f, 1f, 1f };
    readonly float[] velEscala = new float[6];
    // visibilidad de cada voz (se desvanecen mientras otra habla) y resplandor de su color
    readonly float[] alfa = { 1f, 1f, 1f, 1f, 1f, 1f };
    readonly float[] alfaMeta = { 1f, 1f, 1f, 1f, 1f, 1f };
    readonly float[] brillo = new float[6];
    readonly float[] brilloMeta = new float[6];
    Renderer[] cuerpos;
    Material[] materiales;
    Material[] materialesFade;
    MaterialPropertyBlock bloqueVoz, bloqueSala;
    Vector3[] modeloPos, modeloEsc;
    Vector3 cuartoEsc;
    float[] lamparas0;
    float luzSala0, luzMesa0, ambienteLuz0;
    Color colorLuz0;
    MaterialPropertyBlock bloque;

    void Awake()
    {
#if UNITY_EDITOR
        if (probarDirecto)
        {
            if (prologo != null)
            {
                prologo.enabled = false;
                if (prologo.portada != null) prologo.portada.gameObject.SetActive(false);
            }
            if (sala1 != null) { sala1.probarDirecto = false; sala1.enabled = false; }
            if (sala2 != null) sala2.probarDirecto = false;
        }
#endif
        for (int i = 0; i < voces.Length; i++)
        {
            int n = i;
            if (voces[i].letrero != null) voces[i].letrero.onClick.AddListener(() => Tocar(n));
        }
        foreach (var g in new[] { vineta, letreros })
            if (g != null) { g.alpha = 0f; g.blocksRaycasts = false; g.gameObject.SetActive(false); }
        if (manito != null) manito.gameObject.SetActive(false);
        if (panelPesos != null) panelPesos.gameObject.SetActive(false);
        Guardar();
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

    /// <summary>Empieza la sala (se conecta al «Al Terminar» de la Sala 2).</summary>
    public void Iniciar()
    {
        if (iniciada) return;
        iniciada = true;
        StartCoroutine(Secuencia());
    }

    // ================================================================ la sala

    IEnumerator Secuencia()
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        D.cabezasEntreEllos = false;
        yield return D.CambiarEscena(() =>
        {
            if (escenario != null) escenario.SetActive(true);
            if (sala1 != null && sala1.escenario != null) sala1.escenario.SetActive(false);
            if (sala2 != null && sala2.escenario != null) sala2.escenario.SetActive(false);
            MostrarPersonajes(false);   // en primera persona
            activa = true;
            D.PonerCamara(puntoCamaraInicio);
        });
        yield return D.MoverCamara(puntoCamaraMesa, duracionEntrada);
        foreach (var f in frasesInicio) yield return D.Guia(f);

        yield return ConocerVoces();
        foreach (var f in frasesPalabras) yield return D.Guia(f);

        // ---------------- las tres barras
        yield return D.Guia(fraseBarras);
        yield return D.OcultarDialogo();
        yield return panelPesos.Preguntar();
        float estres = panelPesos.Valor(0), miedo = panelPesos.Valor(1), memoria = panelPesos.Valor(2);
        PlayerPrefs.SetString(ClaveBarras, Mathf.RoundToInt(estres * 100f) + "," + Mathf.RoundToInt(miedo * 100f) + "," + Mathf.RoundToInt(memoria * 100f));
        PlayerPrefs.Save();

        // ---------------- la sala cambia según el resultado
        int resultado = ResultadoDe(estres, miedo, memoria);
        yield return new WaitForSeconds(0.4f);
        SonidosCap3.Whoosh();
        ambienteMeta = AmbienteDe(estres, miedo, memoria);
        float[] pesos = PesosDe(estres, miedo, memoria);
        for (int i = 0; i < escalaMeta.Length; i++) {
            escalaMeta[i] = EscalaDe(pesos[i]);
            brilloMeta[i] = Mathf.InverseLerp(0.5f, 0.9f, pesos[i]);   // las que ganaron brillan con su color
        }
        yield return new WaitForSeconds(1.6f);
        yield return MostrarLetreros(true, pesos);   // los nombres de las voces que más pesaron
        yield return new WaitForSeconds(2.4f);
        yield return MostrarLetreros(false);
        if (resultado < 0) foreach (var f in frasesMiedo) yield return D.Guia(f);
        else yield return D.Guia(resultado > 0 ? fraseMotivacion : fraseOtro);
        yield return D.Guia(fraseResultado);

        // ---------------- cierre: la sala vuelve a la calma
        yield return D.OcultarDialogo();
        ambienteMeta = 0.35f;
        for (int i = 0; i < escalaMeta.Length; i++) { escalaMeta[i] = 1f; brilloMeta[i] = 0f; }
        yield return new WaitForSeconds(1.6f);
        yield return D.Guia(fraseEscuchar);
        yield return D.OcultarDialogo();
        yield return MostrarBanner();
        yield return new WaitForSeconds(0.6f);
        Progreso.Marcar(ClaveCompletada);
        alTerminar?.Invoke();
    }

    void MostrarPersonajes(bool si)
    {
        if (D.Jugador != null) D.Jugador.SetActive(si);
        if (D.guia != null) D.guia.gameObject.SetActive(si);
    }

    /// <summary>Deja la luz como estaba. La sala siguiente lo llama en negro, al cambiar de escenario.</summary>
    public void Salir()
    {
        activa = false;
        if (luzSala != null) { luzSala.intensity = luzSala0; luzSala.color = colorLuz0; }
        RenderSettings.ambientIntensity = ambienteLuz0;
        if (vineta != null) vineta.gameObject.SetActive(false);
        if (escenario != null) escenario.SetActive(false);
        MostrarPersonajes(true);
    }

    // ---------------------------------------------------------------- conocer a las voces

    IEnumerator ConocerVoces()
    {
        yield return D.OcultarDialogo();
        bool primera = true;
        int faltan = voces.Length;
        while (faltan > 0)
        {
            if (!primera) yield return D.MoverCamara(puntoCamaraMesa, 1.2f);
            primera = false;
            tocada = -1;
            tocando = true;
            yield return MostrarLetreros(true);
            if (manito != null && tocada < 0) { UbicarManito(D.camara, 0f); manito.gameObject.SetActive(true); }
            while (tocada < 0) yield return null;
            if (manito != null) manito.gameObject.SetActive(false);
            int i = tocada;
            yield return DialogoCap2.Rebote(voces[i].letrero.transform, 0.22f);
            yield return MostrarLetreros(false);
            tocando = false;
            if (!oidas[i]) { oidas[i] = true; faltan--; }

            // mientras habla, las demás se desvanecen y ella se ilumina con su color
            for (int j = 0; j < voces.Length; j++) { alfaMeta[j] = j == i ? 1f : 0f; brilloMeta[j] = j == i ? 0.8f : 0f; }
            if (voces[i].sonido != null) CinematicaDescensoCap3.Sonido(voces[i].sonido, volumenSonidos);
            var p = PlanoDeVoz(i);
            yield return D.MoverCamara(p.position, p.rotation, 1.2f);
            hablando = i;
            yield return D.HablaVoz(voces[i].nombre, voces[i].frase, voces[i].etiquetaNombre);
            hablando = -1;
            for (int j = 0; j < voces.Length; j++) { alfaMeta[j] = 1f; brilloMeta[j] = 0f; }
            yield return D.OcultarDialogo();
        }
        yield return D.MoverCamara(puntoCamaraMesa, 1.2f);
    }

    void Tocar(int i)
    {
        if (!tocando || tocada >= 0) return;
        tocada = i;
        SonidosCap3.Click();
    }

    /// pesos: si se dan, solo salen los nombres de las voces que ganaron (y no se pueden tocar).
    IEnumerator MostrarLetreros(bool si, float[] pesos = null)
    {
        if (letreros == null) yield break;
        if (si)
        {
            for (int i = 0; i < voces.Length; i++) voces[i].letrero.gameObject.SetActive(pesos == null || pesos[i] > 0.6f);
            PintarLetreros();
            UbicarLetreros(D.camara);
        }
        letreros.blocksRaycasts = si && pesos == null;
        yield return DialogoCap2.Fundir(letreros, si ? 0f : 1f, si ? 1f : 0f, 0.35f);
        if (!si) letreros.gameObject.SetActive(false);
    }

    void PintarLetreros()
    {
        for (int i = 0; i < voces.Length; i++)
            {
                if (voces[i].letrero != null) ((Image)voces[i].letrero.targetGraphic).sprite = oidas[i] ? letreroOido : letreroNormal;
                if (voces[i].chulito != null) voces[i].chulito.SetActive(oidas[i]);
            }
    }

    /// Cada letrero queda justo debajo de su voz, en cualquier pantalla.
    public void UbicarLetreros(Camera cam)
    {
        if (letreros == null || cam == null) return;
        var area = ((RectTransform)letreros.transform).rect;
        for (int i = 0; i < voces.Length; i++)
        {
            if (voces[i].letrero == null || voces[i].modelo == null) continue;
            Vector3 v = cam.WorldToViewportPoint(CentroVoz(i) + Vector3.down * bajarLetrero);
            ((RectTransform)voces[i].letrero.transform).anchoredPosition = new Vector2((v.x - 0.5f) * area.width, (v.y - 0.5f) * area.height);
        }
    }

    /// Centro de la voz (sin el vaivén ni el tamaño de ahora); los modelos tienen el origen en la base.
    Vector3 CentroVoz(int i)
    {
        var m = voces[i].modelo;
        Vector3 p = modeloPos != null ? modeloPos[i] : m.localPosition;
        Vector3 e = modeloEsc != null ? modeloEsc[i] : m.localScale;
        return m.parent.TransformPoint(p + Vector3.up * (e.y * 0.45f));
    }

    public Pose PlanoDeVoz(int i)
    {
        Vector3 c = CentroVoz(i);
        Vector3 frente = voces[i].modelo.forward; frente.y = 0f; frente.Normalize();
        Vector3 pos = c + frente * distanciaVoz + Vector3.up * alturaVoz;
        return new Pose(pos, Quaternion.LookRotation(c + Vector3.down * bajarMirada - pos));
    }

    // ---------------------------------------------------------------- resultado

    /// -1 = ganan Miedo y Memoria, 1 = ganan Motivación y Atención, 0 = cualquier otro.
    public static int ResultadoDe(float estres, float miedo, float memoria)
    {
        if (miedo > 0.6f && memoria > 0.6f) return -1;
        if (estres < 0.4f && memoria < 0.4f) return 1;
        return 0;
    }

    /// Cuánto se oscurece (-) o se ilumina (+) la sala.
    public static float AmbienteDe(float estres, float miedo, float memoria)
    {
        int r = ResultadoDe(estres, miedo, memoria);
        return r != 0 ? r : Mathf.Clamp(1.5f - estres - miedo - memoria, -1f, 1f) * 0.35f;
    }

    static float[] PesosDe(float estres, float miedo, float memoria)
    {
        var p = new float[6];
        p[Motivacion] = 1f - estres; p[Estres] = estres;
        p[Sensibilidad] = 1f - miedo; p[Miedo] = miedo;
        p[Atencion] = 1f - memoria; p[Memoria] = memoria;
        return p;
    }

    public static float EscalaDe(float peso) => Mathf.Lerp(0.6f, 1.4f, peso);

    // ---------------------------------------------------------------- la sala viva

    /// Guarda cómo estaba todo para poder volver.
    public void Guardar()
    {
        modeloPos = new Vector3[voces.Length]; modeloEsc = new Vector3[voces.Length];
        for (int i = 0; i < voces.Length; i++)
            if (voces[i].modelo != null) { modeloPos[i] = voces[i].modelo.localPosition; modeloEsc[i] = voces[i].modelo.localScale; }
        cuerpos = System.Array.ConvertAll(voces, v => v.modelo != null ? v.modelo.GetComponentInChildren<MeshRenderer>(true) : null);
        materiales = System.Array.ConvertAll(cuerpos, c => c != null ? c.sharedMaterial : null);
        for (int i = 0; i < voces.Length; i++) PonerHalo(i, 0f);
        if (cuarto != null) cuartoEsc = cuarto.localScale;
        lamparas0 = System.Array.ConvertAll(lamparas, l => l.intensity);
        if (luzSala != null) { luzSala0 = luzSala.intensity; colorLuz0 = luzSala.color; }
        if (luzMesa != null) luzMesa0 = luzMesa.intensity;
        ambienteLuz0 = RenderSettings.ambientIntensity;
    }

    void Update()
    {
        if (!activa) return;
        ambiente = Mathf.SmoothDamp(ambiente, ambienteMeta, ref velAmbiente, 0.8f);
        AplicarAmbiente(ambiente);
        for (int i = 0; i < voces.Length; i++)
        {
            escala[i] = Mathf.SmoothDamp(escala[i], escalaMeta[i], ref velEscala[i], 0.4f);
            PonerVoz(i, escala[i], Time.time);
            alfa[i] = Mathf.MoveTowards(alfa[i], alfaMeta[i], Time.deltaTime * 1.6f);
            PonerAlfa(i, alfa[i]);
            brillo[i] = Mathf.MoveTowards(brillo[i], brilloMeta[i], Time.deltaTime * 1.2f);
            PonerHalo(i, brillo[i]);
        }
    }

    void LateUpdate()
    {
        if (!activa || letreros == null || !letreros.gameObject.activeSelf) return;
        UbicarLetreros(D.camara);
        if (manito != null && manito.gameObject.activeSelf) UbicarManito(D.camara, Time.time);
    }

    /// La manito se queda encima de la siguiente voz por conocer (de izquierda a derecha) y la señala con toquecitos.
    public void UbicarManito(Camera cam, float t)
    {
        int cual = -1;
        float menor = float.MaxValue;
        for (int i = 0; i < voces.Length; i++)
        {
            if (oidas[i]) continue;
            float x = cam.WorldToViewportPoint(CentroVoz(i)).x;
            if (x < menor) { menor = x; cual = i; }
        }
        if (cual < 0) { manito.gameObject.SetActive(false); return; }
        var area = ((RectTransform)letreros.transform).rect;
        Vector3 v = cam.WorldToViewportPoint(CentroVoz(cual) + Vector3.up * alturaManito);
        float alto = manito.rect.height * 0.5f + 7f * Mathf.Abs(Mathf.Sin(t * 3f));
        manito.anchoredPosition = new Vector2((v.x - 0.5f) * area.width + manito.rect.width * 0.11f, (v.y - 0.5f) * area.height + alto);
    }

    public void PonerVoz(int i, float tamano, float t)
    {
        var m = voces[i].modelo;
        if (m == null) return;
        float habla = hablando == i ? 1f + 0.035f * Mathf.Sin(t * 9f) : 1f;
        m.localScale = modeloEsc[i] * (tamano * habla);
        m.localPosition = modeloPos[i] + Vector3.up * (flotar * Mathf.Sin(t * 1.3f + i * 1.1f));
    }

    /// a: 1 = se ve normal, 0 = desapareció
    public void PonerAlfa(int i, float a)
    {
        var c = cuerpos[i];
        if (c == null || materialFade == null) return;
        bool entera = a > 0.995f;
        if (entera && c.enabled && c.sharedMaterial == materiales[i]) return;
        c.enabled = a > 0.005f;
        if (entera) c.sharedMaterials = new[] { materiales[i] };
        else
        {
            if (materialesFade == null) materialesFade = materialProfundidad != null ? new[] { materialProfundidad, materialFade } : new[] { materialFade };
            c.sharedMaterials = materialesFade;
        }
        c.shadowCastingMode = a > 0.5f ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        if (entera) { c.SetPropertyBlock(null); return; }
        if (bloqueVoz == null) bloqueVoz = new MaterialPropertyBlock();
        Color col = materialFade.GetColor("_BaseColor");
        col.a = Mathf.SmoothStep(0f, 1f, a);
        bloqueVoz.SetColor("_BaseColor", col);
        c.SetPropertyBlock(bloqueVoz);
    }

    /// b: 0 = apagado, 1 = resplandor completo del color de la voz
    public void PonerHalo(int i, float b)
    {
        var h = voces[i].halo;
        if (h == null) return;
        h.enabled = b > 0.005f;
        if (!h.enabled) return;
        if (bloqueVoz == null) bloqueVoz = new MaterialPropertyBlock();
        Color col = voces[i].color;
        col.a = Mathf.SmoothStep(0f, 1f, b) * (1f - 0.4f * Mathf.Clamp01(-ambiente));   // más suave en la sala oscura
        bloqueVoz.SetColor("_BaseColor", col);
        h.SetPropertyBlock(bloqueVoz);
    }

    /// k: -1 (miedo: oscura y estrecha) … 0 (neutra) … 1 (motivación: abierta y luminosa)
    public void AplicarAmbiente(float k)
    {
        float osc = Mathf.Clamp01(-k), luz = Mathf.Clamp01(k);
        // el cuarto se cierra (el techo baja y pesa) o se abre
        if (cuarto != null)
        {
            float r = 1f - 0.05f * osc + 0.1f * luz;
            cuarto.localScale = new Vector3(cuartoEsc.x * r, cuartoEsc.y * (1f - 0.2f * osc), cuartoEsc.z * r);
        }
        for (int i = 0; i < lamparas.Length; i++) lamparas[i].intensity = lamparas0[i] * (1f - 0.96f * osc + 1.3f * luz);
        if (luzSala != null)
        {
            luzSala.intensity = luzSala0 * (1f - 0.93f * osc + 0.25f * luz);
            luzSala.color = Color.Lerp(colorLuz0, new Color(0.55f, 0.5f, 0.95f), osc * 0.8f);
        }
        if (luzMesa != null) luzMesa.intensity = luzMesa0 * (1f - 0.72f * osc + 0.5f * luz);
        RenderSettings.ambientIntensity = ambienteLuz0 * (1f - 0.62f * osc + 0.1f * luz);
        if (bloqueSala == null) bloqueSala = new MaterialPropertyBlock();
        Pintar(lucecitas, osc, 0.1f, 1f);
        Pintar(vidrios, osc, 0.12f, 1.8f);
        if (cupula != null)
        {
            if (bloque == null) bloque = new MaterialPropertyBlock();
            Color c = osc > 0f ? cieloOscuro : cieloLuz;
            c.a *= osc > 0f ? osc : luz;
            bloque.SetColor("_BaseColor", c);
            cupula.SetPropertyBlock(bloque);
            cupula.enabled = c.a > 0.004f;
        }
        if (vineta != null)
        {
            if (vineta.gameObject.activeSelf != osc > 0.01f) vineta.gameObject.SetActive(osc > 0.01f);
            vineta.alpha = osc;
        }
    }

    /// Oscurece piezas que no dependen de la luz de la sala (k = cuánto les queda de color con todo el miedo).
    void Pintar(Renderer[] piezas, float osc, float k, float opacidad)
    {
        foreach (var r in piezas)
        {
            if (r == null) continue;
            if (osc < 0.005f) { r.SetPropertyBlock(null); continue; }
            var m = r.sharedMaterial;
            float q = Mathf.Lerp(1f, k, osc);
            Color c = m.GetColor("_BaseColor");
            bloqueSala.Clear();
            bloqueSala.SetColor("_BaseColor", new Color(c.r * q, c.g * q, c.b * q, Mathf.Clamp01(c.a * Mathf.Lerp(1f, opacidad, osc))));
            if (m.HasProperty("_EmissionColor")) bloqueSala.SetColor("_EmissionColor", m.GetColor("_EmissionColor") * q);
            r.SetPropertyBlock(bloqueSala);
        }
    }

    IEnumerator MostrarBanner()
    {
        if (bannerFrase == null) { yield return D.Guia(fraseCierre); yield break; }
        if (textoBanner != null) textoBanner.text = fraseCierre;
        ((RectTransform)bannerFrase.transform).anchoredPosition = posBanner;
        bannerFrase.gameObject.SetActive(true);
        SonidosCap3.Premio();
        StartCoroutine(DialogoCap2.PopSuave(bannerFrase.transform, 0.9f));
        yield return DialogoCap2.Fundir(bannerFrase, 0f, 1f, 0.6f);
        bannerFrase.blocksRaycasts = false;
        D.GuiaHablando(true);
        yield return new WaitForSeconds(Mathf.Max(3.5f, fraseCierre.Length * 0.065f));
        D.GuiaHablando(false);
        yield return new WaitForSeconds(0.5f);
        yield return DialogoCap2.Fundir(bannerFrase, 1f, 0f, 0.6f);
        bannerFrase.gameObject.SetActive(false);
    }
}
