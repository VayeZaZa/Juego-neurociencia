using System.Collections;
using UnityEngine;

/// <summary>
/// Capítulo 4 · El gatito gigante. Camina, pestañea, mueve las orejas y la cola, maúlla y se acuesta feliz.
///   yield return gato.Caminar(desde, hasta, 9f);   yield return gato.Maullar();   yield return gato.Acostarse(1.6f);
/// </summary>
public class GatoCap4 : MonoBehaviour
{
    [Header("Piezas")]
    public Transform cuerpo;
    public Transform cabeza, boca;
    public Transform[] ojos, ojosFelices, orejas;
    [Tooltip("Primero las dos de adelante y después las dos de atrás")]
    public Transform[] patas;
    [Tooltip("La parte de abajo de cada pata, en el mismo orden (gira en la rodilla)")]
    public Transform[] rodillas;
    [Tooltip("La cola, de la base a la punta (cada una es hija de la anterior)")]
    public Transform[] cola;

    [Tooltip("Cuánto avanza en un ciclo completo de pasos (para que no patine)")]
    public float zancada = 5.6f;

    [Header("Sonido")]
    public AudioClip maullido;
    public AudioClip ronroneo;
    [Range(0f, 1f)] public float volumenMaullido = 0.45f, volumenRonroneo = 0.4f;

    float marcha, paso, echado, abreBoca, proximoPestaneo = 2f, pestaneo = -1f, tirona, proximoTiron = 3f;
    float faseRespira, faseCola;   // se suman poquito a poco: así cambiar el ritmo al echarse no lo hace temblar
    bool feliz;
    const float Muslo = 2.45f, Pantorrilla = 2.41f;
    static readonly Vector3 Centro = new Vector3(0f, 5f, 0f);   // por donde se inclina al echarse
    Vector3 cuerpoBase, cabezaBase, colaBase, ojoEscala, bocaEscala;
    Vector3[] pataBase;
    Quaternion[] orejaBase;

    void Awake()
    {
        cuerpoBase = cuerpo.localPosition; cabezaBase = cabeza.localPosition; colaBase = cola[0].localPosition;
        ojoEscala = ojos[0].localScale; bocaEscala = boca.localScale;
        pataBase = new Vector3[patas.Length];
        for (int i = 0; i < patas.Length; i++) pataBase[i] = patas[i].localPosition;
        orejaBase = new Quaternion[orejas.Length];
        for (int i = 0; i < orejas.Length; i++) orejaBase[i] = orejas[i].localRotation;
    }

    public IEnumerator Caminar(Vector3 desde, Vector3 hasta, float velocidad)
    {
        echado = 0f; feliz = false;
        transform.SetPositionAndRotation(desde, Quaternion.LookRotation(hasta - desde));
        gameObject.SetActive(true);
        float largo = Vector3.Distance(desde, hasta), avance = 0f, reloj = 0f;
        while (avance < largo - 0.02f)
        {
            reloj += Time.deltaTime;
            float vel = velocidad * Mathf.Clamp01(Mathf.Min(reloj / 0.6f + 0.15f, (largo - avance) / 6f + 0.1f));
            avance = Mathf.Min(largo, avance + vel * Time.deltaTime);
            paso = avance / zancada;
            marcha = Mathf.Clamp01(vel / (velocidad * 0.5f));
            transform.position = Vector3.Lerp(desde, hasta, avance / largo);
            yield return null;
        }
        for (float x = 0f; x < 0.3f; x += Time.deltaTime) { marcha = Mathf.MoveTowards(marcha, 0f, Time.deltaTime * 4f); yield return null; }
        marcha = 0f;
    }

    /// <summary>Gira en su sitio dando pasitos.</summary>
    public IEnumerator Girar(Vector3 hacia, float duracion)
    {
        Vector3 dir = hacia - transform.position; dir.y = 0f;
        Quaternion a = transform.rotation, b = Quaternion.LookRotation(dir);
        for (float x = 0f; x < duracion; x += Time.deltaTime)
        {
            float k = x / duracion;
            transform.rotation = Quaternion.Slerp(a, b, Mathf.SmoothStep(0f, 1f, k));
            paso += Time.deltaTime * 0.9f;
            marcha = 0.55f * Mathf.Sin(k * Mathf.PI);
            yield return null;
        }
        transform.rotation = b; marcha = 0f;
    }

