using System.Collections;
using UnityEngine;

/// <summary>
/// Capítulo 4 · Cuarto 4 «Miedo»: un dormitorio de noche. Ella se mete debajo de la manta y mira los monstruos. Revelar():
/// ¡clic!, se prende la luz y cada monstruo, con la misma forma, resulta ser una cosa de todos los días; ella queda con
/// cara de «¿en serio?». Calmar(): se quita la manta y descansa.
/// </summary>
public class MiedoCap4 : MonoBehaviour
{
    [System.Serializable]
    public class Monstruo
    {
        public string nombre;
        [Tooltip("Base en el piso: de ahí crece y se mece")]
        public Transform raiz;
        public Renderer[] piezas;
        public Renderer ojos, boca;
        [Tooltip("De noche gira de lado a lado, como buscando (grados)")]
        public float busca;
        [System.NonSerialized] public Vector3 escala, ojoEscala, bocaEscala;
        [System.NonSerialized] public Quaternion giro;
        [System.NonSerialized] public Color[] color;
    }

    public Cap4Sala3Habitaciones sala;
    public AlarmitaCap4 alarmita;
    [Header("La colcha")]
    [Tooltip("Malla que se arma sola sobre la cama (el pivote en el centro del colchón)")]
    public MeshFilter colcha;
    [Tooltip("Medio ancho del colchón, desde la cabecera (−) hasta los pies (+), alto del colchón y cuánto cuelga")]
    public float medioAncho = 7.7f, cabecera = -3.4f, pies = 7.6f, alto = 2.78f, cuelga = 1.7f;
    [Tooltip("Tamaño del bulto que hace ella debajo, y hasta dónde la tapa ya arropada (desde sus pies)")]
    public float radioBulto = 3.1f, hastaLosOjos = 2.35f, sentada = 1.25f;

    [Header("Monstruos")]
    public Monstruo[] monstruos;
    [Tooltip("Con la luz apagada se ven más grandes")]
    public float crece = 1.16f;
    [ColorUsage(false)] public Color silueta = new Color(0.05f, 0.06f, 0.16f);
    [Tooltip("Segundos con la cara de «¿en serio?»")]
    public float segundosSeria = 2.2f;

    [Header("La luz")]
    public Light lampara;
    public float fuerzaLampara = 60f;
    public Renderer bombillo;
    [Tooltip("Resplandor suave alrededor de la lámpara")]
    public Renderer brillo;
    [Tooltip("Después del clic, cada monstruo se vuelve lo que es, uno detrás del otro")]
    public float esperaPrimero = 0.7f, entreUnoYOtro = 0.45f;
    [ColorUsage(false)] public Color ambienteClaro = new Color(0.90f, 0.86f, 0.80f);

