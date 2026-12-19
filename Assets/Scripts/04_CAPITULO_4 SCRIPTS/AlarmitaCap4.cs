using System.Collections;
using UnityEngine;

/// <summary>
/// Capítulo 4 · La alarmita. Cambia de ánimo (cara, color y bracitos), suena y corre a saltitos.
///   alarmita.Animar(AlarmitaCap4.Animo.Asustada);   yield return alarmita.Sonar(1.3f);
///   yield return alarmita.Correr(puntos, 9f);
/// </summary>
public class AlarmitaCap4 : MonoBehaviour
{
    public enum Animo { Asustada, Contenta, Tranquila, Apagada }

    [Header("Piezas")]
    public Transform cuerpo;
    public Transform martillo;
    public Transform[] brazos;
    public Transform[] pies;
    public GameObject caraAsustada, caraContenta, caraTranquila;
    [Tooltip("Piezas que cambian de color (cuerpo y brazos)")]
    public Renderer[] conColor;

    [Header("Ojos, boca y luces")]
    public Transform[] ojos;
    public Transform[] pupilas;
    public Transform bocaAsustada;
    [Tooltip("La sonrisa, aparte de las mejillas: se esconde mientras la boquita hace «¡oh!»")]
    public GameObject sonrisa;
    [Tooltip("Aros de luz que salen de ella cuando suena")]
    public Renderer[] aros;
    public Color aroFuerte = new Color(1f, 0.45f, 0.40f), aroSuave = new Color(1f, 0.82f, 0.45f);

    /// <summary>Lo que sigue con los ojos (null = mira alrededor y a la cámara).</summary>
    [System.NonSerialized] public Transform mirada;
    /// <summary>Abre la boquita en «¡oh!» sin dejar de estar contenta.</summary>
    [System.NonSerialized] public bool sorprendida;
    /// <summary>Mientras habla: boquita redonda abierta, chiquita y quieta.</summary>
    [System.NonSerialized] public bool hablando;
    /// <summary>Mareada: los ojitos le dan vueltas y se bambolea.</summary>
    [System.NonSerialized] public bool mareada;
    /// <summary>Cara de «¿en serio?»: ojos a medio abrir mirando de frente y la boca hecha una rayita.</summary>
    [System.NonSerialized] public bool seria;
    /// <summary>Trota sin parar (0 = quieta, 1 = a toda carrera). Quien la mueve de lugar usa Brinco para subirla.</summary>
    [System.NonSerialized] public float trote;
    public float Brinco => salto;

    [Tooltip("Espirales de los ojitos: salen cuando está mareada, en vez de las pupilas")]
    public Transform[] espirales;

    [Header("Colores")]
    public Color rojo = new Color(0.93f, 0.47f, 0.45f);
    public Color amarillo = new Color(0.97f, 0.80f, 0.50f);
    public Color menta = new Color(0.59f, 0.85f, 0.75f);
    public Color gris = new Color(0.70f, 0.72f, 0.84f);

    [Header("Sonido")]
    public AudioClip sonidoAlarma;
    [Range(0f, 1f)] public float volumen = 0.5f;

    public Animo Actual { get; private set; } = Animo.Asustada;

    Material material;
    Color color, colorMeta;
    float brazo, brazoMeta, sonando, salto, pasos, mareo;
    Vector3 cuerpoBase, escalaBase, empuje;
    float tiempoEmpuje = 9f;
    bool trotaba;
    Vector3[] pieBase, ojoEscala, pupilaBase;
    Vector3 bocaEscala;
    Vector2 vista, vistaMeta;
    float proximaVista, proximoPestaneo = 1.5f, pestaneo = -1f, brilloAros, fuerzaAros, asombro, seriedad;
    Light luzAlarma;
    MaterialPropertyBlock bloque;