    public IEnumerator Maullar()
    {
        CinematicaDescensoCap3.Sonido(maullido, volumenMaullido);
        float dur = maullido != null ? Mathf.Max(0.6f, maullido.length) : 0.8f;   // la boca dura lo mismo que el miau
        for (float x = 0f; x < dur; x += Time.deltaTime) { abreBoca = Mathf.Sin(Mathf.Sqrt(x / dur) * Mathf.PI); yield return null; }
        abreBoca = 0f;
    }

    public IEnumerator Acostarse(float duracion)
    {
        for (float x = 0f; x < duracion; x += Time.deltaTime) { echado = x / duracion; yield return null; }
        echado = 1f; feliz = true;
        CinematicaDescensoCap3.Sonido(ronroneo, volumenRonroneo);
    }

    void Update()
    {
        float t = Time.time, dt = Time.deltaTime;
        faseRespira += dt * Mathf.Lerp(2.2f, 1.5f, echado);
        faseCola += dt * Mathf.Lerp(2.4f, 1.6f, echado);
        // cuerpo: se mece al caminar, respira siempre y baja al acostarse
        float vaiven = Mathf.Sin(paso * Mathf.PI * 2f);
        float bote = (0.5f - 0.5f * Mathf.Cos(paso * Mathf.PI * 4f)) * 0.22f * marcha, respira = Mathf.Sin(faseRespira) * Mathf.Lerp(0.012f, 0.03f, echado);
        // se echa como un panecito: primero baja la colita, después el pecho, y las patas quedan debajo
        float bajaCola = 2.6f * Mathf.SmoothStep(0f, 1f, echado / 0.65f), bajaPecho = 2f * Mathf.SmoothStep(0f, 1f, (echado - 0.35f) / 0.65f);
        float bajo = (bajaCola + bajaPecho) * 0.5f;
        Quaternion inclina = Quaternion.Euler(-Mathf.Atan2(bajaCola - bajaPecho, 6.5f) * Mathf.Rad2Deg, 0f, 0f);
        cuerpo.localRotation = inclina * Quaternion.Euler(0f, vaiven * 2.5f * marcha, vaiven * 2f * marcha);
        cuerpo.localPosition = cuerpoBase + Centro + inclina * -Centro + Vector3.up * (bote - bajo);
        cuerpo.localScale = new Vector3(1f + 0.06f * echado + respira, 1f - 0.06f * echado + respira, 1f);

        for (int i = 0; i < patas.Length; i++)
        {
            bool atras = i >= 2;
            // como caminan los gatos: una pata a la vez (atrás, adelante del mismo lado, y luego el otro lado)
            float ciclo = Mathf.Repeat(paso + (i == 2 ? 0f : i == 0 ? 0.25f : i == 3 ? 0.5f : 0.75f), 1f);
            float angulo, rodilla = 0f;
            if (ciclo < 0.62f) angulo = Mathf.Lerp(20f, -20f, ciclo / 0.62f);      // apoyada: empuja parejo
            else
            {
                float u = (ciclo - 0.62f) / 0.38f;                                  // en el aire: dobla la rodilla y vuelve adelante
                angulo = Mathf.Lerp(-20f, 20f, Mathf.SmoothStep(0f, 1f, u));
                rodilla = Mathf.Sin(u * Mathf.PI) * 48f;
            }
            float lado = Mathf.Sign(pataBase[i].x);
            // al echarse, la cadera baja con el cuerpo y la pierna se recoge; la patica no se mueve del piso
            float cadera = (Centro + inclina * (pataBase[i] - Centro)).y - bajo;
            float recoge = Mathf.Clamp((cadera - Pantorrilla) / Muslo, 0.05f, 1f);
            patas[i].localPosition = new Vector3(pataBase[i].x - lado * 0.15f * echado, (echado > 0f ? Pantorrilla + Muslo * recoge : pataBase[i].y) + bote, pataBase[i].z);
            patas[i].localScale = new Vector3(1f, recoge, 1f);
            rodillas[i].localScale = new Vector3(1f, 1f / recoge, 1f);
            patas[i].localRotation = Quaternion.Euler(-angulo * marcha, 0f, 0f);
            rodillas[i].localRotation = Quaternion.Euler(rodilla * marcha, 0f, 0f);
        }

        // cabeza: mira hacia la cámara, con un ladeo tierno
        var D = DialogoCap2.I;
        float giro = 0f;
        if (D != null && D.camara != null)
        {
            Vector3 dir = D.camara.transform.position - cabeza.position; dir.y = 0f;
            giro = Mathf.Clamp(Vector3.SignedAngle(transform.forward, dir, Vector3.up), -70f, 70f) * Mathf.Lerp(1f, 0.55f, marcha);
        }
        cabeza.localPosition = Centro + inclina * (cabezaBase - Centro) + Vector3.up * (-bote * 0.5f + respira * 4f - bajo - 0.5f * echado);
        Quaternion meta = Quaternion.Euler(Mathf.Cos(paso * Mathf.PI * 4f) * 1.5f * marcha + 5f * echado - 10f * abreBoca, giro, Mathf.Sin(t * 0.9f) * 4f + 7f * echado);
        cabeza.localRotation = Quaternion.Slerp(cabeza.localRotation, meta, 1f - Mathf.Exp(-5f * dt));

        // ojos: pestañea; acostado quedan cerraditos de contento
        if (pestaneo < 0f && (proximoPestaneo -= dt) <= 0f) { pestaneo = 0f; proximoPestaneo = Random.Range(1.8f, 4.2f); }
        float cierre = 0f;
        if (pestaneo >= 0f) { pestaneo += dt / 0.24f; cierre = Mathf.Sin(Mathf.Clamp01(pestaneo) * Mathf.PI); if (pestaneo >= 1f) pestaneo = -1f; }
        if (feliz) cierre = 1f;
        float abierto = Mathf.Max(0.08f, 1f - cierre);
        foreach (var o in ojos) { o.gameObject.SetActive(!feliz); o.localScale = new Vector3(ojoEscala.x, ojoEscala.y * abierto, ojoEscala.z); }
        foreach (var o in ojosFelices) o.gameObject.SetActive(feliz);
        boca.gameObject.SetActive(abreBoca > 0.05f);
        boca.localScale = new Vector3(bocaEscala.x * (0.8f + 0.2f * abreBoca), bocaEscala.y * abreBoca, bocaEscala.z);

        // orejitas: un tironcito de vez en cuando
        if ((proximoTiron -= dt) <= 0f) { proximoTiron = Random.Range(2f, 5f); tirona = 1f; }
        tirona = Mathf.MoveTowards(tirona, 0f, dt * 2.5f);
        for (int i = 0; i < orejas.Length; i++)
            orejas[i].localRotation = orejaBase[i] * Quaternion.Euler(0f, 0f, Mathf.Sin(tirona * Mathf.PI * 3f) * 9f * tirona * (i == 0 ? 1f : -0.4f));

        // cola: onda que viaja de la base a la punta; acostado la acomoda a un lado
        cola[0].localPosition = Centro + inclina * (colaBase - Centro) + Vector3.down * (bajo + 1.1f * echado);
        for (int i = 0; i < cola.Length; i++)
        {
            float onda = Mathf.Sin(faseCola - i * 0.8f);
            Quaternion arriba = i == 0 ? Quaternion.Euler(-38f, 0f, onda * 8f) : Quaternion.Euler(8f, 0f, onda * 11f);
            Quaternion abajo = i == 0 ? Quaternion.Euler(-88f, 25f, 0f) : Quaternion.Euler(i == cola.Length - 1 ? -10f - onda * 8f : 0f, 0f, 30f + onda * 5f);
            cola[i].localRotation = Quaternion.Slerp(arriba, abajo, Mathf.SmoothStep(0f, 1f, echado));
        }
    }
}