    [Header("Sonido")]
    public AudioSource viento;
    public AudioClip clic;
    [Range(0f, 1f)] public float volumen = 0.6f;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), Emision = Shader.PropertyToID("_EmissionColor");
    Color emision;
    float desdeClic;
    bool[] cambiado;
    MaterialPropertyBlock mpb;
    Vector3 lugar;
    bool listo, prendida, tapada, usada, sentadita;
    float luz, aparece, tope, baja;
    Mesh malla;
    Vector3[] base_, puntos;
    const int NX = 44, NZ = 34;

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
        lugar = sala.cuartos[3].puntoAlarmita.position - transform.position;
        emision = bombillo.sharedMaterial.GetColor(Emision);
        cambiado = new bool[monstruos.Length];
        Armar();
        foreach (var m in monstruos)
        {
            m.escala = m.raiz.localScale; m.giro = m.raiz.localRotation;
            m.ojoEscala = m.ojos.transform.localScale; m.bocaEscala = m.boca.transform.localScale;
            m.color = new Color[m.piezas.Length];
            for (int i = 0; i < m.piezas.Length; i++) m.color[i] = m.piezas[i].sharedMaterial.GetColor(BaseColor);
        }
        listo = true;
    }

    void OnEnable()
    {
        if (!listo) return;
        prendida = tapada = usada = sentadita = false; luz = aparece = baja = 0f; tope = 0f; desdeClic = 0f;
        for (int i = 0; i < cambiado.Length; i++) cambiado[i] = false;
        LateUpdate();
    }

    void OnDisable()
    {
        if (!listo) return;
        malla.vertices = base_; malla.RecalculateNormals();
        Brazos(true);
        alarmita.mirada = null; alarmita.seria = false;
    }

    void Brazos(bool si) { foreach (var b in alarmita.brazos) if (b != null) b.gameObject.SetActive(si); }

    /// <summary>¡Clic! Se prende la luz.</summary>
    public void Revelar()
    {
        if (prendida || !isActiveAndEnabled) return;
        prendida = true;
        CinematicaDescensoCap3.Sonido(clic, volumen);
        sala.CambiarAmbiente(ambienteClaro);
        StartCoroutine(EnSerio());
    }

    /// Mira lo que eran, se voltea hacia nosotros y se queda así: . ___ .
    IEnumerator EnSerio()
    {
        alarmita.mirada = monstruos[0].ojos.transform;
        yield return new WaitForSeconds(1f);
        if (!tapada) yield break;
        alarmita.mirada = null;
        alarmita.seria = true;
        yield return new WaitForSeconds(segundosSeria);
        alarmita.seria = false;
    }

    /// <summary>Ya no hay de qué esconderse: suelta la manta.</summary>
    public void Calmar()
    {
        if (!tapada || !isActiveAndEnabled) return;
        Revelar();
        // sigue arropadita mientras el guía habla: se destapa sola cuando salta de la cama.
        // Sin ponerse verde: enseguida se escapa (Vale, 17-dic-2026)
    }

    void Destapar() { tapada = false; sentadita = true; Brazos(true); alarmita.seria = false; alarmita.mirada = null; }

    /// La colcha plana: arriba del colchón y colgando por los lados y los pies.
    void Armar()
    {
        malla = new Mesh { name = "Colcha" };
        base_ = new Vector3[(NX + 1) * (NZ + 1)]; puntos = new Vector3[base_.Length];
        var uv = new Vector2[base_.Length];
        var tri = new int[NX * NZ * 6];
        float ancho = medioAncho + cuelga, largo = pies - cabecera + cuelga;
        for (int j = 0, v = 0; j <= NZ; j++)
            for (int i = 0; i <= NX; i++, v++)
            {
                float s = Mathf.Lerp(-ancho, ancho, i / (float)NX), w = Mathf.Lerp(0f, largo, j / (float)NZ);
                float ex = Mathf.Max(0f, Mathf.Abs(s) - medioAncho), ez = Mathf.Max(0f, w - (pies - cabecera));
                float x = Mathf.Sign(s) * (Mathf.Min(Mathf.Abs(s), medioAncho) + 0.25f * ex), z = cabecera + Mathf.Min(w, pies - cabecera) + 0.25f * ez;
                float caida = Mathf.Max(ex, ez), dobladillo = w < 0.7f ? 0.16f * Mathf.Sin(w / 0.7f * Mathf.PI) : 0f;
                base_[v] = new Vector3(x, alto - caida + dobladillo + 0.04f * Mathf.Sin(x * 1.3f + z * 0.7f), z);
                uv[v] = new Vector2((s + ancho) / 7f, w / 7f);
            }
        for (int j = 0, k = 0; j < NZ; j++)
            for (int i = 0; i < NX; i++)
            {
                int a = j * (NX + 1) + i, b = a + NX + 1;
                tri[k++] = a; tri[k++] = b; tri[k++] = a + 1; tri[k++] = a + 1; tri[k++] = b; tri[k++] = b + 1;
            }
        malla.vertices = base_; malla.uv = uv; malla.triangles = tri;
        malla.RecalculateNormals(); malla.RecalculateBounds();
        colcha.sharedMesh = malla;
    }

    /// El bulto que hace ella debajo: la tapa entera mientras se mete; arropada, solo hasta los ojitos.
    void Bulto(float t)
    {
        Transform c = colcha.transform;
        Vector3 ella = c.InverseTransformPoint(alarmita.transform.position);
        // cuando ya se bajó de la cama, la colcha se queda quieta (no la persigue por encima)
        bool debajo = (tapada || !usada) && Mathf.Abs(ella.x) < medioAncho + 1f && ella.z > cabecera - 2.5f && ella.z < pies + 0.6f;
        tope = Mathf.MoveTowards(tope, debajo ? 1f : 0f, Time.deltaTime / 0.6f);
        // siempre arropada hasta los ojitos, también mientras se desliza hacia la almohada
        float meta = sentadita ? sentada : hastaLosOjos;
        baja = Mathf.MoveTowards(baja, meta, Time.deltaTime * 2.5f);
        float tiembla = tapada && !prendida ? 0.06f * Mathf.Sin(t * 29f) : 0f;
        for (int v = 0; v < base_.Length; v++)
        {
            Vector3 p = base_[v];
            float d = new Vector2(p.x - ella.x, (p.z - ella.z) * 1.08f).magnitude, f = 1f / (1f + Mathf.Pow(d / radioBulto, 4f));
            // mide desde el colchón (no desde sus brinquitos), para que el bulto avance suave
            float arriba = alto + baja + tiembla + 0.08f * Mathf.Sin(p.x * 2.1f + t * 0.5f);
            p.y = Mathf.Max(p.y, Mathf.Lerp(p.y, arriba, f * Mathf.SmoothStep(0f, 1f, tope)));
            puntos[v] = p;
        }
        malla.vertices = puntos;
        malla.RecalculateNormals();
    }

    IEnumerator Descansar()
    {
        alarmita.Animar(AlarmitaCap4.Animo.Contenta);
        yield return new WaitForSeconds(2.1f);
        alarmita.Animar(AlarmitaCap4.Animo.Tranquila);
    }

    void LateUpdate()
    {
        float t = Time.time, dt = Time.deltaTime;
        aparece = Mathf.MoveTowards(aparece, 1f, dt / 0.6f);
        luz = Mathf.MoveTowards(luz, prendida ? 1f : 0f, dt / 0.5f);
        float k = Mathf.SmoothStep(0f, 1f, luz);
        lampara.intensity = fuerzaLampara * k;
        mpb.SetColor(BaseColor, Color.Lerp(silueta * 2.5f, Color.white, k)); mpb.SetColor(Emision, emision * k); bombillo.SetPropertyBlock(mpb); mpb.Clear();
        if (brillo != null) { brillo.enabled = k > 0.01f; Pintar(brillo, new Color(1f, 0.82f, 0.55f, 0.85f * k * (0.97f + 0.03f * Mathf.Sin(t * 2f)))); }
        if (prendida) desdeClic += dt;
        if (viento != null) viento.pitch = Mathf.Lerp(1f, 0.85f, k);

        for (int n = 0; n < monstruos.Length; n++)
        {
            // de noche es una silueta que respira y se mece; con la luz tiene la misma forma, pero con sus colores
            var m = monstruos[n];
            float kn = prendida ? Mathf.Clamp01((desdeClic - esperaPrimero - entreUnoYOtro * n) / 0.5f) : 0f;
            // todos a la vez, con la luz: un solo «pop» suave
            if (kn > 0f && !cambiado[n]) { cambiado[n] = true; if (n == 0 || entreUnoYOtro > 0.01f) SonidosCap3.Pop(); }
            float q = 1f - kn, f = n * 2.1f, r = Mathf.Sin(t * 1.5f + f), rebote = Mathf.Sin(kn * Mathf.PI) * 0.12f;
            m.raiz.localScale = Vector3.Scale(m.escala, new Vector3(1f - 0.02f * r * q, 1f + 0.035f * r * q, 1f)) * (Mathf.Lerp(1f, crece, q) + rebote);
            m.raiz.localRotation = m.giro * Quaternion.Euler(0f, Mathf.Sin(t * 0.7f + f) * m.busca * q, Mathf.Sin(t * 0.9f + f) * 3.2f * q);
            for (int i = 0; i < m.piezas.Length; i++) Pintar(m.piezas[i], Color.Lerp(silueta, m.color[i], kn));
            float a = Mathf.SmoothStep(0f, 1f, aparece) * (1f - kn);
            m.ojos.enabled = m.boca.enabled = a > 0.003f;
            Pintar(m.ojos, new Color(1f, 1f, 1f, a)); Pintar(m.boca, new Color(1f, 1f, 1f, a));
            m.ojos.transform.localScale = Vector3.Scale(m.ojoEscala, new Vector3(1f, Mathf.Max(0.05f, Parpadeo(t + f)), 1f));
            m.boca.transform.localScale = Vector3.Scale(m.bocaEscala, new Vector3(1f, 1f + 0.16f * Mathf.Sin(t * 2.3f + f), 1f));
        }

        // al llegar a su sitio queda arropadita; si sale corriendo, la suelta
        float lejos = Vector3.Distance(alarmita.transform.position, transform.position + lugar);
        Vector3 enCama = colcha.transform.InverseTransformPoint(alarmita.transform.position);
        if (!tapada && !usada && enCama.z < pies && Mathf.Abs(enCama.x) < medioAncho) { tapada = true; Brazos(false); }
        if (!usada && lejos < 0.5f) usada = true;
        if (tapada && usada && lejos > 1.2f) Destapar();
        if (tapada && !prendida && usada) alarmita.mirada = monstruos[(int)(t / 1.3f) % monstruos.Length].ojos.transform;
        Bulto(t);
    }

    /// 1 = abierto. Se cierra un momentico cada tanto.
    static float Parpadeo(float t)
    {
        float x = Mathf.Repeat(t, 3.4f);
        return x < 0.26f ? 1f - Mathf.Sin(x / 0.26f * Mathf.PI) : 1f;
    }

    void Pintar(Renderer r, Color c) { mpb.SetColor(BaseColor, c); r.SetPropertyBlock(mpb); }
}
