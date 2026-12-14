using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Capítulo 2 · Sala 1 «El tablero»: tablero de Adelson en 3D, low poly.
/// El script arma solo el tablero, el marco y el cilindro (también en el editor, sin dar Play).
/// La sombra del cilindro está PINTADA en los colores (shader sin luz «Cap2/ColorVertice»):
/// por eso la casilla A (oscura, al sol) y la B (clara, en la sombra) salen exactamente del mismo gris.
/// El filtro apaga todo lo demás y deja solo A y B: ahí se ve que son iguales.
/// </summary>
[ExecuteAlways]
public class TableroAdelson3D : MonoBehaviour
{
    [Header("Tablero")]
    [Range(4, 8)] public int casillas = 5;
    public float tamCasilla = 1f;
    [Tooltip("Divisiones por casilla: más = sombra más suave")]
    [Range(2, 10)] public int detalle = 6;
    public Color claro = new Color(0.86f, 0.86f, 0.86f);
    public Color oscuro = new Color(0.50f, 0.50f, 0.50f);
    public Color colorMarco = new Color(0.55f, 0.40f, 0.33f);
    public float grosorMarco = 0.35f;
    public float altoMarco = 0.3f;

    [Header("Casillas de la ilusión (columna, fila)")]
    [Tooltip("A: casilla OSCURA al sol")]
    public Vector2Int casillaA = new Vector2Int(1, 4);
    [Tooltip("B: casilla CLARA en la sombra")]
    public Vector2Int casillaB = new Vector2Int(2, 2);

    [Header("Cilindro y sombra")]
    public Vector2Int casillaCilindro = new Vector2Int(4, 3);
    public float radioCilindro = 0.42f;
    public float altoCilindro = 1.6f;
    [Range(8, 24)] public int ladosCilindro = 14;
    public Color colorCilindro = new Color(0.36f, 0.72f, 0.45f);
    [Tooltip("Hacia dónde cae la sombra (en casillas, desde el cilindro)")]
    public Vector2 largoSombra = new Vector2(-2.8f, -2.1f);
    public float anchoSombra = 1.25f;
    public float bordeSombra = 0.55f;

    [Header("Letras")]
    public Color colorLetras = new Color(0.12f, 0.16f, 0.32f);
    public float tamLetras = 6f;
    public TMP_FontAsset fuente;

    [Header("Filtro")]
    [Tooltip("Color al que pasa todo (menos A y B) cuando se aplica el filtro")]
    public Color colorFiltro = new Color(0.93f, 0.94f, 0.97f);

    Mesh malla;
    Color[] coloresBase;
    bool[] esAoB;
    Transform letraA, letraB;
    float filtroActual;

    const string NombreMalla = "Tablero (generado)";

    void OnEnable() { Construir(); }

    void OnValidate()
    {
#if UNITY_EDITOR
        // Reconstruir después de que el inspector termine de cambiar valores
        UnityEditor.EditorApplication.delayCall += () => { if (this != null) Construir(); };
#endif
    }

