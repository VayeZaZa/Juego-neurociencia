using System.Collections;
using UnityEngine;

/// <summary>
/// Capítulo 4 · La casa por fuera: tiembla, parpadea, mira y abre la puerta.
/// «temblor» 1 = muy asustada, 0 = quieta. No cambia nada fuera de Play.
/// </summary>
public class CasaVivaCap4 : MonoBehaviour
{
    [Range(0f, 1f)] public float temblor = 1f;
    [Tooltip("Pisos que se mecen (de abajo hacia arriba)")]
    public Transform[] pisos;
    [Tooltip("Grados que se mece cada piso con temblor 1")]
    public float gradosTemblor = 0.5f;

    [Header("Desorden (1 = torcida al llegar, 0 = derechita al final)")]
    [Range(0f, 1f)] public float desorden = 1f;
    [Tooltip("Cuánto se corre y se tuerce cada piso, en el mismo orden de «pisos»")]
    public Vector3[] corrimiento;
    public float[] torcedura;

    public Transform[] ojos;
    public Transform[] pupilas;
    /// <summary>Mientras otro maneja los párpados (por ejemplo, cuando cierra los ojitos para calmarse) no pestañea sola.</summary>
    [System.NonSerialized] public bool sinPestanear;
    [Header("Párpados")]
    public Material materialParpado, materialPestana;
    [Tooltip("Radio del ojo y cuánto sobresale el párpado")]
    public float radioOjo = 5.75f, frenteParpado = 1.95f;
    [Tooltip("Segundos que tarda un pestañeo")]
    public float duracionPestaneo = 0.55f;
    [Tooltip("Segundos entre pestañeos (mínimo y máximo)")]
    public Vector2 cadaCuanto = new Vector2(2.2f, 4.2f);

    [Tooltip("Ondas de sonido, de adentro hacia afuera")]
    public Transform[] ondas;
    [Tooltip("Hojas de la puerta (pivote en la bisagra)")]
    public Transform puertaA, puertaB;
    [Tooltip("Casi 180: quedan recostadas contra la fachada")]
    public float anguloAbierta = 182f;

    Quaternion[] giros;
    Vector3[] pupilaBase, ondaBase;
    Vector3[] lugares;
    float proximoParpadeo = 1.5f;
    const int Cortes = 24;
    Mesh mallaParpado;
    Vector3[] vertices;
    GameObject[] parpados;

    void Awake()
    {
        giros = new Quaternion[pisos.Length];
        lugares = new Vector3[pisos.Length];
        for (int i = 0; i < pisos.Length; i++) { giros[i] = pisos[i].localRotation; lugares[i] = pisos[i].localPosition; }
        pupilaBase = new Vector3[pupilas.Length];
        for (int i = 0; i < pupilas.Length; i++) pupilaBase[i] = pupilas[i].localPosition;
        ondaBase = new Vector3[ondas.Length];
        for (int i = 0; i < ondas.Length; i++) ondaBase[i] = ondas[i].localScale;
        CrearParpados();
    }

    void OnDestroy() { if (mallaParpado != null) Destroy(mallaParpado); }

