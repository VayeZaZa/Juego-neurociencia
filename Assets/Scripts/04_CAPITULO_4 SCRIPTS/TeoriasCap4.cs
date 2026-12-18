using System.Collections;
using UnityEngine;

/// <summary>
/// Capítulo 4 · Cuarto 2 «Teorías confusas»: dos voces se contradicen, después otras dos, y al final todas hablan a la vez
/// y tocan a la alarmita hasta que los ojitos se le vuelven espirales. Cada voz abre su propio camino, y ninguno
/// llega a ningún lado. Calmar(): se callan una por una, los caminos se desvanecen y el remolino se detiene.
///   Empezar() cuando la cámara entra al cuarto.
/// </summary>
public class TeoriasCap4 : MonoBehaviour
{
    [Header("Voces (de a dos: una dice algo y la siguiente le lleva la contraria)")]
    [Tooltip("Los globos: en la escena se colocan donde descansan")]
    public Transform[] voces;
    [Tooltip("El camino de cada voz, del mismo color")]
    public CaminoLocoCap4[] caminos;
    public AlarmitaCap4 alarmita;
    [Tooltip("Segundos que cada voz tiene para ella sola; después de las primeras, hablan atropelladas")]
    public float cadaVoz = 1.25f, cadaVozRapida = 0.45f;
    public int vocesConCalma = 4;
    [Tooltip("Cuánto se agranda y cuánto se acerca a ella mientras habla")]
    public float agranda = 0.45f, acerca = 0.28f;
    [Tooltip("Baja hasta esta altura al hablar, para que no se corte arriba")]
    public float alturaAlHablar = 9.2f;
    [Tooltip("Desde su lugar hasta el centro del cuerpo de la alarmita, y cuánto mide de radio")]
    public float alturaCuerpo = 4f, radioCuerpo = 2.7f;
    [Tooltip("Medio ancho y medio alto del globo en tamaño 1")]
    public Vector2 medioGlobo = new Vector2(5.5f, 2.5f);
    [Tooltip("Cuando ya hablaron todas: segundos entre toque y toque")]
    public float cadaToque = 0.75f;
    public AudioClip toque;
    [Range(0f, 1f)] public float volumen = 0.35f;

    [Header("Signos «?»")]
    public Transform[] dudas;
    public Transform centroDudas;
    public Vector2 radioDudas = new Vector2(4f, 1.8f);
    public float vueltaDudas = 6f, tamanoDudas = 0.72f;

    [Header("Fondo")]
    public Transform remolino;
    [Tooltip("Segundos que tarda una vuelta completa")]
    public float vueltaRemolino = 70f;
    public ParticleSystem niebla;

    Vector3[] lugar, escala, corre;
    Quaternion[] giro;
    float[] tamano, aplasta, habla;
    bool listo, empezo, calmado;
    float dudasNivel, rapidez = 1f;

    void Awake()
    {
        int n = voces.Length;
        lugar = new Vector3[n]; escala = new Vector3[n]; corre = new Vector3[n]; giro = new Quaternion[n];
        tamano = new float[n]; aplasta = new float[n]; habla = new float[n];
        for (int i = 0; i < n; i++) { lugar[i] = voces[i].position; escala[i] = voces[i].localScale; giro[i] = voces[i].localRotation; }
        listo = true;
    }

    void OnEnable()
    {
        if (!listo) return;
        empezo = calmado = false; dudasNivel = 0f; rapidez = 1f;
        for (int i = 0; i < voces.Length; i++) { tamano[i] = aplasta[i] = habla[i] = 0f; corre[i] = Vector3.zero; caminos[i].crecido = 0f; caminos[i].visible = 1f; }
        var e = niebla.emission; e.enabled = true;
        Update();
    }

    /// <summary>Empiezan a hablar las voces.</summary>
    public void Empezar()
    {
        if (empezo || !isActiveAndEnabled) return;
        empezo = true;
        StartCoroutine(Conversar());
    }