    void Awake()
    {
        cuerpoBase = cuerpo.localPosition;
        escalaBase = cuerpo.localScale;
        pieBase = new Vector3[pies.Length];
        for (int i = 0; i < pies.Length; i++) pieBase[i] = pies[i].localPosition;
        material = new Material(conColor[0].sharedMaterial);
        foreach (var r in conColor) r.sharedMaterial = material;
        ojoEscala = new Vector3[ojos.Length]; pupilaBase = new Vector3[pupilas.Length];
        for (int i = 0; i < ojos.Length; i++) ojoEscala[i] = ojos[i].localScale;
        for (int i = 0; i < pupilas.Length; i++) pupilaBase[i] = pupilas[i].localPosition;
        if (bocaAsustada != null) bocaEscala = bocaAsustada.localScale;
        bloque = new MaterialPropertyBlock();
        foreach (var a in aros) a.enabled = false;
        luzAlarma = new GameObject("Luz de alarma").AddComponent<Light>();
        luzAlarma.transform.SetParent(transform, false);
        luzAlarma.transform.localPosition = new Vector3(0f, 0.9f, 0.7f);
        luzAlarma.type = LightType.Point; luzAlarma.range = 26f; luzAlarma.intensity = 0f; luzAlarma.enabled = false;
        Animar(Animo.Asustada);
        color = colorMeta; brazo = brazoMeta;
    }

    /// <summary>Un empujoncito: se ladea hacia «hacia», se aplasta un poquito y vuelve.</summary>
    public void Empujar(Vector3 hacia) { empuje = transform.InverseTransformDirection(hacia.normalized); tiempoEmpuje = 0f; }

    void OnDestroy() { if (material != null) Destroy(material); }

    public void Animar(Animo a)
    {
        Actual = a;
        seria = false;
        caraAsustada.SetActive(a == Animo.Asustada);
        caraContenta.SetActive(a == Animo.Contenta);
        caraTranquila.SetActive(a == Animo.Tranquila || a == Animo.Apagada);
        foreach (var o in ojos) o.gameObject.SetActive(a == Animo.Asustada || a == Animo.Contenta);   // dormidita: ojos cerrados
        if (a != Animo.Contenta) { sorprendida = false; asombro = 0f; }
        if (bocaAsustada != null) bocaAsustada.gameObject.SetActive(a == Animo.Asustada);
        colorMeta = a == Animo.Asustada ? rojo : a == Animo.Contenta ? amarillo : a == Animo.Tranquila ? menta : gris;
        brazoMeta = a == Animo.Asustada ? 140f : a == Animo.Contenta ? 45f : 14f;
    }

    /// <summary>Suena: el martillito va de campana en campana y ella vibra. fuerza baja = aviso tranquilo.</summary>
    public IEnumerator Sonar(float segundos, float fuerza = 1f)
    {
        CinematicaDescensoCap3.Sonido(sonidoAlarma, volumen * Mathf.Lerp(0.5f, 1f, fuerza));
        float x = 0f;
        while (x < segundos)
        {
            x += Time.deltaTime;
            fuerzaAros = fuerza;
            brilloAros = Mathf.Clamp01(Mathf.Min(x / 0.2f, (segundos - x) / 0.4f));
            sonando = fuerza * Mathf.Sin(Mathf.Clamp01(x / segundos) * Mathf.PI);
            yield return null;
        }
        sonando = 0f; brilloAros = 0f;
    }

    /// <summary>Corre a saltitos por los puntos (en el mundo) y termina mirando hacia «mirarAlFinal».</summary>
    public IEnumerator Correr(Vector3[] puntos, float velocidad, Vector3? mirarAlFinal = null, float altoSalto = 0.9f)
    {
        for (int i = 0; i < puntos.Length; i++)
        {
            Vector3 desde = transform.position, hasta = puntos[i];
            float largo = Vector3.Distance(desde, hasta);
            if (largo < 0.05f) continue;
            int saltos = Mathf.Max(1, Mathf.RoundToInt(largo / 3.2f));
            float dur = largo / Mathf.Max(0.1f, velocidad), x = 0f;
            Vector3 dir = hasta - desde; dir.y = 0f;
            Quaternion giro = dir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(dir) : transform.rotation;
            while (x < dur)
            {
                x += Time.deltaTime;
                float k = Mathf.Clamp01(x / dur), arco = Mathf.Abs(Mathf.Sin(k * saltos * Mathf.PI));
                transform.position = Vector3.Lerp(desde, hasta, k) + Vector3.up * arco * altoSalto;
                transform.rotation = Quaternion.Slerp(transform.rotation, giro, 1f - Mathf.Exp(-12f * Time.deltaTime));
                salto = arco; pasos = k * saltos;
                yield return null;
            }
            transform.position = hasta;
        }
        salto = 0f; pasos = 0f;
        if (mirarAlFinal.HasValue) yield return Mirar(mirarAlFinal.Value, 0.35f);
    }

