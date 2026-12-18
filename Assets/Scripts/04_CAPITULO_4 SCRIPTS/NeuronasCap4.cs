using UnityEngine;

/// <summary>
/// Capítulo 4 · Neuronas de la pared: una lucecita viaja de una neurona a la otra por el axón.
/// Van tranquilas; «agitar» = 1 las pone a mandar mensajes muy rápido (cuando la alarma suena fuerte).
/// </summary>
public class NeuronasCap4 : MonoBehaviour
{
    [Tooltip("Primero las de la neurona que manda, después las del axón en orden y al final las de la que recibe")]
    public Renderer[] luces;
    [Tooltip("Cuántas son de la primera neurona y cuántas del axón")]
    public int primeras = 10, axon = 6;
    public Color apagada = new Color(0.98f, 0.82f, 0.60f), encendida = new Color(1.5f, 1.25f, 0.75f), alerta = new Color(1.6f, 0.75f, 0.65f);
    public float segundos = 4f, segundosAlerta = 0.9f;

    /// <summary>0 = tranquilas, 1 = alborotadas.</summary>
    [System.NonSerialized] public float agitar;

    float reloj, nivel;
    Vector3[] escalas;
    MaterialPropertyBlock bloque;

    void Awake()
    {
        bloque = new MaterialPropertyBlock();
        escalas = new Vector3[luces.Length];
        for (int i = 0; i < luces.Length; i++) escalas[i] = luces[i].transform.localScale;
    }

    void Update()
    {
        nivel = Mathf.MoveTowards(nivel, agitar, Time.deltaTime * 2f);
        reloj = Mathf.Repeat(reloj + Time.deltaTime / Mathf.Lerp(segundos, segundosAlerta, nivel), 1f);
        for (int i = 0; i < luces.Length; i++)
        {
            // momento del viaje en que le toca a cada lucecita
            float turno = i < primeras ? 0.08f : i < primeras + axon ? 0.2f + 0.45f * (i - primeras) / Mathf.Max(1, axon - 1) : 0.78f;
            float d = Mathf.Abs(Mathf.DeltaAngle(reloj * 360f, turno * 360f)) / 360f;
            float k = Mathf.Exp(-d * d * 260f);
            bloque.SetColor("_BaseColor", Color.Lerp(apagada, Color.Lerp(encendida, alerta, nivel), k));
            luces[i].SetPropertyBlock(bloque);
            luces[i].transform.localScale = escalas[i] * (1f + 0.45f * k);
        }
    }
}
