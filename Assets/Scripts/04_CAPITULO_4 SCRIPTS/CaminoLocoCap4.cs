using UnityEngine;

/// <summary>
/// Capítulo 4 · Cuarto 2: un camino que se enrosca por el remolino: sube por la pared, cruza el techo y
/// queda de cabeza, sin llegar a ningún lado. «crecido» (0 a 1) lo dibuja desde el suelo hasta la punta.
/// </summary>
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CaminoLocoCap4 : MonoBehaviour
{
    public Color color = Color.white;
    [Tooltip("De dónde sale, en el suelo (medido desde el cuarto)")]
    public Vector3 salida = new Vector3(-6.8f, 0f, -25f);
    [Tooltip("Vueltas que da por el remolino; negativo = hacia el otro lado")]
    public float vueltas = 0.8f;
    [Tooltip("Altura del centro del remolino, radio al final y qué tan al fondo empieza y termina")]
    public float centro = 11f, radioFinal = 15f, fondoInicial = -31f, fondoFinal = -70f;
    public float ancho = 2.4f, grueso = 0.45f;
    [Tooltip("Se salta este primer pedacito (para que no asome al lado de otro camino)")]
    [Range(0f, 0.5f)] public float desde;
    [Tooltip("Termina aquí, para no dejar puntas sueltas")]
    [Range(0.5f, 1f)] public float hasta = 1f;
    [Range(0f, 1f)] public float crecido = 1f;
    [Tooltip("Para desvanecerlo entero, sin recogerlo")]
    [Range(0f, 1f)] public float visible = 1f;

    const int Pasos = 90, PorPaso = 24;
    Mesh malla;
    float pintado = -1f, visto = -1f;
    MaterialPropertyBlock mpb;

    void OnEnable() { Construir(); }
    void OnValidate() { if (malla != null) Construir(); }
    void OnDisable() { if (malla != null) { if (Application.isPlaying) Destroy(malla); else DestroyImmediate(malla); malla = null; } }
    void Update() { Mostrar(); }

    void Punto(float t, out Vector3 p, out Vector3 normal)
    {
        float a = -Mathf.PI / 2f + vueltas * 2f * Mathf.PI * Mathf.Pow(t, 1.15f), r = Mathf.Lerp(centro, radioFinal, t);
        Vector3 d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
        Vector3 giro = new Vector3(0f, centro, Mathf.Lerp(fondoInicial, fondoFinal, t)) + d * r;
        float k = Mathf.SmoothStep(0f, 1f, t / 0.2f);
        p = Vector3.Lerp(salida + (giro - salida) * t, giro, k);
        normal = Vector3.Slerp(Vector3.up, -d, k);
        p += normal * 0.12f;
    }

    void Construir()
    {
        if (malla == null) malla = new Mesh { name = "Camino", hideFlags = HideFlags.DontSave };
        var v = new Vector3[Pasos * PorPaso];
        var uv = new Vector2[v.Length];
        var tri = new int[Pasos * 36];
        Vector3 p0, n0, p1, n1; float largo = 0f;
        int q = 0, w = 0;
        var antes = new Vector3[4];
        for (int i = 0; i <= Pasos; i++)
        {
            float t = Mathf.Lerp(desde, hasta, i / (float)Pasos);
            Punto(t, out p0, out n0);
            Punto(t + 0.004f, out p1, out n1);
            Vector3 lado = Vector3.Cross(n0, p1 - p0).normalized * (ancho * 0.5f);
            var ahora = new[] { p0 - lado, p0 + lado, p0 + lado - n0 * grueso, p0 - lado - n0 * grueso };
            if (i > 0)
            {
                float paso = Vector3.Distance((antes[0] + antes[1]) * 0.5f, p0) / 4f;
                for (int c = 0; c < 4; c++)
                {
                    int e = (c + 1) % 4, b = q;
                    v[q++] = antes[c]; v[q++] = ahora[c]; v[q++] = ahora[e]; v[q++] = antes[e];
                    bool arriba = c == 0;
                    uv[b] = new Vector2(arriba ? 0f : 0.32f, largo); uv[b + 1] = new Vector2(arriba ? 0f : 0.32f, largo + paso);
                    uv[b + 2] = new Vector2(arriba ? 1f : 0.33f, largo + paso); uv[b + 3] = new Vector2(arriba ? 1f : 0.33f, largo);
                    tri[w++] = b; tri[w++] = b + 1; tri[w++] = b + 2; tri[w++] = b; tri[w++] = b + 2; tri[w++] = b + 3;
                }
                q += PorPaso - 16;
                largo += paso;
            }
            antes = ahora;
        }
        malla.Clear();
        malla.vertices = v; malla.uv = uv;
        System.Array.Resize(ref tri, w);
        malla.triangles = tri;
        malla.RecalculateNormals();
        malla.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = malla;
        pintado = visto = -1f;
        Mostrar();
    }

    void Mostrar()
    {
        if (malla == null) return;
        if (!Mathf.Approximately(visto, visible))
        {
            visto = visible;
            if (mpb == null) mpb = new MaterialPropertyBlock();
            mpb.SetColor("_BaseColor", color);
            mpb.SetFloat("_Nivel", visible);
            GetComponent<MeshRenderer>().SetPropertyBlock(mpb);
        }
        if (Mathf.Approximately(pintado, crecido)) return;
        pintado = crecido;
        int n = Mathf.RoundToInt(Pasos * crecido) * 24;
        GetComponent<MeshRenderer>().enabled = n > 0;
        var limites = malla.bounds;
        malla.SetSubMesh(0, new UnityEngine.Rendering.SubMeshDescriptor(0, n), UnityEngine.Rendering.MeshUpdateFlags.DontRecalculateBounds);
        malla.bounds = limites;
    }
}