    /// Primero se entienden (y se contradicen); después ya no hay quien las siga.
    IEnumerator Conversar()
    {
        for (int i = 0; i < voces.Length; i++)
        {
            bool calma = i < vocesConCalma;
            alarmita.mirada = voces[i];   // voltea a ver a la que habla
            StartCoroutine(Hablar(i, calma ? cadaVoz : 0.8f));
            if (i == vocesConCalma) alarmita.mareada = true;
            yield return new WaitForSeconds(calma ? cadaVoz : cadaVozRapida);
        }
        alarmita.mirada = null;
        yield return new WaitForSeconds(0.5f);
        int n = voces.Length, k = 0, salto = n / 2 - 1;
        while (Mcd(salto, n) != 1) salto++;
        while (true)
        {
            StartCoroutine(Tocar(k));
            k = (k + salto) % n;
            yield return new WaitForSeconds(cadaToque);
        }
    }

    static int Mcd(int a, int b) => b == 0 ? a : Mcd(b, a % b);

    /// Salta grande y cerquita de ella, se le abre su camino, y luego se queda en su lugar.
    IEnumerator Hablar(int i, float segundos)
    {
        StartCoroutine(CrecerCamino(i));
        CinematicaDescensoCap3.Sonido(toque, volumen);
        Vector3 hacia = alarmita.transform.position + Vector3.up * alturaCuerpo - lugar[i];
        alarmita.Empujar(new Vector3(Mathf.Sign(hacia.x), 0f, 0f) * 0.7f);
        habla[i] = 1f;
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.35f)
        {
            float k = x - 1f;
            tamano[i] = 1f + 2.6f * k * k * k + 1.6f * k * k;   // rebote chiquito
            yield return null;
        }
        tamano[i] = 1f;
        yield return new WaitForSeconds(Mathf.Max(0f, segundos - 0.35f));
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.6f) { habla[i] = 1f - Mathf.SmoothStep(0f, 1f, x); yield return null; }
        habla[i] = 0f;
    }

    IEnumerator CrecerCamino(int i)
    {
        for (float x = 0f; x < 1f; x += Time.deltaTime / 2.2f) { caminos[i].crecido = 1f - (1f - x) * (1f - x); yield return null; }
        caminos[i].crecido = 1f;
    }

    /// Toma impulso, se le echa encima, ¡poc!, y rebota a su lugar.
    IEnumerator Tocar(int i)
    {
        Vector3 cuerpo = alarmita.transform.position + Vector3.up * alturaCuerpo, d = lugar[i] - cuerpo;
        d.z = 0f;
        Vector3 u = d.normalized;
        float ex = medioGlobo.x * escala[i].x, ey = medioGlobo.y * escala[i].y;
        float borde = 1f / Mathf.Sqrt(u.x * u.x / (ex * ex) + u.y * u.y / (ey * ey));
        Vector3 meta = cuerpo + u * (radioCuerpo + borde) - lugar[i];
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.6f)
        {
            float k = x < 0.35f ? -0.12f * Mathf.Sin(x / 0.35f * Mathf.PI * 0.5f) : Mathf.Lerp(-0.12f, 1f, Mathf.Pow((x - 0.35f) / 0.65f, 2f));
            corre[i] = meta * k;
            yield return null;
        }
        corre[i] = meta;
        CinematicaDescensoCap3.Sonido(toque, volumen);
        alarmita.Empujar(-u);
        for (float x = 0f; x < 1f; x += Time.deltaTime / 1.1f)
        {
            corre[i] = meta * Mathf.Pow(1f - x, 3f);
            aplasta[i] = Mathf.Exp(-5f * x) * Mathf.Cos(x * 15f);
            yield return null;
        }
        corre[i] = Vector3.zero; aplasta[i] = 0f;
    }

    /// <summary>Una idea a la vez: se callan una por una y los caminos se desvanecen.</summary>
    public void Calmar()
    {
        if (calmado || !isActiveAndEnabled) return;
        calmado = true;
        StopAllCoroutines();
        alarmita.mirada = null;
        for (int i = 0; i < voces.Length; i++) StartCoroutine(Guardar(i, 0.15f + 0.24f * (voces.Length - 1 - i)));
        StartCoroutine(DesvanecerCaminos(1.3f));
        StartCoroutine(Aliviar(0.3f + 0.24f * voces.Length));
        var e = niebla.emission; e.enabled = false;
    }

    IEnumerator Guardar(int i, float espera)
    {
        Vector3 c0 = corre[i]; float a0 = aplasta[i], t0 = tamano[i], h0 = habla[i];
        for (float x = 0f; x < espera; x += Time.deltaTime) { float q = 1f - Mathf.SmoothStep(0f, 1f, x / Mathf.Min(0.5f, espera)); corre[i] = c0 * q; aplasta[i] = a0 * q; habla[i] = h0 * q; yield return null; }
        corre[i] = Vector3.zero; aplasta[i] = habla[i] = 0f;
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.9f)
        {
            float q = 1f - Mathf.SmoothStep(0f, 1f, x);
            tamano[i] = t0 * Mathf.Clamp01(q * 1.3f - 0.3f);
            yield return null;
        }
        tamano[i] = 0f;
    }

    /// Todos a la vez, suavecito, sin moverse de su lugar.
    IEnumerator DesvanecerCaminos(float segundos)
    {
        for (float x = 0f; x < 1f; x += Time.deltaTime / segundos)
        {
            foreach (var c in caminos) c.visible = 1f - Mathf.SmoothStep(0f, 1f, x);
            yield return null;
        }
        foreach (var c in caminos) { c.visible = 0f; c.crecido = 0f; }
    }

    IEnumerator Aliviar(float espera) { yield return new WaitForSeconds(espera); alarmita.mareada = false; }

    void Update()
    {
        float t = Time.time;
        rapidez = Mathf.MoveTowards(rapidez, calmado ? 0f : 1f, Time.deltaTime / 4f);
        if (remolino != null) remolino.Rotate(0f, 0f, 360f / vueltaRemolino * rapidez * Time.deltaTime, Space.Self);
        Vector3 cuerpo = alarmita.transform.position + Vector3.up * alturaCuerpo;
        for (int i = 0; i < voces.Length; i++)
        {
            float k = tamano[i], a = aplasta[i], lado = lugar[i].x < transform.position.x ? -1f : 1f, h = habla[i];
            Vector3 cerca = new Vector3((cuerpo.x - lugar[i].x) * acerca, Mathf.Min(0f, alturaAlHablar - (lugar[i].y - transform.position.y)), 3f) * h;
            voces[i].position = lugar[i] + corre[i] + cerca + new Vector3(Mathf.Sin(t * 0.8f + i * 2.1f) * 0.25f, Mathf.Sin(t * 1.1f + i * 1.7f) * 0.3f, 0f);
            voces[i].localRotation = giro[i] * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 1.4f + i) * 3f + a * 8f * lado + Mathf.Sin(t * 16f) * 1.2f * h);
            voces[i].localScale = Vector3.Scale(escala[i], new Vector3(1f - 0.14f * a, 1f + 0.13f * a, 1f)) * Mathf.Max(0.0001f, k * (1f + agranda * h));
            voces[i].gameObject.SetActive(k > 0.002f);
        }
        dudasNivel = Mathf.MoveTowards(dudasNivel, empezo && !calmado && alarmita.mareada ? 1f : 0f, Time.deltaTime / 0.8f);
        for (int i = 0; i < dudas.Length; i++)
        {
            float q = (t / vueltaDudas + i / (float)dudas.Length) * 2f * Mathf.PI;
            dudas[i].position = centroDudas.position + new Vector3(Mathf.Cos(q) * radioDudas.x, Mathf.Sin(q * 2f + i) * 0.35f, Mathf.Sin(q) * radioDudas.y);
            dudas[i].localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 1.3f + i) * 18f, Mathf.Sin(t * 1.7f + i * 2f) * 12f);
            dudas[i].localScale = Vector3.one * Mathf.Max(0.0001f, tamanoDudas * Mathf.SmoothStep(0f, 1f, dudasNivel));
        }
    }
}