    [ContextMenu("Reconstruir tablero")]
    public void Construir()
    {
        var filtro = ObtenerHijo(NombreMalla);
        var mf = Asegurar<MeshFilter>(filtro.gameObject);
        var mr = Asegurar<MeshRenderer>(filtro.gameObject);
        if (mr.sharedMaterial == null || mr.sharedMaterial.shader.name != "Cap2/ColorVertice")
        {
            var sh = Shader.Find("Cap2/ColorVertice");
            if (sh != null) mr.sharedMaterial = new Material(sh) { name = "Tablero Adelson" };
        }
        mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mr.receiveShadows = false;

        if (malla == null) { malla = new Mesh { name = "Tablero Adelson" }; malla.hideFlags = HideFlags.DontSave; }
        malla.Clear();
        malla.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        var v = new List<Vector3>();
        var c = new List<Color>();
        var t = new List<int>();
        var marca = new List<bool>();

        float lado = casillas * tamCasilla;
        Vector3 origen = new Vector3(-lado / 2f, 0f, -lado / 2f);

        // 1. Casillas (cada una con sus propios vértices: bordes nítidos entre casillas)
        for (int i = 0; i < casillas; i++)
        for (int j = 0; j < casillas; j++)
        {
            bool esOscura = (i + j) % 2 == 1;
            bool esA = i == casillaA.x && j == casillaA.y;
            bool esB = i == casillaB.x && j == casillaB.y;
            Color baseCol = esOscura ? oscuro : claro;
            int inicio = v.Count;
            for (int a = 0; a <= detalle; a++)
            for (int b = 0; b <= detalle; b++)
            {
                float gx = i + a / (float)detalle;
                float gz = j + b / (float)detalle;
                v.Add(origen + new Vector3(gx * tamCasilla, 0f, gz * tamCasilla));
                float luz = esA ? 1f : esB ? FactorSombraTotal() : FactorLuz(new Vector2(gx, gz));
                Color col = baseCol * luz; col.a = 1f;
                c.Add(col);
                marca.Add(esA || esB);
            }
            for (int a = 0; a < detalle; a++)
            for (int b = 0; b < detalle; b++)
            {
                int p = inicio + a * (detalle + 1) + b;
                int q = p + detalle + 1;
                t.AddRange(new[] { p, p + 1, q, q, p + 1, q + 1 });
            }
        }

        // 2. Marco (caja alrededor, con sombreado falso para que se lea en 3D)
        float m = grosorMarco, h = altoMarco;
        AgregarCaja(v, c, t, marca, new Vector3(-lado / 2f - m, -h, -lado / 2f - m), new Vector3(lado / 2f + m, -0.002f, -lado / 2f), colorMarco);
        AgregarCaja(v, c, t, marca, new Vector3(-lado / 2f - m, -h, lado / 2f), new Vector3(lado / 2f + m, -0.002f, lado / 2f + m), colorMarco);
        AgregarCaja(v, c, t, marca, new Vector3(-lado / 2f - m, -h, -lado / 2f), new Vector3(-lado / 2f, -0.002f, lado / 2f), colorMarco);
        AgregarCaja(v, c, t, marca, new Vector3(lado / 2f, -h, -lado / 2f), new Vector3(lado / 2f + m, -0.002f, lado / 2f), colorMarco);
        AgregarCaja(v, c, t, marca, new Vector3(-lado / 2f, -h, -lado / 2f), new Vector3(lado / 2f, -0.01f, lado / 2f), colorMarco * 0.8f);

        // 3. Cilindro sobre su casilla
        Vector3 centroCil = origen + new Vector3((casillaCilindro.x + 0.5f) * tamCasilla, 0f, (casillaCilindro.y + 0.5f) * tamCasilla);
        AgregarCilindro(v, c, t, marca, centroCil, radioCilindro * tamCasilla, altoCilindro * tamCasilla, colorCilindro);

        malla.SetVertices(v);
        malla.SetColors(c);
        malla.SetTriangles(t, 0);
        malla.RecalculateNormals();
        malla.RecalculateBounds();
        mf.sharedMesh = malla;

        coloresBase = c.ToArray();
        esAoB = marca.ToArray();

        letraA = ColocarLetra("Letra A", "A", casillaA, origen);
        letraB = ColocarLetra("Letra B", "B", casillaB, origen);
        AplicarFiltro(filtroActual);
    }


    float FactorSombraTotal() => claro.r > 0f ? oscuro.r / claro.r : 0.6f;

