using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance;

    /// <summary>Lo enciende la voz del guía mientras habla: la música baja un poquito.</summary>
    public static bool VozHablando;

    public AudioSource audioSource;

    [Header("Fade al cambiar de canción")]
    public float fadeOutDuration = 2f;
    public float fadeInDuration = 2f;

    [Header("Mientras habla el guía")]
    [Tooltip("Qué parte del volumen queda mientras el guía habla (1 = no baja nada).")]
    [Range(0.2f, 1f)] public float volumenConVoz = 0.6f;
    [Tooltip("Segundos que tarda en bajar.")]
    public float suavizadoVoz = 0.4f;
    [Tooltip("Segundos que sigue bajita después de que el guía termina (así no sube y baja entre frase y frase).")]
    public float esperaTrasVoz = 2f;
    [Tooltip("Segundos que tarda en volver a subir.")]
    public float subidaTrasVoz = 2f;

    private float volumenOriginal;
    private float volumen;            // volumen de la canción (fades); el real se multiplica por la bajada de voz
    private float factorVoz = 1f;
    private float ultimaVoz = -99f;
    private Coroutine transicionCoroutine;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        volumenOriginal = audioSource.volume;
        volumen = volumenOriginal;

        // El loop lo maneja Unity de forma nativa (sin cortes)
        audioSource.loop = true;
    }

    void Start()
    {
        volumen = volumenOriginal;
        audioSource.volume = volumen;
        audioSource.Play();
    }

    void Update()
    {
        if (VozHablando) ultimaVoz = Time.unscaledTime;
        bool bajita = Time.unscaledTime - ultimaVoz <= esperaTrasVoz;
        float objetivo = bajita ? volumenConVoz : 1f;
        float dura = bajita ? suavizadoVoz : subidaTrasVoz;
        float paso = dura > 0f ? Time.unscaledDeltaTime / dura : 1f;
        factorVoz = Mathf.MoveTowards(factorVoz, objetivo, paso * (1f - volumenConVoz));
        audioSource.volume = volumen * factorVoz;
    }

    IEnumerator Fade(float desde, float hasta, float duracion)
    {
        float t = 0;

        while (t < duracion)
        {
            t += Time.deltaTime;
            float progreso = Mathf.SmoothStep(0f, 1f, t / duracion);
            volumen = Mathf.Lerp(desde, hasta, progreso);
            yield return null;
        }

        volumen = hasta;
    }

    // ============================================
    // Detener música suavemente (fade out y stop)
    // ============================================
    public void DetenerMusica()
    {
        if (transicionCoroutine != null)
        {
            StopCoroutine(transicionCoroutine);
            transicionCoroutine = null;
        }

        transicionCoroutine = StartCoroutine(DetenerMusicaSuave());
    }

    private IEnumerator DetenerMusicaSuave()
    {
        yield return StartCoroutine(Fade(volumen, 0, fadeOutDuration));

        audioSource.Stop();
        audioSource.time = 0;
    }

    // ============================================
    // Cambiar a una nueva canción: baja la actual, luego sube la nueva
    // ============================================
    public void CambiarMusica(AudioClip nuevoClip)
    {
        if (nuevoClip == null) return;

        if (transicionCoroutine != null)
        {
            StopCoroutine(transicionCoroutine);
            transicionCoroutine = null;
        }

        transicionCoroutine = StartCoroutine(CambiarMusicaRoutine(nuevoClip));
    }

    private IEnumerator CambiarMusicaRoutine(AudioClip nuevoClip)
    {
        // Si ya está sonando esta misma canción, no hacer nada
        if (audioSource.clip == nuevoClip && audioSource.isPlaying)
            yield break;

        // 1. Bajar el volumen de lo que está sonando ahora
        yield return StartCoroutine(Fade(volumen, 0, fadeOutDuration));

        audioSource.Stop();
        audioSource.time = 0;

        // 2. Poner el nuevo clip y reproducir en loop nativo
        audioSource.clip = nuevoClip;
        audioSource.loop = true;
        volumen = 0;
        audioSource.Play();

        // 3. Subir el volumen despacio
        yield return StartCoroutine(Fade(0, volumenOriginal, fadeInDuration));
    }
}