    /// <summary>Corre a saltitos por una sola curva redonda que pasa por todos los puntos, sin esquinas ni paradas.</summary>
    public IEnumerator CorrerCurva(Vector3[] puntos, float velocidad, Vector3? mirarAlFinal = null, float altoSalto = 0.9f)
    {
        // la curva se parte en pasitos y se mide, para que vaya siempre a la misma velocidad
        const int Trozos = 24;
        int n = puntos.Length, total = n * Trozos;
        var p = new Vector3[total + 1];
        var largo = new float[total + 1];
        Vector3 inicio = transform.position;
        System.Func<int, Vector3> P = k => k <= 0 ? inicio : puntos[Mathf.Min(k, n) - 1];
        for (int i = 0; i <= total; i++)
        {
            int s = Mathf.Min(i / Trozos, n - 1);
            float u = i / (float)Trozos - s;
            Vector3 a = P(s - 1), b = P(s), c = P(s + 1), d = P(s + 2);
            p[i] = 0.5f * (2f * b + (c - a) * u + (2f * a - 5f * b + 4f * c - d) * u * u + (3f * b - a - 3f * c + d) * u * u * u);
            if (i > 0) largo[i] = largo[i - 1] + Vector3.Distance(p[i - 1], p[i]);
        }
        float todo = largo[total];
        int saltos = Mathf.Max(1, Mathf.RoundToInt(todo / 3.2f)), j = 0;
        for (float x = 0f; x < todo; x += velocidad * Time.deltaTime)
        {
            while (j < total - 1 && largo[j + 1] < x) j++;
            float k = x / todo, arco = Mathf.Abs(Mathf.Sin(k * saltos * Mathf.PI));
            transform.position = Vector3.Lerp(p[j], p[j + 1], Mathf.InverseLerp(largo[j], largo[j + 1], x)) + Vector3.up * arco * altoSalto;
            Vector3 dir = p[Mathf.Min(j + 2, total)] - p[j]; dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-9f * Time.deltaTime));
            salto = arco; pasos = k * saltos;
            yield return null;
        }
        transform.position = p[total];
        salto = 0f; pasos = 0f;
        if (mirarAlFinal.HasValue) yield return Mirar(mirarAlFinal.Value, 0.5f);
    }

    public IEnumerator Mirar(Vector3 objetivo, float duracion)
    {
        Vector3 dir = objetivo - transform.position; dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) yield break;
        Quaternion a = transform.rotation, b = Quaternion.LookRotation(dir);
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(a, b, Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
    }

    void Update()
    {
        float t = Time.time, suave = 1f - Mathf.Exp(-5f * Time.deltaTime);
        if (trote > 0f || trotaba)
        {
            pasos += Time.deltaTime * 4f;
            salto = Mathf.Abs(Mathf.Sin(pasos * Mathf.PI)) * trote;
            trotaba = trote > 0f;
        }
        color = Color.Lerp(color, colorMeta, suave);
        material.SetColor("_BaseColor", color * (1f + 0.22f * brilloAros * (0.5f + 0.5f * Mathf.Sin(t * 13f))));
        brazo = Mathf.Lerp(brazo, brazoMeta, suave);

        bool asustada = Actual == Animo.Asustada && !seria;
        if (Actual == Animo.Asustada && caraAsustada.activeSelf == seria) caraAsustada.SetActive(!seria);
        float respira = Mathf.Sin(t * (asustada ? 5f : 1.9f)) * (asustada ? 0.012f : 0.02f);
        cuerpo.localScale = Vector3.Scale(escalaBase, new Vector3(1f - respira, 1f + respira + salto * 0.05f, 1f - respira));
        cuerpo.localPosition = cuerpoBase + new Vector3(Mathf.Sin(t * 46f) * 0.022f * sonando + (asustada ? Mathf.Sin(t * 17f) * 0.004f : 0f), respira * 0.5f, 0f);
        mareo = Mathf.MoveTowards(mareo, mareada ? 1f : 0f, Time.deltaTime * 1.5f);
        cuerpo.localRotation = Quaternion.Euler(Mathf.Cos(t * 2.1f) * 5f * mareo, vista.x * 9f * (1f - 0.7f * mareo), Mathf.Sin(t * 37f) * 4f * sonando + (asustada ? 0f : Mathf.Sin(t * 1.7f) * 3f) + Mathf.Sin(t * 2.1f) * 9f * mareo);
        if (tiempoEmpuje < 1.2f)
        {
            tiempoEmpuje += Time.deltaTime;
            float k = Mathf.Clamp01(tiempoEmpuje / 0.06f) * Mathf.Exp(-4.5f * tiempoEmpuje) * Mathf.Cos(tiempoEmpuje * 11f);
            cuerpo.localPosition += new Vector3(empuje.x * 0.09f, Mathf.Min(0f, empuje.y) * 0.03f, 0f) * k;
            cuerpo.localRotation = Quaternion.Euler(0f, 0f, -empuje.x * 15f * k) * cuerpo.localRotation;
            cuerpo.localScale = Vector3.Scale(cuerpo.localScale, new Vector3(1f + 0.07f * k * (Mathf.Abs(empuje.y) - Mathf.Abs(empuje.x)), 1f + 0.07f * k * (Mathf.Abs(empuje.x) - Mathf.Abs(empuje.y)), 1f));
        }
        martillo.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 42f) * 42f * sonando);
        for (int i = 0; i < brazos.Length; i++)
        {
            float lado = i == 0 ? -1f : 1f;
            // contenta: de vez en cuando levanta las dos manitos y las agita (hacia arriba y afuera, sin meterlas al cuerpo)
            float saluda = Actual == Animo.Contenta ? Mathf.Clamp01(Mathf.Sin(t * 0.9f) * 3f - 1f) : 0f;
            float agita = asustada ? Mathf.Sin(t * 9f + i * 1.3f) * (14f + 14f * salto) : Mathf.Sin(t * 1.9f + i) * 9f * (1f - saluda);
            float vaiven = Mathf.Sin(t * (asustada ? 7f : 1.6f) + i * 1.7f) * (asustada ? 16f : 9f) * (1f - saluda);
            brazos[i].localRotation = Quaternion.Euler(vaiven, 0f, lado * (Mathf.Lerp(brazo, 118f + Mathf.Sin(t * 9f) * 16f, saluda) + agita));
        }
        Ojos(t, asustada);
        Luces();
        for (int i = 0; i < pies.Length; i++)
            pies[i].localPosition = pieBase[i] + new Vector3(0f, asustada && salto <= 0f ? Mathf.Max(0f, Mathf.Sin(t * 8f + i * Mathf.PI)) * 0.025f : 0f, Mathf.Sin((pasos + i) * Mathf.PI) * 0.09f * Mathf.Clamp01(salto * 2f));
    }

    /// Los ojos siguen lo que pasa, miran alrededor y pestañean.
    void Ojos(float t, bool asustada)
    {
        float dt = Time.deltaTime;
        if (ojos.Length == 0) return;
        seriedad = Mathf.MoveTowards(seriedad, seria ? 1f : 0f, dt * 5f);
        if (seria) vistaMeta = Vector2.zero;
        else if (mareada) vistaMeta = new Vector2(Mathf.Cos(t * 4.2f), Mathf.Sin(t * 4.2f)) * 0.9f;
        else if (mirada != null && mirada.gameObject.activeInHierarchy)
        {
            Vector3 d = transform.InverseTransformDirection((mirada.position - cuerpo.position).normalized);
            vistaMeta = new Vector2(Mathf.Clamp(d.x * 1.6f, -1f, 1f), Mathf.Clamp(d.y * 1.6f, -1f, 1f));
        }
        else if ((proximaVista -= dt) <= 0f)
        {
            proximaVista = asustada ? Random.Range(0.5f, 1.1f) : Random.Range(1.3f, 2.8f);
            vistaMeta = Random.value < 0.45f ? Vector2.zero : new Vector2(Random.Range(-0.9f, 0.9f), Random.Range(-0.3f, 0.6f));
        }
        vista = Vector2.Lerp(vista, vistaMeta, 1f - Mathf.Exp(-9f * dt));

        if (pestaneo < 0f && (proximoPestaneo -= dt) <= 0f) { pestaneo = 0f; proximoPestaneo = asustada ? Random.Range(1.2f, 2.6f) : Random.Range(2f, 4f); }
        float cierre = 0f;
        if (pestaneo >= 0f) { pestaneo += dt / 0.2f; cierre = Mathf.Sin(Mathf.Clamp01(pestaneo) * Mathf.PI); if (pestaneo >= 1f) pestaneo = -1f; }
        asombro = Mathf.MoveTowards(asombro, sorprendida ? 1f : 0f, dt * 4f);
        float ancho = asustada ? 1.06f + 0.06f * sonando : 1f + 0.07f * asombro;
        for (int i = 0; i < ojos.Length; i++)
        {
            ojos[i].localScale = new Vector3(ojoEscala[i].x * ancho, ojoEscala[i].y * ancho * Mathf.Max(0.07f, 1f - cierre) * (1f - 0.45f * seriedad), ojoEscala[i].z);
            pupilas[i].localPosition = pupilaBase[i] + new Vector3(vista.x * 0.05f, vista.y * 0.058f, 0f) + (asustada ? new Vector3(Mathf.Sin(t * 23f), Mathf.Cos(t * 19f), 0f) * 0.002f : Vector3.zero);
            pupilas[i].localScale = Vector3.one * Mathf.Lerp(pupilas[i].localScale.x, seria ? 0.62f : asustada ? 0.85f : 1.22f, 1f - Mathf.Exp(-6f * dt));
        }
        for (int i = 0; i < espirales.Length; i++)
        {
            // las pupilas se encogen y crece la espiral, girando hacia adentro
            float k = Mathf.SmoothStep(0f, 1f, mareo);
            espirales[i].gameObject.SetActive(k > 0.01f);
            espirales[i].localScale = Vector3.one * Mathf.Max(0.001f, k);
            espirales[i].localRotation = Quaternion.Euler(0f, 0f, t * (i == 0 ? 150f : -150f));
            pupilas[i].gameObject.SetActive(k < 0.5f);
        }
        if (bocaAsustada != null && Actual == Animo.Asustada && seriedad > 0f) bocaAsustada.localScale = Vector3.Scale(bocaEscala, Vector3.Lerp(Vector3.one, new Vector3(1.75f, 0.17f, 1f), seriedad));
        else if (bocaAsustada != null && !asustada)
        {
            // una boca a la vez: la sonrisa se cambia por la redonda
            bool oh = asombro > 0.02f || hablando;
            bocaAsustada.gameObject.SetActive(oh);
            if (sonrisa != null) sonrisa.SetActive(!oh);
            float tam = Mathf.Lerp(0.45f, 1.05f, Mathf.SmoothStep(0f, 1f, asombro));
            if (hablando) tam = Mathf.Max(tam, 0.55f);
            bocaAsustada.localScale = bocaEscala * (tam * (hablando ? 1f : 1f + 0.04f * Mathf.Sin(t * 5f)));
        }
        else if (bocaAsustada != null && hablando) bocaAsustada.localScale = bocaEscala;
        else if (bocaAsustada != null) bocaAsustada.localScale = Vector3.Scale(bocaEscala, new Vector3(1f + 0.15f * sonando, 1f + Mathf.Sin(t * 5f) * 0.08f + 0.45f * Mathf.Abs(sonando), 1f));
    }

    /// Cuando suena se enciende: luz que late y aros que se abren (fuertes y rojos, o suaves y amarillos).
    void Luces()
    {
        Color c = Color.Lerp(aroSuave, aroFuerte, Mathf.InverseLerp(0.4f, 1f, fuerzaAros));
        luzAlarma.enabled = brilloAros > 0.01f;
        luzAlarma.color = c;
        luzAlarma.intensity = brilloAros * Mathf.Lerp(16f, 34f, fuerzaAros) * (0.6f + 0.4f * Mathf.Sin(Time.time * 9f));
        var D = DialogoCap2.I;
        for (int i = 0; i < aros.Length; i++)
        {
            aros[i].enabled = brilloAros > 0.01f;
            if (!aros[i].enabled) continue;
            float f = Mathf.Repeat(Time.time * 0.8f + i / (float)aros.Length, 1f);
            aros[i].transform.localScale = new Vector3(1f, 1f, 1f) * Mathf.Lerp(0.6f, Mathf.Lerp(1.25f, 1.9f, fuerzaAros), f);
            if (D != null && D.camara != null) aros[i].transform.rotation = Quaternion.LookRotation(aros[i].transform.position - D.camara.transform.position);
            c.a = brilloAros * 0.75f * Mathf.Sin(Mathf.Sqrt(f) * Mathf.PI);
            bloque.SetColor("_BaseColor", c);
            aros[i].SetPropertyBlock(bloque);
        }
    }
}