    /// <summary>1 = al sol; FactorSombraTotal = sombra completa. Sombra = cápsula desde el cilindro, con borde suave.</summary>
    float FactorLuz(Vector2 g)
    {
        Vector2 p0 = new Vector2(casillaCilindro.x + 0.5f, casillaCilindro.y + 0.5f);
        Vector2 p1 = p0 + largoSombra;
        Vector2 d = p1 - p0;
        float k = Mathf.Clamp01(Vector2.Dot(g - p0, d) / d.sqrMagnitude);
        float dist = Vector2.Distance(g, p0 + d * k);
        float sol = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(anchoSombra * 0.5f, anchoSombra * 0.5f + bordeSombra, dist));
        return Mathf.Lerp(FactorSombraTotal(), 1f, sol);
    }

    static readonly Vector3 DireccionLuz = new Vector3(0.5f, 0.8f, 0.35f).normalized;

    static Color Sombrear(Color baseCol, Vector3 normal)
    {
        float l = 0.62f + 0.38f * Mathf.Clamp01(Vector3.Dot(normal, DireccionLuz));
        Color r = baseCol * l; r.a = 1f; return r;
    }

    static void AgregarCaja(List<Vector3> v, List<Color> c, List<int> t, List<bool> marca, Vector3 min, Vector3 max, Color col, bool fija = true)
    {
        Vector3[] n = { Vector3.up, Vector3.down, Vector3.forward, Vector3.back, Vector3.right, Vector3.left };
        foreach (var normal in n)
        {
            Vector3 u = Mathf.Abs(normal.y) > 0.5f ? Vector3.right : Vector3.up;
            Vector3 w = Vector3.Cross(normal, u);
            Vector3 centro = (min + max) / 2f;
            Vector3 ext = (max - min) / 2f;
            Vector3 cara = centro + Vector3.Scale(normal, ext);
            Vector3 eu = Vector3.Scale(u, ext), ew = Vector3.Scale(w, ext);
            int i = v.Count;
            v.Add(cara - eu - ew); v.Add(cara + eu - ew); v.Add(cara + eu + ew); v.Add(cara - eu + ew);
            Color s = Sombrear(col, normal);
            for (int k = 0; k < 4; k++) { c.Add(s); marca.Add(fija); }
            t.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
        }
    }

    void AgregarCilindro(List<Vector3> v, List<Color> c, List<int> t, List<bool> marca, Vector3 base0, float r, float alto, Color col)
    {
        int lados = ladosCilindro;
        for (int s = 0; s < lados; s++)
        {
            float a0 = s * Mathf.PI * 2f / lados, a1 = (s + 1) * Mathf.PI * 2f / lados;
            Vector3 d0 = new Vector3(Mathf.Cos(a0), 0, Mathf.Sin(a0)), d1 = new Vector3(Mathf.Cos(a1), 0, Mathf.Sin(a1));
            Vector3 normal = (d0 + d1).normalized;
            int i = v.Count;
            v.Add(base0 + d0 * r); v.Add(base0 + d1 * r); v.Add(base0 + d1 * r + Vector3.up * alto); v.Add(base0 + d0 * r + Vector3.up * alto);
            Color sc = Sombrear(col, normal);
            for (int k = 0; k < 4; k++) { c.Add(sc); marca.Add(false); }
            t.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 });
            // tapa
            int j = v.Count;
            v.Add(base0 + Vector3.up * alto); v.Add(base0 + d0 * r + Vector3.up * alto); v.Add(base0 + d1 * r + Vector3.up * alto);
            Color tc = Sombrear(col, Vector3.up);
            for (int k = 0; k < 3; k++) { c.Add(tc); marca.Add(false); }
            t.AddRange(new[] { j, j + 2, j + 1 });
        }
    }

    Transform ColocarLetra(string nombre, string texto, Vector2Int casilla, Vector3 origen)
    {
        var tr = ObtenerHijo(nombre);
        var tmp = Asegurar<TextMeshPro>(tr.gameObject);
        tr = tmp.transform;   // al agregar el texto, el Transform pasa a ser RectTransform
        tmp.text = texto;
        tmp.fontSize = tamLetras;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = colorLetras;
        if (fuente != null) tmp.font = fuente;
        tmp.rectTransform.sizeDelta = new Vector2(tamCasilla, tamCasilla);
        tr.localPosition = origen + new Vector3((casilla.x + 0.5f) * tamCasilla, 0.01f, (casilla.y + 0.5f) * tamCasilla);
        tr.localRotation = Quaternion.Euler(90f, 0f, 0f);   // acostada sobre la casilla
        return tr;
    }

    // (no usar "??" con componentes de Unity: un componente que falta no es null de verdad)
    static T Asegurar<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    Transform ObtenerHijo(string nombre)
    {
        var tr = transform.Find(nombre);
        if (tr == null) { tr = new GameObject(nombre).transform; tr.SetParent(transform, false); }
        return tr;
    }

    // ---------------------------------------------------------------- filtro

    /// <summary>0 = tablero normal; 1 = solo se ven A y B (todo lo demás pasa al color del filtro).</summary>
    public void AplicarFiltro(float k)
    {
        filtroActual = Mathf.Clamp01(k);
        if (malla == null || coloresBase == null) return;
        var cols = new Color[coloresBase.Length];
        for (int i = 0; i < cols.Length; i++)
            cols[i] = esAoB[i] ? coloresBase[i] : Color.Lerp(coloresBase[i], colorFiltro, filtroActual);
        malla.colors = cols;
    }

    /// <summary>Pone o quita el filtro con una transición suave.</summary>
    public IEnumerator Filtro(bool poner, float duracion)
    {
        float desde = filtroActual, hasta = poner ? 1f : 0f, x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            AplicarFiltro(Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / duracion)));
            yield return null;
        }
        AplicarFiltro(hasta);
    }

    /// <summary>Las letras A y B dan un saltito para que el jugador sepa dónde mirar.</summary>
    public IEnumerator SenalarLetras(int veces = 2)
    {
        for (int n = 0; n < veces; n++)
        {
            float x = 0f;
            while (x < 0.6f)
            {
                x += Time.deltaTime;
                float e = 1f + 0.35f * Mathf.Sin(Mathf.Clamp01(x / 0.6f) * Mathf.PI);
                if (letraA != null) letraA.localScale = Vector3.one * e;
                if (letraB != null) letraB.localScale = Vector3.one * e;
                yield return null;
            }
        }
        if (letraA != null) letraA.localScale = Vector3.one;
        if (letraB != null) letraB.localScale = Vector3.one;
    }

    /// <summary>Centro de una casilla en el mundo (para poner una manito o un halo).</summary>
    public Vector3 CentroCasilla(Vector2Int casilla)
    {
        float lado = casillas * tamCasilla;
        Vector3 local = new Vector3(-lado / 2f + (casilla.x + 0.5f) * tamCasilla, 0f, -lado / 2f + (casilla.y + 0.5f) * tamCasilla);
        return transform.TransformPoint(local);
    }
}
