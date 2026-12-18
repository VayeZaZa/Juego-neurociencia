using UnityEngine;

/// <summary>
/// Capítulo 4 · Sala 3: luz cálida alrededor de la puerta de la que está hablando el guía. Aparece en fade, respira
/// despacio (sin parpadeos) y se va cuando la puerta se abre.
/// </summary>
public class HaloPuertaCap4 : MonoBehaviour
{
    public Renderer aro;
    public Light luz;
    public Color color = new Color(1f, 0.88f, 0.62f);
    [Range(0f, 1f)] public float fuerza = 0.9f;
    public float fuerzaLuz = 45f;
    [Tooltip("Segundos que dura cada respiración")]
    public float ritmo = 2.6f;

    [System.NonSerialized] public bool prendido;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    MaterialPropertyBlock mpb;
    float nivel, desde;

    void Awake() { mpb = new MaterialPropertyBlock(); Pintar(0f); }

    void Update()
    {
        if (prendido && nivel <= 0f) desde = Time.time;
        float antes = nivel;
        nivel = Mathf.MoveTowards(nivel, prendido ? 1f : 0f, Time.deltaTime / 0.9f);
        if (nivel <= 0f && antes <= 0f) return;
        float respira = 0.8f - 0.2f * Mathf.Cos((Time.time - desde) / ritmo * 2f * Mathf.PI);
        Pintar(Mathf.SmoothStep(0f, 1f, nivel) * respira);
    }

    void Pintar(float k)
    {
        aro.enabled = luz.enabled = k > 0.003f;
        mpb.SetColor(BaseColor, new Color(color.r, color.g, color.b, k * fuerza));
        aro.SetPropertyBlock(mpb);
        luz.intensity = fuerzaLuz * k;
    }
}