    /// Un párpado que baja dentro del círculo del ojo, con su rayita de pestañas. Los dos ojos comparten la malla.
    void CrearParpados()
    {
        int n = Cortes + 1;
        vertices = new Vector3[n * 4];      // arriba y borde del párpado; arriba y abajo de la rayita
        var normales = new Vector3[n * 4];
        for (int i = 0; i < normales.Length; i++) normales[i] = Vector3.forward;
        var piel = new int[Cortes * 6];
        var raya = new int[Cortes * 6];
        for (int i = 0; i < Cortes; i++)
        {
            Cuadro(piel, i * 6, i, i + 1, n + i + 1, n + i);
            Cuadro(raya, i * 6, 2 * n + i, 2 * n + i + 1, 3 * n + i + 1, 3 * n + i);
        }
        mallaParpado = new Mesh { name = "Parpado" };
        mallaParpado.MarkDynamic();
        mallaParpado.vertices = vertices;
        mallaParpado.normals = normales;
        mallaParpado.subMeshCount = 2;
        mallaParpado.SetTriangles(piel, 0);
        mallaParpado.SetTriangles(raya, 1);
        mallaParpado.bounds = new Bounds(Vector3.zero, Vector3.one * radioOjo * 3f);
        parpados = new GameObject[ojos.Length];
        for (int i = 0; i < ojos.Length; i++)
        {
            var go = new GameObject("Parpado", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(ojos[i], false);
            go.GetComponent<MeshFilter>().sharedMesh = mallaParpado;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterials = new[] { materialParpado, materialPestana };
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.SetActive(false);
            parpados[i] = go;
        }
    }

    // las dos caras, para que se vea sin importar el lado
    static void Cuadro(int[] t, int k, int a, int b, int c, int d)
    {
        t[k] = a; t[k + 1] = b; t[k + 2] = c; t[k + 3] = a; t[k + 4] = c; t[k + 5] = d;
    }

    /// <summary>0 = ojos abiertos, 1 = cerrados.</summary>
    public void CerrarOjos(float cierre)
    {
        foreach (var p in parpados) p.SetActive(cierre > 0.01f);
        int n = Cortes + 1;
        float baja = Mathf.Lerp(radioOjo * 1.25f, -radioOjo * 0.72f, cierre);
        for (int i = 0; i < n; i++)
        {
            float x = Mathf.Lerp(radioOjo, -radioOjo, i / (float)Cortes);
            float alto = Mathf.Sqrt(Mathf.Max(0f, radioOjo * radioOjo - x * x));
            float u = x / radioOjo;
            // el borde es curvo: abierto hacia arriba, cerrado como una sonrisita
            float borde = Mathf.Clamp(baja + u * u * Mathf.Lerp(-2.2f, 2.6f, cierre), -alto, alto);
            vertices[i] = new Vector3(x, alto, frenteParpado);
            vertices[n + i] = new Vector3(x, borde, frenteParpado);
            float grosor = 0.55f * Mathf.Clamp01((alto - borde) * 2f);
            vertices[2 * n + i] = new Vector3(x, borde + grosor * 0.5f, frenteParpado + 0.06f);
            vertices[3 * n + i] = new Vector3(x, borde - grosor * 0.5f, frenteParpado + 0.06f);
        }
        mallaParpado.vertices = vertices;
    }

    void Update()
    {
        float t = Time.time;
        for (int i = 0; i < pisos.Length; i++)
        {
            float z = Mathf.Sin(t * 13f + i * 1.7f) * 0.6f + Mathf.Sin(t * 19f + i) * 0.4f;
            float torcido = i < torcedura.Length ? torcedura[i] * desorden : 0f;
            pisos[i].localRotation = giros[i] * Quaternion.Euler(0f, 0f, torcido + z * gradosTemblor * temblor);
            if (i < corrimiento.Length) pisos[i].localPosition = lugares[i] + corrimiento[i] * desorden;
        }
        // los ojos buscan de un lado a otro, despacio
        var mira = new Vector3(Mathf.Sin(t * 0.7f) * 1.3f, Mathf.Sin(t * 0.43f) * 0.4f, 0f);
        for (int i = 0; i < pupilas.Length; i++) pupilas[i].localPosition = pupilaBase[i] + mira;
        // ondas: salen de adentro hacia afuera y se van, sin parpadeos
        for (int i = 0; i < ondas.Length; i++)
        {
            float fase = Mathf.Repeat(t / 1.8f - (i % 3) * 0.2f, 1f);
            ondas[i].localScale = ondaBase[i] * (temblor * Mathf.Sqrt(Mathf.Max(0f, Mathf.Sin(fase * Mathf.PI))) + 0.0001f);
        }
        if (t > proximoParpadeo && !sinPestanear)
        {
            proximoParpadeo = t + duracionPestaneo * 2f + Random.Range(cadaCuanto.x, cadaCuanto.y);
            StartCoroutine(Pestanear(Random.value < 0.3f ? 2 : 1));
        }
    }

    /// Los párpados bajan rápido, descansan un instante y suben más despacio. A veces pestañea dos veces.
    IEnumerator Pestanear(int veces)
    {
        for (int v = 0; v < veces; v++)
        {
            float x = 0f;
            while (x < 1f)
            {
                x += Time.deltaTime / Mathf.Max(0.1f, duracionPestaneo);
                CerrarOjos(x < 0.35f ? Mathf.SmoothStep(0f, 1f, x / 0.35f) : x < 0.5f ? 1f : 1f - Mathf.SmoothStep(0f, 1f, (x - 0.5f) / 0.5f));
                yield return null;
            }
        }
        CerrarOjos(0f);
    }

    public IEnumerator AbrirPuerta(float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float a = Mathf.SmoothStep(0f, anguloAbierta, x / duracion);
            // cada hoja se abre hacia afuera (+Z) desde su bisagra
            if (puertaA != null) puertaA.localRotation = Quaternion.Euler(0f, a, 0f);
            if (puertaB != null) puertaB.localRotation = Quaternion.Euler(0f, -a, 0f);
            yield return null;
        }
    }
}
