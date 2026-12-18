using UnityEngine;

/// <summary>
/// Capítulo 4 · Sala 3: luz blanca suave que llena toda la puerta de un cuarto ya completado. Crece desde el centro en
/// fade, tapa lo de adentro y se queda respirando despacito (sin parpadeos).
/// </summary>
public class LuzPuertaCap4 : MonoBehaviour
{
    [Tooltip("La lámina de luz con la forma de la puerta")]
    public Renderer lamina;
    [Tooltip("Resplandor alrededor del arco (el mismo del halo, en blanco)")]
    public HaloPuertaCap4 resplandor;
    public Light foco;
    public float fuerzaFoco = 38f, segundos = 0.8f, ritmo = 4.5f;

    public bool Llena => nivel >= 1f;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    MaterialPropertyBlock mpb;
    float nivel;
    bool prendida;

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
        lamina.enabled = foco.enabled = false;
    }

    public void Prender()
    {
        if (prendida) return;
        prendida = true;
        if (resplandor == null) return;
        resplandor.color = new Color(1f, 0.98f, 0.94f);
        resplandor.fuerza = 0.45f;
        resplandor.fuerzaLuz = 0f;
        resplandor.prendido = true;
    }

    void Update()
    {
        if (!prendida) return;
        nivel = Mathf.MoveTowards(nivel, 1f, Time.deltaTime / segundos);
        float k = Mathf.SmoothStep(0f, 1f, nivel), respira = 0.985f + 0.015f * Mathf.Sin(Time.time / ritmo * 2f * Mathf.PI);
        lamina.enabled = foco.enabled = true;
        mpb.SetColor(BaseColor, new Color(respira, respira, respira, k));
        lamina.SetPropertyBlock(mpb);
        foco.intensity = fuerzaFoco * k * respira;
    }
}
