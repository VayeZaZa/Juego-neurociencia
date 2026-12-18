using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEditor;
using UnityEngine;

/// Retoca los personajes al importarlos (los FBX originales no se tocan): el pelo de MUJER y HOMBRE sigue a la cabeza
/// y no a los brazos, se ve también por dentro (sin huecos), y el bigote de GUIA puede moverse al hablar.
/// Los datos están en Modelos 3D/Personajes/ARREGLOS. Para volver atrás: borrar el .txt y reimportar el FBX.
public class ArregloPersonajes : AssetPostprocessor
{
    const string Carpeta = "Assets/Modelos 3D/Personajes/";

    public override uint GetVersion() => 3;

    /// Legible, para que el arreglo también funcione si se reimporta con el juego corriendo.
    void OnPreprocessModel()
    {
        string nombre = Path.GetFileNameWithoutExtension(assetPath);
        if (assetPath == Carpeta + nombre + "/" + nombre + ".fbx" && File.Exists(Carpeta + "ARREGLOS/" + nombre + "_arreglo.txt"))
            ((ModelImporter)assetImporter).isReadable = true;
    }

    void OnPostprocessModel(GameObject raiz)
    {
        string nombre = Path.GetFileNameWithoutExtension(assetPath);
        if (assetPath != Carpeta + nombre + "/" + nombre + ".fbx") return;
        string datos = Carpeta + "ARREGLOS/" + nombre + "_arreglo.txt";
        if (!File.Exists(datos)) return;
        context.DependsOnSourceAsset(datos);
        foreach (var r in raiz.GetComponentsInChildren<SkinnedMeshRenderer>(true)) Aplicar(r, File.ReadAllLines(datos), nombre);
    }

    static Vector3Int Clave(Vector3 v) => new Vector3Int(Mathf.RoundToInt(v.x * 2e6f), Mathf.RoundToInt(v.y * 2e6f), Mathf.RoundToInt(v.z * 2e6f));
    /// Busca el punto con una pizca de tolerancia (los datos vienen redondeados).
    static bool Buscar(Dictionary<Vector3Int, List<int>> donde, Vector3 p, out List<int> l)
    {
        var k = Clave(p);
        if (donde.TryGetValue(k, out l)) return true;
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                    if (donde.TryGetValue(k + new Vector3Int(x, y, z), out l)) return true;
        return false;
    }

    static float F(string s) => float.Parse(s, CultureInfo.InvariantCulture);
    static Vector3 V(string[] a, int i) => new Vector3(F(a[i]), F(a[i + 1]), F(a[i + 2]));

    void Aplicar(SkinnedMeshRenderer r, string[] lineas, string nombre)
    {
        var m = r.sharedMesh;
        var v = m.vertices;
        // varios vértices comparten el mismo punto (costuras del dibujo)
        var donde = new Dictionary<Vector3Int, List<int>>();
        for (int i = 0; i < v.Length; i++)
        {
            List<int> l;
            if (!donde.TryGetValue(Clave(v[i]), out l)) donde[Clave(v[i])] = l = new List<int>();
            l.Add(i);
        }
        var pesos = m.boneWeights;
        int[] hueso = null;
        var pelo = new HashSet<string>();
        var mueve = new Vector3[v.Length];
        int puestos = 0, perdidos = 0;
        foreach (var linea in lineas)
        {
            var a = linea.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
            if (a.Length == 0 || a[0][0] == '#') continue;
            if (a[0] == "HUESOS")
            {
                hueso = new int[a.Length - 1];
                for (int i = 1; i < a.Length; i++) hueso[i - 1] = System.Array.FindIndex(r.bones, b => b != null && b.name == a[i]);
            }
            else if (a[0] == "T")
            {
                List<int> p, q, s;
                if (Buscar(donde, V(a, 1), out p) && Buscar(donde, V(a, 4), out q) && Buscar(donde, V(a, 7), out s)) pelo.Add(p[0] + " " + q[0] + " " + s[0]);
                else perdidos++;
            }
            else
            {
                List<int> l;
                if (!Buscar(donde, V(a, 1), out l)) { perdidos++; continue; }
                foreach (int i in l)
                {
                    puestos++;
                    if (a[0] == "B") { mueve[i] = V(a, 4); continue; }
                    pesos[i] = new BoneWeight
                    {
                        boneIndex0 = hueso[int.Parse(a[4])], weight0 = F(a[5]), boneIndex1 = hueso[int.Parse(a[6])], weight1 = F(a[7]),
                        boneIndex2 = hueso[int.Parse(a[8])], weight2 = F(a[9]), boneIndex3 = hueso[int.Parse(a[10])], weight3 = F(a[11])
                    };
                }
            }
        }
        if (hueso != null) m.boneWeights = pesos;
        else m.AddBlendShapeFrame("Bigote", 100f, mueve, null, null);
        int dobles = 0;
        if (pelo.Count > 0)
        {
            var t = new List<int>(m.triangles);
            for (int i = 0, n = t.Count; i < n; i += 3)
                if (pelo.Contains(donde[Clave(v[t[i]])][0] + " " + donde[Clave(v[t[i + 1]])][0] + " " + donde[Clave(v[t[i + 2]])][0]))
                { t.Add(t[i]); t.Add(t[i + 2]); t.Add(t[i + 1]); dobles++; }
            m.triangles = t.ToArray();
        }
        if (perdidos > 0) context.LogImportWarning(nombre + ": " + perdidos + " puntos del arreglo no coinciden con el modelo");
        Debug.Log("Arreglo de " + nombre + ": " + puestos + " puntos, " + dobles + " caras de pelo por dentro, perdidos " + perdidos);
    }
}
