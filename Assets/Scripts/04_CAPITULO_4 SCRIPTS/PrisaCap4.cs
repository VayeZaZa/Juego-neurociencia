using System.Collections;
using UnityEngine;

/// <summary>
/// Capítulo 4 · Cuarto 3 «Familia y trabajo»: relojes a toda carrera y tareas que le siguen cayendo encima. La alarmita
/// corre de un lado al otro con una torre de papeles en la cabeza. Calmar(): las tareas se guardan, los papeles quedan
/// ordenados en el suelo, los relojes vuelven a su ritmo y ella por fin descansa.
///   Empezar() cuando la cámara entra al cuarto.
/// </summary>
public class PrisaCap4 : MonoBehaviour
{
    public AlarmitaCap4 alarmita;
    public Transform puntoAlarmita;
    [Tooltip("Cuánto corre hacia cada lado, y segundos de ida y vuelta")]
    public float recorrido = 2.6f, idaYVuelta = 3.2f;

    [Header("Relojes, engranajes y rayos del fondo")]
    public Transform[] relojes;
    public Transform[] agujasLargas, agujasCortas;
    public Transform[] engranajes;
    public Transform rayos;
    [Tooltip("Segundos que tarda la aguja larga en dar la vuelta cuando hay prisa")]
    public float vueltaConPrisa = 2.4f;

    [Header("Tareas")]
    [Tooltip("Tarjetas con su palabra: en la escena se colocan donde esperan")]
    public Transform[] tarjetas;
    public float cadaTarea = 0.95f;

    [Header("Torre de papeles")]
    public Transform[] papeles;
    [Tooltip("Altura de la cabeza de la alarmita y grueso de cada papel")]
    public float alturaCabeza = 6.9f, grueso = 0.27f;
    public int papelesAlEntrar = 3;
    [Tooltip("Dónde quedan ordenados al final (dos montoncitos)")]
    public Transform[] montones;

    [Header("Sonido")]
    public AudioSource tictac;
    public AudioClip sonidoPapel;
    [Range(0f, 1f)] public float volumen = 0.4f;

    Vector3[] lugar, escala, corre;
    Quaternion[] giro;
    float[] tamano, hoja, ordenado, angulo;
    bool listo, empezo, calmado;
    float prisa = 1f, trote, ladeo, golpe, antesX;

    void Awake()
    {
        int n = tarjetas.Length;
        lugar = new Vector3[n]; escala = new Vector3[n]; corre = new Vector3[n]; giro = new Quaternion[n]; tamano = new float[n];
        for (int i = 0; i < n; i++) { lugar[i] = tarjetas[i].position; escala[i] = tarjetas[i].localScale; giro[i] = tarjetas[i].localRotation; }
        hoja = new float[papeles.Length]; ordenado = new float[papeles.Length];
        angulo = new float[relojes.Length];
        for (int i = 0; i < angulo.Length; i++) angulo[i] = 97f * i + 40f;
        listo = true;
    }

    void OnEnable()
    {
        if (!listo) return;
        empezo = calmado = false; prisa = 1f; trote = ladeo = golpe = 0f;
        for (int i = 0; i < tarjetas.Length; i++) { tamano[i] = 0f; corre[i] = Vector3.zero; }
        for (int i = 0; i < papeles.Length; i++) { hoja[i] = i < papelesAlEntrar ? 1f : 0f; ordenado[i] = 0f; }
        if (tictac != null) tictac.pitch = 1f;
        antesX = puntoAlarmita.position.x;
        LateUpdate();
    }

    void OnDisable() { if (listo) alarmita.trote = 0f; }

    /// <summary>Empiezan a caerle tareas.</summary>
    public void Empezar()
    {
        if (empezo || !isActiveAndEnabled) return;
        empezo = true;
        StartCoroutine(Tareas());
    }

    IEnumerator Tareas()
    {
        int n = tarjetas.Length, puestos = papelesAlEntrar;
        for (int i = 0; i < n; i++)
        {
            StartCoroutine(Aparecer(i));
            StartCoroutine(Caer(i, 0.75f, puestos));
            puestos += 2;
            yield return new WaitForSeconds(cadaTarea);
        }
        yield return new WaitForSeconds(0.6f);
        for (int i = 0; ; i = (i + 1) % n)
        {
            StartCoroutine(Caer(i, 0f, papeles.Length));
            yield return new WaitForSeconds(cadaTarea);
        }
    }

