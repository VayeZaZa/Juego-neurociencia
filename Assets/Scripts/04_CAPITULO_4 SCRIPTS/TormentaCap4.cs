using UnityEngine;

/// <summary>
/// Capítulo 4 · La tormenta del primer cuarto: nubes que aparecen y se van suavecito, siempre repartidas por todo el cielo, el paraguas que se mece con el viento y relámpagos
/// lejanos, muy suaves (la luz sube y baja despacio, sin parpadeos) con su trueno después.
/// </summary>
public class TormentaCap4 : MonoBehaviour
{
    public Transform[] nubes;
    [Tooltip("Cuánto avanza cada nube alrededor de su lugar, y cuántos segundos dura antes de volver a aparecer")]
    public float recorridoNubes = 16f, vidaNubes = 30f;
    [Tooltip("La imagen del fondo: se aclara un poquito con el relámpago")]
    public Renderer fondo;
    public Transform paraguas;
    public float mecer = 5f;
    public Light relampago;
    public float fuerzaRelampago = 0.55f;
    [Tooltip("Cada cuántos segundos, más o menos")]
    public Vector2 cada = new Vector2(7f, 12f);
    public AudioClip trueno;
    [Range(0f, 1f)] public float volumen = 0.5f;
    [Tooltip("Cuando el viento se lo lleva, deja de mecerse aquí")]
    [System.NonSerialized] public bool suelto;

    Quaternion quieto;
    float falta, brillo = -1f;
    bool sono;
    Vector3[] lugares;
    Renderer[] pieles;
    Color colorNube, colorFondo;
    MaterialPropertyBlock mpb;
    float desde;
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        if (paraguas != null) quieto = paraguas.localRotation;
        mpb = new MaterialPropertyBlock();
        lugares = new Vector3[nubes.Length];
        pieles = new Renderer[nubes.Length];
        for (int i = 0; i < nubes.Length; i++) { lugares[i] = nubes[i].localPosition; pieles[i] = nubes[i].GetComponentInChildren<Renderer>(true); }
        colorNube = pieles[0].sharedMaterial.GetColor(BaseColor);
        if (fondo != null) colorFondo = fondo.sharedMaterial.GetColor(BaseColor);
    }

    void OnEnable() { desde = Time.time; falta = 2.6f; brillo = -1f; relampago.intensity = 0f; }

    void Update()
    {
        float t = Time.time, dt = Time.deltaTime;
        for (int i = 0; i < nubes.Length; i++)
        {
            // cada una va a su tiempo: las vecinas nunca se van juntas y el cielo no queda vacío
            float vida = Mathf.Repeat((t - desde) / vidaNubes + 0.2f + 0.618f * i * 0.97f, 1f);
            nubes[i].localPosition = lugares[i] + Vector3.right * (recorridoNubes * (0.5f - vida));
            float a = Mathf.SmoothStep(0f, 1f, Mathf.Min(vida, 1f - vida) / 0.13f) * Mathf.SmoothStep(0f, 1f, (t - desde - 0.3f * (i * 3 % nubes.Length)) / 1.8f);
            pieles[i].enabled = a > 0.004f;
            Pintar(pieles[i], new Color(colorNube.r, colorNube.g, colorNube.b, a));
        }
        if (fondo != null) Pintar(fondo, colorFondo * (1f + 0.5f * relampago.intensity));
        if (paraguas != null && !suelto)
            paraguas.localRotation = quieto * Quaternion.Euler(Mathf.Sin(t * 1.3f) * mecer * 0.6f, 0f, (Mathf.Sin(t * 2.1f) + 0.5f * Mathf.Sin(t * 3.7f)) * mecer * 0.6f);
        if (brillo < 0f)
        {
            if ((falta -= dt) <= 0f) { brillo = 0f; sono = false; }
            return;
        }
        brillo += dt / 1.3f;
        relampago.intensity = fuerzaRelampago * Mathf.Sin(Mathf.Clamp01(brillo) * Mathf.PI);
        if (!sono && brillo > 0.6f) { sono = true; CinematicaDescensoCap3.Sonido(trueno, volumen); }
        if (brillo >= 1f) { brillo = -1f; relampago.intensity = 0f; falta = Random.Range(cada.x, cada.y); }
    }

    void Pintar(Renderer r, Color c) { mpb.SetColor(BaseColor, c); r.SetPropertyBlock(mpb); }
}
