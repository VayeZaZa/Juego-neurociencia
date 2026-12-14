using System.Collections;
using Nucleo;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Capítulo 2 · Prólogo «El palacio perceptivo».
/// 1. Portada del capítulo (pantalla completa) y fundido al palacio.
/// 2. El guía saluda y presenta el palacio.
/// 3. Pregunta de creencia (idea con la que llega el jugador, según el Excel).
/// 4. Pregunta de catastrofismo: si es alto, la Sala 1 agrega un momento de validación antes de la ilusión.
/// Al terminar llama a alTerminar (Sala 1).
/// </summary>
public class Cap2Prologo : MonoBehaviour
{
    [Header("Sonido")]
    public AudioClip musica;

    [Header("Escena")]
    [Tooltip("Plano general de la conversación en el palacio")]
    public Transform puntoCamara;
    [Tooltip("Plano cuando el guía pregunta (detrás del jugador). Vacío = se calcula solo")]
    public Transform puntoCamaraPregunta;
    [Tooltip("Donde terminan de caminar (jugador a la izquierda, guía a la derecha)")]
    public Transform puntoPersonajes;
    public Vector3 separacionPersonajes = new Vector3(1.6f, 0f, 0f);

    [Header("Cinemática de entrada (como la versión 1)")]
    [Tooltip("Donde empiezan a caminar (al fondo del palacio)")]
    public Transform inicioCaminata;
    [Tooltip("La cámara empieza aquí (alta) y baja hasta el plano general mientras caminan")]
    public Transform camaraInicioCinematica;
    [Tooltip("Recorrido de la cámara mientras caminan (en orden; al final llega sola al plano general)")]
    public Transform[] recorridoCinematica;
    [Tooltip("Altura a la que mira la cámara durante el recorrido (más o menos el pecho)")]
    public float alturaMirada = 3.2f;
    [Tooltip("Lo que la cámara muestra primero (el palacio); luego gira despacio hacia los personajes")]
    public Transform mirarPalacio;
    [Tooltip("Segundos que el recorrido dura de más que la caminata (más = más lento y suave)")]
    public float duracionExtraRecorrido = 3f;
    public float velocidadCaminata = 2.2f;

    [Header("Portada")]
    public CanvasGroup portada;
    public CanvasGroup subtituloPortada;
    [Tooltip("Segundos que el título queda a la vista")]
    public float tiempoPortada = 3f;
    [Tooltip("Segundos de caminata antes de que aparezca el título")]
    public float retraso = 1.2f;

    [Header("Frases ({nombre} = nombre, {o} = o/a)")]
    [TextArea] public string fraseSaludo = "¡Hola de nuevo, {nombre}! Bienvenid{o} al palacio de la percepción.";
    [TextArea] public string frasePalacio = "Aquí las paredes cambian según lo que crees ver. Hoy vamos a descubrir cómo tu cerebro construye lo que sientes.";
    [TextArea] public string fraseAntesPregunta = "Antes de entrar, quiero saber qué piensas tú.";
    [TextArea] public string preguntaCreencia = "¿El dolor mide exactamente el daño de tu cuerpo?";
    public string creenciaA = "Sí, mide exactamente el daño.";
    public string creenciaB = "No siempre.";
    [TextArea] public string fraseAntesCatastrofismo = "Una pregunta más, para conocerte mejor.";
    [TextArea] public string preguntaCatastrofismo = "Cuando te duele, ¿te cuesta dejar de pensar que es algo grave?";
    public string catastrofismoA = "Sí, me pasa seguido.";
    public string catastrofismoB = "No, casi nunca.";
    [TextArea] public string fraseCierre = "Gracias por contarme. No hay respuestas malas: vamos a descubrirlo juntos.";

    [Header("Al terminar (empezar la Sala 1)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Repetir el prólogo aunque ya se haya visto")]
    public bool repetirSiempreEnEditor = true;

    public const string ClaveVisto = "Cap2v2_Prologo_Visto";
    public const string ClaveCreencia = "Cap2v2_Creencia";              // 1 = mide exacto, 2 = no siempre
    public const string ClaveCatastrofismoAlto = "Cap2v2_CatastrofismoAlto";

    /// <summary>True si el jugador marcó catastrofismo alto (la Sala 1 lo usa para validar antes de la ilusión).</summary>
    public static bool CatastrofismoAlto => Progreso.EstaMarcado(ClaveCatastrofismoAlto);

    DialogoCap2 D => DialogoCap2.I;

    IEnumerator Start()
    {
        if (portada != null) { portada.alpha = 0f; portada.gameObject.SetActive(false); }
        if (subtituloPortada != null) subtituloPortada.alpha = 0f;
        yield return null;   // que DialogoCap2 y las salas terminen su Awake/Start

        bool saltar = Progreso.EstaMarcado(ClaveVisto);
#if UNITY_EDITOR
        if (repetirSiempreEnEditor) saltar = false;
#endif
        if (!enabled) yield break;   // una sala de prueba lo apagó
        if (saltar) { alTerminar?.Invoke(); yield break; }
        yield return Secuencia();
    }

