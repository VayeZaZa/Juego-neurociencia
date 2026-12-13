using UnityEngine;

/// <summary>
/// Efectos de sonido del Capítulo 3, todos en un solo lugar para ajustarlos fácil.
/// Los scripts de los tramos llaman a SonidosCap3.Pop(), SonidosCap3.Chispa(), etc.
/// Si este objeto no está en la escena, simplemente no suena nada (no da error).
/// </summary>
public class SonidosCap3 : MonoBehaviour
{
    public static SonidosCap3 Instancia;

    [Header("Botones")]
    [Tooltip("Al pulsar Continuar, Recibir, Guardar...")]
    public AudioClip pop;
    [Tooltip("Al elegir una respuesta")]
    public AudioClip click;
    [Tooltip("Al confirmar o acertar")]
    public AudioClip campanita;

    [Header("Laboratorio")]
    [Tooltip("La piedrita (u otro estímulo) cae sobre el sensor")]
    public AudioClip soltar;
    [Tooltip("Se abre una puerta del laboratorio")]
    public AudioClip puerta;
    [Tooltip("La neurona dispara")]
    public AudioClip chispa;

    [Header("Compuerta y premio")]
    public AudioClip compuerta;
    public AudioClip premio;

    [Header("Transiciones")]
    [Tooltip("Suena suave cuando la pantalla se va a negro entre escenas")]
    public AudioClip whoosh;

    [Header("Volumen")]
    [Range(0f, 1f)] public float volumen = 0.8f;

    void Awake() { Instancia = this; }

    static void Tocar(AudioClip clip, float escala = 1f)
    {
        if (Instancia == null || clip == null) return;
        CinematicaDescensoCap3.Sonido(clip, Instancia.volumen * escala);
    }

    public static void Pop() { if (Instancia) Tocar(Instancia.pop, 0.8f); }
    public static void Click() { if (Instancia) Tocar(Instancia.click, 0.7f); }
    public static void Campanita() { if (Instancia) Tocar(Instancia.campanita); }
    public static void Soltar(float fuerza = 0.5f) { if (Instancia) Tocar(Instancia.soltar, Mathf.Lerp(0.5f, 1f, fuerza)); }
    public static void Puerta() { if (Instancia) Tocar(Instancia.puerta, 0.8f); }
    public static void Chispa() { if (Instancia) Tocar(Instancia.chispa); }
    public static void Compuerta() { if (Instancia) Tocar(Instancia.compuerta, 0.8f); }
    public static void Premio() { if (Instancia) Tocar(Instancia.premio); }
    public static void Whoosh() { if (Instancia) Tocar(Instancia.whoosh, 0.7f); }
}