    IEnumerator Aparecer(int i)
    {
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.4f) { float k = x - 1f; tamano[i] = 1f + 2.6f * k * k * k + 1.6f * k * k; yield return null; }
        tamano[i] = 1f;
    }

    /// La tarjeta se deja leer, salta a la torre, deja sus papeles (¡flop!) y vuelve a esperar.
    IEnumerator Caer(int i, float leer, int desde)
    {
        yield return new WaitForSeconds(leer);
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.5f)
        {
            corre[i] = (Cima() - lugar[i]) * (x * x) + Vector3.up * (0.5f * Mathf.Sin(x * Mathf.PI));
            tamano[i] = Mathf.Lerp(1f, 0.35f, x * x);
            yield return null;
        }
        CinematicaDescensoCap3.Sonido(sonidoPapel, volumen);
        golpe = 1f;
        for (int k = desde; k < Mathf.Min(desde + 2, papeles.Length); k++) hoja[k] = 1f;
        tamano[i] = 0f; corre[i] = Vector3.zero;
        yield return new WaitForSeconds(0.35f);
        yield return Aparecer(i);
    }

    /// Cuántos papeles tiene encima.
    int Puestos()
    {
        int n = 0;
        for (int i = 0; i < hoja.Length; i++) if (hoja[i] > 0f) n++;
        return n;
    }

    Vector3 Cima()
    {
        return alarmita.transform.position + Vector3.up * (alturaCabeza + Puestos() * grueso + 0.8f);
    }

    /// <summary>Un respiro: todo se ordena, baja el ritmo y ella descansa.</summary>
    public void Calmar()
    {
        if (calmado || !isActiveAndEnabled) return;
        calmado = true;
        StopAllCoroutines();
        for (int i = 0; i < tarjetas.Length; i++) StartCoroutine(Guardar(i, 0.12f * i));
        for (int i = 0; i < papeles.Length; i++) if (hoja[i] > 0f) StartCoroutine(Ordenar(i, 0.25f + 0.16f * (Puestos() - 1 - i)));
        StartCoroutine(Descansar(0.9f + 0.16f * papeles.Length));
    }

    IEnumerator Guardar(int i, float espera)
    {
        yield return new WaitForSeconds(espera);
        float t0 = tamano[i]; Vector3 c0 = corre[i];
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.6f) { float q = 1f - Mathf.SmoothStep(0f, 1f, x); tamano[i] = t0 * q; corre[i] = c0 * q; yield return null; }
        tamano[i] = 0f;
    }

    IEnumerator Ordenar(int i, float espera)
    {
        yield return new WaitForSeconds(espera);
        for (float x = 0f; x < 1f; x += Time.deltaTime / 1f) { ordenado[i] = x; yield return null; }
        ordenado[i] = 1f;
    }

    IEnumerator Descansar(float espera) { yield return new WaitForSeconds(espera); alarmita.Animar(AlarmitaCap4.Animo.Tranquila); }

    void LateUpdate()
    {
        float t = Time.time, dt = Time.deltaTime;
        prisa = Mathf.MoveTowards(prisa, calmado ? 0f : 1f, dt / 1.8f);
        float ritmo = prisa * prisa;
        if (tictac != null) tictac.pitch = Mathf.Lerp(0.5f, 1f, prisa);
        for (int i = 0; i < relojes.Length; i++)
        {
            // con prisa giran como locos; en calma avanzan un pasito por segundo
            angulo[i] += dt * Mathf.Lerp(6f, 360f / vueltaConPrisa * (1f + 0.13f * (i % 3)), ritmo);
            agujasLargas[i].localRotation = Quaternion.Euler(0f, 0f, angulo[i]);
            agujasCortas[i].localRotation = Quaternion.Euler(0f, 0f, angulo[i] / 12f + 70f * i);
            if (i > 0) relojes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 11f + i * 1.9f) * 4f * ritmo);
        }
        for (int i = 0; i < engranajes.Length; i++) engranajes[i].Rotate(0f, 0f, (i % 2 == 0 ? 1f : -1f) * Mathf.Lerp(3f, 40f, ritmo) * dt, Space.Self);
        if (rayos != null) rayos.Rotate(0f, 0f, Mathf.Lerp(0.6f, 5f, ritmo) * dt, Space.Self);
        Alarmita(t, dt);
        for (int i = 0; i < tarjetas.Length; i++)
        {
            float k = tamano[i];
            tarjetas[i].position = lugar[i] + corre[i] + new Vector3(Mathf.Sin(t * 1.3f + i * 2.1f) * 0.2f, Mathf.Sin(t * 1.7f + i * 1.7f) * 0.3f, 0f);
            tarjetas[i].localRotation = giro[i] * Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2.3f + i) * 4f + corre[i].magnitude * 3f * (lugar[i].x < transform.position.x ? 1f : -1f));
            tarjetas[i].localScale = escala[i] * Mathf.Max(0.0001f, k);
            tarjetas[i].gameObject.SetActive(k > 0.002f);
        }
        Torre(t, dt);
    }

    void Alarmita(float t, float dt)
    {
        if (!empezo) return;
        trote = Mathf.MoveTowards(trote, calmado ? 0f : 1f, dt / 0.9f);
        alarmita.trote = trote;
        if (calmado && trote <= 0f) return;   // ya está quieta: desde aquí la mueve la sala
        float w = t * 2f * Mathf.PI / idaYVuelta;
        Vector3 p = puntoAlarmita.position;
        Vector3 q = p + new Vector3(Mathf.Sin(w) * recorrido, alarmita.Brinco * 0.55f, 0f) * trote;
        alarmita.transform.position = Vector3.Lerp(alarmita.transform.position, q, 1f - Mathf.Exp(-9f * dt));
        Quaternion mira = puntoAlarmita.rotation * Quaternion.Euler(0f, Mathf.Cos(w) * 42f * trote, 0f);
        alarmita.transform.rotation = Quaternion.Slerp(alarmita.transform.rotation, mira, 1f - Mathf.Exp(-8f * dt));
    }

    /// La torre se bambolea, se queda atrás cuando ella cambia de lado y brinca cuando cae otro papel.
    void Torre(float t, float dt)
    {
        Vector3 cabeza = alarmita.transform.position + Vector3.up * alturaCabeza;
        float v = dt > 0f ? (cabeza.x - antesX) / dt : 0f;
        antesX = cabeza.x;
        ladeo = Mathf.Lerp(ladeo, Mathf.Clamp(-v * 0.16f, -1f, 1f), 1f - Mathf.Exp(-5f * dt));
        golpe = Mathf.MoveTowards(golpe, 0f, dt / 0.35f);
        int n = papeles.Length, puestos = Puestos();
        for (int i = 0; i < n; i++)
        {
            float f = i / (float)(n - 1), curva = f * f;
            Vector3 arriba = cabeza + new Vector3((ladeo * 1.5f + Mathf.Sin(t * 5.3f) * 0.28f * trote) * curva, i * grueso * (1f - 0.18f * Mathf.Sin(golpe * Mathf.PI)), 0f);
            Quaternion ra = Quaternion.Euler(0f, Mathf.Sin(i * 2.4f) * 16f, -(ladeo * 14f + Mathf.Sin(t * 5.3f) * 3f * trote) * f);
            // el de arriba sale primero y queda de primeras en el suelo; los demás se van acomodando encima
            int orden = Mathf.Max(0, puestos - 1 - i);
            Transform m = montones[orden % montones.Length];
            Vector3 abajo = m.position + Vector3.up * (orden / montones.Length * grueso);
            // primero se va de lado, ya derechito, y después baja
            float k = ordenado[i], lado = Mathf.SmoothStep(0f, 1f, k / 0.55f), baja = Mathf.SmoothStep(0f, 1f, (k - 0.35f) / 0.65f);
            Vector3 p = Vector3.Lerp(arriba, abajo, lado);
            p.y = Mathf.Lerp(arriba.y, abajo.y, baja) + 1.1f * Mathf.Sin(Mathf.Clamp01(k / 0.7f) * Mathf.PI);
            papeles[i].position = p;
            papeles[i].rotation = Quaternion.Slerp(ra, m.rotation, lado);
            papeles[i].gameObject.SetActive(hoja[i] > 0f);
        }
    }
}