    IEnumerator Secuencia()
    {
        CinematicaDescensoCap3.Musica(musica);

        // 1. Cinemática inicial (como el cap 3): del negro al palacio; entran caminando mientras
        //    la cámara baja hasta ellos, y el título aparece encima sin tapar a los personajes.
        D.UsarPlanos(null);
        Vector3 lado = puntoPersonajes != null ? puntoPersonajes.rotation * separacionPersonajes : Vector3.zero;
        bool camina = inicioCaminata != null && puntoPersonajes != null && D.Jugador != null && D.guia != null;
        Vector3 atras = camina ? inicioCaminata.position - puntoPersonajes.position : Vector3.zero;
        bool llegaron = false, camaraLista = false, tituloListo = false;
        yield return D.CambiarEscena(() =>
        {
            D.ColocarPersonajes(puntoPersonajes, separacionPersonajes, null, null);
            // la caminata y el recorrido de cámara empiezan todavía en negro: al aclarar ya van caminando
            if (camina)
            {
                Vector3 jHasta = puntoPersonajes.position - lado, gHasta = puntoPersonajes.position + lado;
                float dur = atras.magnitude / Mathf.Max(0.1f, velocidadCaminata);
                StartCoroutine(Hacer(D.CaminarJuntos(jHasta + atras, jHasta, gHasta + atras, gHasta, velocidadCaminata), () => llegaron = true));
                StartCoroutine(Hacer(D.RecorridoCamara(Recorrido(), dur + duracionExtraRecorrido, MitadPersonajes, mirarPalacio), () => camaraLista = true));
            }
            else
            {
                llegaron = true;
                D.PonerCamara(puntoCamara);
                camaraLista = true;
            }
        });
        StartCoroutine(Hacer(MostrarPortada(retraso), () => tituloListo = true));
        while (!llegaron) yield return null;
        yield return D.Encarar(1.1f, puntoCamara);
        while (!camaraLista) yield return null;
        while (!tituloListo) yield return null;

        // 2. En el palacio: saludo y preguntas
        D.UsarPlanos(puntoCamara);
        yield return D.Guia(fraseSaludo);
        yield return D.Guia(frasePalacio);

        // 3. Creencia
        yield return D.Guia(fraseAntesPregunta);
        yield return D.PlanoPregunta(puntoCamaraPregunta);          // la cámara gira detrás del jugador solo para preguntar
        yield return D.Guia(preguntaCreencia);   // primero la pregunta con calma; las opciones salen al pulsar Continuar
        yield return D.Preguntar(preguntaCreencia, creenciaA, creenciaB);
        Progreso.GuardarNumero(ClaveCreencia, D.Respuesta + 1);

        // 4. Catastrofismo
        yield return D.Guia(fraseAntesCatastrofismo);
        yield return D.PlanoPregunta(puntoCamaraPregunta);
        yield return D.Guia(preguntaCatastrofismo);
        yield return D.Preguntar(preguntaCatastrofismo, catastrofismoA, catastrofismoB);
        Progreso.GuardarNumero(ClaveCatastrofismoAlto, D.Respuesta == 0 ? 1 : 0);

        yield return D.Guia(fraseCierre);

        Progreso.Marcar(ClaveVisto);
        alTerminar?.Invoke();
    }

    /// <summary>Puntos del recorrido de cámara: los del inspector y al final el plano general.</summary>
    Transform[] Recorrido()
    {
        var lista = new System.Collections.Generic.List<Transform>();
        if (recorridoCinematica != null) foreach (var p in recorridoCinematica) if (p != null) lista.Add(p);
        if (lista.Count == 0 && camaraInicioCinematica != null) lista.Add(camaraInicioCinematica);
        lista.Add(puntoCamara);
        return lista.ToArray();
    }

    Vector3 MitadPersonajes()
    {
        Vector3 a = D.Jugador != null ? D.Jugador.transform.position : puntoPersonajes.position;
        Vector3 b = D.guia != null ? D.guia.position : puntoPersonajes.position;
        return (a + b) * 0.5f + Vector3.up * alturaMirada;
    }

    IEnumerator Hacer(IEnumerator rutina, System.Action alFinal)
    {
        yield return rutina;
        alFinal?.Invoke();
    }

    /// <summary>Título del capítulo (imagen transparente, arriba a la izquierda) encima de la cinemática.</summary>
    IEnumerator MostrarPortada(float espera)
    {
        if (portada == null) yield break;
        yield return new WaitForSeconds(espera);
        for (Transform p = portada.transform.parent; p != null && !p.gameObject.activeSelf; p = p.parent)
            p.gameObject.SetActive(true);
        StartCoroutine(DialogoCap2.Fundir(subtituloPortada, 0f, 1f, 1.5f));
        yield return DialogoCap2.Fundir(portada, 0f, 1f, 1.5f);
        yield return new WaitForSeconds(tiempoPortada);
        StartCoroutine(DialogoCap2.Fundir(subtituloPortada, 1f, 0f, 1f));
        yield return DialogoCap2.Fundir(portada, 1f, 0f, 1f);
        portada.gameObject.SetActive(false);
    }
}
