using UnityEngine;

/// <summary>
/// Capítulo 4 · Sala 4: la terraza de la azotea con la consola de control. Todo sigue a «calma» (0 = alarma sonando,
/// 1 = tranquila): las lucecitas de la consola pasan de naranja (titilando en carrerita) a menta fijas, las agujas
/// tiemblan en «alto» y bajan a «medio», el faro late rápido y luego despacio, y el cielo nublado se despeja hasta el
/// atardecer tranquilo (las nubes grises se van a los lados y se encogen; el sol se pone cálido).
/// La sala sube «meta» después de cada ronda; «calma» la sigue despacito, sin saltos.
/// </summary>
public class TerrazaCap4 : MonoBehaviour
{
    [Range(0f, 1f)] public float meta;
    [Tooltip("Segundos que tarda en llegar de una calma a la otra")]
    public float segundosCambio = 3.5f;

    [Header("Consola")]
    public Renderer[] lucecitas;
    public Renderer faro;
    public Light luzFaro;
    public Transform[] agujas;
    [Tooltip("Ángulo de las agujas: alarma (alto) y tranquila (medio)")]
    public float agujaAlto = -60f, agujaMedio = 0f;
    public Color naranja = new Color(1f, 0.62f, 0.38f), menta = new Color(0.55f, 0.88f, 0.74f);

    [Header("Cielo")]
    public Renderer nublado;
    [Range(0f, 1f)] public float nubladoMax = 0.92f;
    public Transform[] nubes;
    public Light sol;
    public Color solNublado = new Color(0.78f, 0.78f, 0.88f), solTarde = new Color(1f, 0.87f, 0.74f);
    public float intensidadNublado = 0.75f, intensidadTarde = 1.05f;

    float calma;
    Vector3[] nubeLugar, nubeTam, nubeSalida;
    MaterialPropertyBlock bloque;
    Material materialNublado;

    void Awake()
    {
        bloque = new MaterialPropertyBlock();
        if (nubes != null)
        {
            nubeLugar = new Vector3[nubes.Length]; nubeTam = new Vector3[nubes.Length]; nubeSalida = new Vector3[nubes.Length];
            for (int i = 0; i < nubes.Length; i++)
            {
                nubeLugar[i] = nubes[i].position; nubeTam[i] = nubes[i].localScale;
                Vector3 lado = nubes[i].position - transform.position; lado.y = 0f;
                // se van hacia su lado (izquierda o derecha) y un poco hacia atrás
                nubeSalida[i] = new Vector3(Mathf.Sign(lado.x == 0f ? 1f : lado.x) * 90f, 6f, -40f);
            }
        }
        if (nublado != null) { materialNublado = nublado.material; }
        calma = meta;
        Aplicar(0f);
    }

    /// <summary>Pone la calma de golpe (para empezar o entrar directo a una parte).</summary>
    public void Poner(float c) { meta = calma = c; Aplicar(0f); }

    void Update()
    {
        calma = Mathf.MoveTowards(calma, meta, Time.deltaTime / Mathf.Max(0.1f, segundosCambio));
        Aplicar(Time.time);
    }

    void Aplicar(float t)
    {
        float k = Mathf.SmoothStep(0f, 1f, calma);
        Color c = Color.Lerp(naranja, menta, k);
        float nervios = 1f - k;

        // lucecitas: con alarma corren en carrerita y titilan; tranquilas quedan prendidas parejitas
        if (lucecitas != null)
            for (int i = 0; i < lucecitas.Length; i++)
            {
                if (lucecitas[i] == null) continue;
                float carrera = 0.5f + 0.5f * Mathf.Sin(t * 9f - i * 0.9f);
                float brillo = Mathf.Lerp(1f, 0.35f + 0.9f * carrera, nervios);
                Pintar(lucecitas[i], c, brillo * 1.6f);
            }

        // faro: late rápido con la alarma, despacito cuando está tranquila
        float latido = 0.5f + 0.5f * Mathf.Sin(t * Mathf.Lerp(1.4f, 8f, nervios));
        if (faro != null) Pintar(faro, c, Mathf.Lerp(0.8f, 1.6f, latido));
        if (luzFaro != null) { luzFaro.color = c; luzFaro.intensity = Mathf.Lerp(8f, 26f, latido) * Mathf.Lerp(0.7f, 1f, nervios); }

        // agujas: tiemblan en «alto» y bajan a «medio»
        if (agujas != null)
            for (int i = 0; i < agujas.Length; i++)
            {
                if (agujas[i] == null) continue;
                float tiembla = nervios * 7f * Mathf.Sin(t * (23f + i * 5f)) + nervios * 3f * Mathf.Sin(t * (37f + i * 3f));
                agujas[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(agujaAlto, agujaMedio, k) + tiembla);
            }

        // el cielo se despeja
        if (materialNublado != null)
        {
            Color n = materialNublado.GetColor("_BaseColor");
            n.a = nubladoMax * Mathf.Pow(nervios, 1.3f);
            materialNublado.SetColor("_BaseColor", n);
            nublado.enabled = n.a > 0.005f;
        }
        if (nubes != null && nubeLugar != null)
            for (int i = 0; i < nubes.Length; i++)
            {
                if (nubes[i] == null) continue;
                float sale = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(calma * 1.15f - (i % 3) * 0.05f));
                nubes[i].position = nubeLugar[i] + nubeSalida[i] * sale + Vector3.right * Mathf.Sin(t * 0.15f + i) * 1.5f;
                nubes[i].localScale = nubeTam[i] * Mathf.Lerp(1f, 0.25f, sale);
                nubes[i].gameObject.SetActive(sale < 0.98f);
            }
        if (sol != null)
        {
            sol.color = Color.Lerp(solNublado, solTarde, k);
            sol.intensity = Mathf.Lerp(intensidadNublado, intensidadTarde, k);
        }
    }

    void Pintar(Renderer r, Color c, float brillo)
    {
        r.GetPropertyBlock(bloque);
        bloque.SetColor("_BaseColor", c);
        bloque.SetColor("_EmissionColor", c * brillo);
        r.SetPropertyBlock(bloque);
    }

    void OnDestroy() { if (materialNublado != null) Destroy(materialNublado); }
}
