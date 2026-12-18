using UnityEngine;

/// <summary>
/// Capítulo 4 · Sala 3: neblina en el arco de una puerta abierta. Deja ver solo un poquito del cuarto desde el pasillo y
/// se abre en fade cuando la cámara la cruza.
/// </summary>
public class VeloPuertaCap4 : MonoBehaviour
{
    public Renderer lamina;
    public float segundos = 1.1f;
    [System.NonSerialized] public bool puesto;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    MaterialPropertyBlock mpb;
    Color color;
    float nivel, aparece = 1f;

    void Awake()
    {
        mpb = new MaterialPropertyBlock();
        color = lamina.sharedMaterial.GetColor(BaseColor);
        lamina.enabled = false;
    }

    /// <summary>Va apareciendo suavecito mientras la puerta se abre.</summary>
    public void Poner(float segundosEnSalir) { puesto = true; aparece = Mathf.Max(0.05f, segundosEnSalir); }

    void Update()
    {
        float meta = puesto ? 1f : 0f;
        if (nivel == meta) return;
        nivel = Mathf.MoveTowards(nivel, meta, Time.deltaTime / (puesto ? aparece : segundos));
        Pintar();
    }

    void Pintar()
    {
        lamina.enabled = nivel > 0f;
        mpb.SetColor(BaseColor, new Color(color.r, color.g, color.b, color.a * Mathf.SmoothStep(0f, 1f, nivel)));
        lamina.SetPropertyBlock(mpb);
    }
}
