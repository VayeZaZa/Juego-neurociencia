using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hace viajar bolitas de luz ("pulsos") por los nervios de la red.
/// Cada nervio es un LineRenderer hijo de este objeto. Los pulsos se crean solos.
/// </summary>
public class PulsosRedNervios : MonoBehaviour
{
    [Tooltip("Modelo del pulso. Si está vacío se usa una esfera.")]
    public GameObject prefabPulso;
    public Material materialPulso;
    public int pulsosPorNervio = 2;
    public float tamanoPulso = 0.25f;
    [Tooltip("Metros por segundo")]
    public float velocidad = 2.5f;

    class Pulso { public Transform t; public LineRenderer linea; public float distancia; public float largo; }
    readonly List<Pulso> pulsos = new List<Pulso>();

    void Start()
    {
        foreach (var linea in GetComponentsInChildren<LineRenderer>())
        {
            float largo = Largo(linea);
            if (largo <= 0.01f) continue;
            for (int i = 0; i < pulsosPorNervio; i++)
            {
                GameObject g = prefabPulso != null ? Instantiate(prefabPulso, transform) : GameObject.CreatePrimitive(PrimitiveType.Sphere);
                g.name = "Pulso";
                g.transform.SetParent(transform, false);
                g.transform.localScale = Vector3.one * tamanoPulso;
                var col = g.GetComponent<Collider>();
                if (col != null) Destroy(col);
                if (prefabPulso == null && materialPulso != null) g.GetComponent<Renderer>().sharedMaterial = materialPulso;
                pulsos.Add(new Pulso { t = g.transform, linea = linea, largo = largo, distancia = largo * i / pulsosPorNervio + Random.Range(0f, 1f) });
            }
        }
    }

    void Update()
    {
        foreach (var p in pulsos)
        {
            p.distancia = (p.distancia + velocidad * Time.deltaTime) % p.largo;
            p.t.position = PuntoEn(p.linea, p.distancia);
        }
    }

    static float Largo(LineRenderer l)
    {
        float d = 0f;
        for (int i = 1; i < l.positionCount; i++) d += Vector3.Distance(Pos(l, i - 1), Pos(l, i));
        return d;
    }

    static Vector3 PuntoEn(LineRenderer l, float distancia)
    {
        for (int i = 1; i < l.positionCount; i++)
        {
            Vector3 a = Pos(l, i - 1), b = Pos(l, i);
            float tramo = Vector3.Distance(a, b);
            if (distancia <= tramo) return Vector3.Lerp(a, b, tramo > 0f ? distancia / tramo : 0f);
            distancia -= tramo;
        }
        return Pos(l, l.positionCount - 1);
    }

    static Vector3 Pos(LineRenderer l, int i)
    {
        Vector3 p = l.GetPosition(i);
        return l.useWorldSpace ? p : l.transform.TransformPoint(p);
    }
}
