using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Cinemática inicial del Capítulo 3 "El descenso":
/// el jugador y el Guía bajan en una plataforma desde la piel hasta la red de nervios.
/// 1. Arriba (piel): cámara cerca. El Guía saluda (anima "hablar" solo mientras habla).
/// 2. Botón Continuar -> check verde -> el jugador dice "¡Ahí vamos!".
/// 3. La cámara se aleja y la plataforma baja; el fondo pasa a azul y suben chispas.
/// 4. Abajo: la cámara gira para mostrar la red; los dos en idle.
/// 5. Título del capítulo (sin tapar a los personajes) y frase final del Guía -> Continuar.
/// Si el jugador ya la vio (cerró y volvió), se salta directo al final.
/// </summary>
public class CinematicaDescensoCap3 : MonoBehaviour
{
    [Header("Sonido")]
    [Tooltip("Música del descenso y del Tramo 1")]
    public AudioClip musica;

    [Header("Personajes")]
    public GameObject avatarHombre;
    public GameObject avatarMujer;
    public Transform guia;
    public Animator animGuia;
    public string animIdleGuia = "Fishing Idle";
    public string animHablarGuia = "Talking";
    public string animSaludoGuia = "Greeting";
    [Tooltip("Cuántos grados como máximo se voltea el Guía hacia el jugador mientras bajan")]
    public float giroGuiaBajando = 70f;
    public string animIdleJugador = "Happy Idle";
    public string animAlegreJugador = "Excited";

    [Header("Plataforma")]
    public Transform plataforma;
    public Transform puntoArriba;
    public Transform puntoAbajo;
    [Tooltip("Posición del jugador sobre la plataforma (relativa a su centro)")]
    public Vector3 posicionJugador = new Vector3(-0.55f, 0f, 0f);
    [Tooltip("Posición del Guía sobre la plataforma (relativa a su centro)")]
    public Vector3 posicionGuia = new Vector3(0.55f, 0f, 0f);

    [Header("Cámara")]
    public Camera camara;
    [Tooltip("Cámara cerca, al inicio (relativa a la plataforma)")]
    public Vector3 offsetCamaraInicio = new Vector3(0f, 4f, -12f);
    public float alturaMiradaInicio = 3.2f;
    [Tooltip("Cámara alejada, durante la bajada y abajo")]
    public Vector3 offsetCamara = new Vector3(0f, 6f, -19f);
    public float alturaMirada = 2f;
    public float duracionAlejar = 2.5f;
    [Tooltip("Grados que gira la cámara al llegar abajo para mostrar la red")]
    public float giroAlLlegar = 40f;
    [Tooltip("Cámara del jugador que se activa al terminar la cinemática (opcional)")]
    public GameObject camaraJugador;

    [Header("Ambiente")]
    public Color colorPiel = new Color(0.98f, 0.86f, 0.82f);
    public Color colorNervios = new Color(0.12f, 0.17f, 0.30f);
    [Tooltip("Neblina para dar profundidad (se mezcla con el color de fondo)")]
    public bool usarNeblina = true;
    public float neblinaArriba = 0.004f;
    public float neblinaAbajo = 0.018f;
    public Light luzPrincipal;
    public float intensidadArriba = 1.1f;
    public float intensidadAbajo = 0.45f;
    public ParticleSystem chispas;

    [Header("UI")]
    public CanvasGroup fundidoNegro;
    public CanvasGroup titulo;
    public CanvasGroup subtitulo;
    public GameObject panelDialogo;
    public TMP_Text textoNombre;
    public TMP_Text textoDialogo;
    public Button botonContinuar;
    [Tooltip("Versión verde del botón: al pulsar Continuar el botón cambia a este dibujo con un rebote")]
    public Sprite spriteCheck;
    [Tooltip("Opcional: objeto extra que aparece al pulsar (ej. un ícono de like)")]
    public GameObject checkContinuar;

    [Header("Frases ({nombre} = nombre del jugador)")]
    [TextArea] public string fraseSaludo = "¡Hola, {nombre}! Hoy vamos a bajar a un lugar muy especial: debajo de tu piel.";
    [TextArea] public string fraseJugador = "¡Ahí vamos!";
    [TextArea] public string fraseFinal = "Esta es tu red de nervios. Trabaja para ti todo el tiempo, incluso cuando no sientes nada.";

    [Header("Tiempos (segundos)")]
    public float duracionFundido = 1.5f;
    public float duracionBajada = 7f;
    public float duracionGiro = 4f;
    public float tiempoTitulo = 3f;
    [Tooltip("En qué parte de la bajada aparece el título (0 = al empezar, 1 = al llegar)")]
    [Range(0f, 1f)] public float inicioTituloEnBajada = 0.65f;
    public float velocidadEscritura = 0.035f;

    [Header("Al terminar (ej: empezar el Tramo 1)")]
    public UnityEvent alTerminar;

    [Header("Pruebas")]
    [Tooltip("Solo en el editor de Unity: si está marcado, la cinemática se repite en cada Play aunque ya se haya visto. En el juego final no afecta.")]
    public bool repetirSiempreEnEditor = true;

    public const string ClaveVista = "Cap3_IntroVista";

    GameObject jugador;
    Animator animJugador;
    Transform padreJugador, padreGuia;
    bool sinContinuar;   // la próxima frase se dice sin botón Continuar (pasa sola)
    bool continuarPulsado;
    Vector3 offsetActual;
    float miradaActual;

    IEnumerator Start()
    {
        jugador = Progreso.Avatar == 2 ? avatarMujer : avatarHombre;
        if (avatarHombre != null) avatarHombre.SetActive(jugador == avatarHombre);
        if (avatarMujer != null) avatarMujer.SetActive(jugador == avatarMujer);
        animJugador = jugador != null ? jugador.GetComponent<Animator>() : null;

        // El Guía empieza quieto: sin hablar ni aplaudir.
        if (animGuia != null)
        {
            if (TieneParametro(animGuia, "Hablando")) animGuia.SetBool("Hablando", false);
            if (TieneParametro(animGuia, "Aplaudir")) animGuia.SetBool("Aplaudir", false);
        }

        PrepararUI();
        SubirPersonajesAPlataforma();

        bool saltar = Progreso.EstaMarcado(ClaveVista);
#if UNITY_EDITOR
        if (repetirSiempreEnEditor) saltar = false;
#endif
        if (saltar)
        {
            yield return SaltarAlFinal();
            yield break;
        }

        yield return Secuencia();
    }

    // ---------------------------------------------------------------- secuencia

    IEnumerator Secuencia()
    {
        // 1. Arriba, en la piel, cámara cerca
        Musica(musica);
        plataforma.position = puntoArriba.position;
        AplicarAmbiente(0f);
        offsetActual = offsetCamaraInicio;
        miradaActual = alturaMiradaInicio;
        ColocarCamara(0f);
        ReproducirYa(animJugador, animIdleJugador);   // sin transición: que no se vea la pose inicial
        ReproducirYa(animGuia, animIdleGuia);
        yield return Fundir(fundidoNegro, 1f, 0f, duracionFundido);

        // 2. Saludo del Guía -> Continuar -> el jugador responde
        // Sin saludo aquí (la transición se veía rara): solo hablar e idle.
        // El saludo se usará cuando la cámara muestre al Guía de frente, como en los otros capítulos.
        yield return HablaGuia(fraseSaludo);
        yield return EsperarContinuar();
        // El explorador todavía no habla: la frase la dice el Guía.
        sinContinuar = true;
        yield return HablaGuia(fraseJugador);
        yield return VozGuia.EsperarFin();
        yield return new WaitForSeconds(0.6f);
        OcultarDialogo();

        // 3. La cámara se aleja y la plataforma baja; el jugador empieza a bailar
        //    y el Guía gira sutilmente para mirar la red (y vuelve al llegar).
        StartCoroutine(AlejarCamara());
        if (chispas != null) chispas.Play();
        Reproducir(animJugador, animAlegreJugador, 0.4f);
        // El Guía se voltea suave hacia el jugador al empezar a bajar y vuelve de frente al llegar.
        Quaternion giroGuiaInicial = guia != null ? guia.localRotation : Quaternion.identity;
        Quaternion giroGuiaAlJugador = giroGuiaInicial;
        if (guia != null && jugador != null)
        {
            Vector3 dir = jugador.transform.position - guia.position;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion mundo = Quaternion.LookRotation(dir);
                Quaternion local = Quaternion.Inverse(plataforma.rotation) * mundo;
                // "giroGuiaBajando" limita cuánto se voltea (más natural que girar del todo)
                giroGuiaAlJugador = Quaternion.RotateTowards(giroGuiaInicial, local, giroGuiaBajando);
            }
        }
        float t = 0f;
        bool tituloLanzado = false;
        tituloTerminado = false;
        while (t < duracionBajada)
        {
            t += Time.deltaTime;
            float lineal = Mathf.Clamp01(t / duracionBajada);
            // El título aparece mientras bajan, justo antes de llegar (más ágil y con movimiento)
            if (!tituloLanzado && lineal >= inicioTituloEnBajada)
            {
                tituloLanzado = true;
                StartCoroutine(TituloEnParalelo());
            }
            float k = Mathf.SmoothStep(0f, 1f, lineal);
            plataforma.position = Vector3.Lerp(puntoArriba.position, puntoAbajo.position, k);
            AplicarAmbiente(k);
            ColocarCamara(0f);
            if (guia != null)
            {
                // Se voltea una sola vez hacia el jugador (primer 25 % de la bajada) y se queda así.
                float mirar = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(lineal / 0.25f));
                guia.localRotation = Quaternion.Slerp(giroGuiaInicial, giroGuiaAlJugador, mirar);
            }
            yield return null;
        }
        plataforma.position = puntoAbajo.position;
        if (guia != null) guia.localRotation = giroGuiaAlJugador;   // se queda mirando al jugador
        if (chispas != null) chispas.Stop();

        // 4. Llegada: los dos quedan en idle en su lugar; solo la cámara gira para mostrar la red
        Reproducir(animJugador, animIdleJugador, 0.5f);
        t = 0f;
        while (t < duracionGiro)
        {
            t += Time.deltaTime;
            ColocarCamara(Mathf.SmoothStep(0f, giroAlLlegar, t / duracionGiro));
            yield return null;
        }

        // 5. Frase final (el título ya salió durante la bajada; si aún se ve, se espera a que se vaya)
        if (!tituloLanzado) StartCoroutine(TituloEnParalelo());
        while (!tituloTerminado) yield return null;
        yield return HablaGuia(fraseFinal);
        yield return EsperarContinuar();

        Terminar();
    }

    IEnumerator SaltarAlFinal()
    {
        plataforma.position = puntoAbajo.position;
        AplicarAmbiente(1f);
        offsetActual = offsetCamara;
        miradaActual = alturaMirada;
        ColocarCamara(giroAlLlegar);
        ReproducirYa(animJugador, animIdleJugador);
        ReproducirYa(animGuia, animIdleGuia);
        yield return Fundir(fundidoNegro, 1f, 0f, duracionFundido);
        Terminar();
    }

    void Terminar()
    {
        OcultarDialogo();
        BajarPersonajesDePlataforma();
        // Como en los otros capítulos: al terminar la cinemática pasa a la cámara del jugador.
        if (camaraJugador != null)
        {
            camaraJugador.SetActive(true);
            if (camara != null && camara.gameObject != camaraJugador) camara.gameObject.SetActive(false);
        }
        Progreso.Marcar(ClaveVista);
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- diálogo

    /// <summary>
    /// Igual que en el capítulo 2: si es saludo hace "Greeting" y luego habla;
    /// mientras escribe el parámetro "Hablando" está encendido y el Animator hace las transiciones suaves.
    /// </summary>
    IEnumerator HablaGuia(string frase, bool saludo = false)
    {
        if (saludo && animGuia != null && animGuia.isActiveAndEnabled)
        {
            animGuia.CrossFade(animSaludoGuia, 0.3f);
            yield return new WaitForSeconds(0.8f);
        }
        GuiaHablando(true);
        yield return Escribir("GUÍA", frase);
        GuiaHablando(false);      // deja de hablar al terminar su frase
    }

    void GuiaHablando(bool hablando)
    {
        if (animGuia == null || !animGuia.isActiveAndEnabled) return;
        if (TieneParametro(animGuia, "Hablando")) animGuia.SetBool("Hablando", hablando);
        else Reproducir(animGuia, hablando ? animHablarGuia : animIdleGuia, 0.4f);
    }

    static bool TieneParametro(Animator anim, string nombre)
    {
        foreach (var p in anim.parameters) if (p.name == nombre) return true;
        return false;
    }

    IEnumerator HablaJugador(string frase)
    {
        // El jugador habla tranquilo; el bailecito empieza cuando arranca la bajada.
        yield return Escribir(Progreso.NombreJugador.ToUpper(), frase);
        yield return new WaitForSeconds(1.2f);
    }

    IEnumerator Escribir(string nombre, string frase)
    {
        if (panelDialogo == null || textoDialogo == null) yield break;
        panelDialogo.SetActive(true);
        continuarPulsado = false;
        bool conBoton = !sinContinuar;
        sinContinuar = false;
        MostrarContinuar(conBoton && !RitmoDialogo.Automatico);   // en automático sale al terminar, y solo si hace falta
        bool conVoz = nombre == "GUÍA" && VozGuia.Decir(frase);
        if (!conVoz) VozGuia.Callar();
        RitmoDialogo.Empezar(frase, conVoz, textoDialogo);
        if (textoNombre != null) textoNombre.text = nombre;
        string texto = PalabrasResaltadas.Aplicar(frase.Replace("{nombre}", Progreso.NombreJugador));
        textoDialogo.text = texto;
        textoDialogo.maxVisibleCharacters = 0;
        textoDialogo.ForceMeshUpdate();
        int total = textoDialogo.textInfo.characterCount;   // sin contar las etiquetas de color
        for (int i = 1; i <= total && !continuarPulsado && !RitmoDialogo.Saltado; i++)
        {
            textoDialogo.maxVisibleCharacters = i;
            yield return new WaitForSeconds(velocidadEscritura);
        }
        textoDialogo.maxVisibleCharacters = total;
    }

    IEnumerator EsperarContinuar()
    {
        if (botonContinuar == null) { yield return new WaitForSeconds(2.5f); yield break; }
        if (RitmoDialogo.Automatico)
        {
            yield return RitmoDialogo.Esperar();
            if (!RitmoDialogo.ConBoton) { VozGuia.Callar(); yield break; }   // sigue solo, como una película
        }
        if (!botonContinuar.gameObject.activeSelf) { continuarPulsado = false; MostrarContinuar(true); }
        RitmoDialogo.Llamar(botonContinuar);
        while (!continuarPulsado) yield return null;
        VozGuia.Callar();
        RitmoDialogo.Quieto(botonContinuar);

        // Check verde con rebote: el botón cambia a su versión verde
        // (no se desactiva el botón para que Unity no lo oscurezca; PulsarContinuar ya ignora clics extra)
        var imagen = botonContinuar.GetComponent<Image>();
        Sprite original = imagen != null ? imagen.sprite : null;
        if (imagen != null && spriteCheck != null) imagen.sprite = spriteCheck;
        if (checkContinuar != null) checkContinuar.SetActive(true);
        yield return PopBoton((RectTransform)botonContinuar.transform, 0.3f);
        yield return new WaitForSeconds(0.35f);
        botonContinuar.gameObject.SetActive(false);
        if (imagen != null) imagen.sprite = original;
        if (checkContinuar != null) checkContinuar.SetActive(false);
        continuarPulsado = false;
    }

    void MostrarContinuar(bool mostrar)
    {
        if (botonContinuar == null) return;
        if (!mostrar) { botonContinuar.gameObject.SetActive(false); return; }
        if (botonContinuar.gameObject.activeSelf) return;
        if (checkContinuar != null) checkContinuar.SetActive(false);
        botonContinuar.transform.localScale = Vector3.one;
        botonContinuar.gameObject.SetActive(true);
        StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonContinuar.gameObject, 0.5f));
    }

    /// <summary>Lo llama el botón Continuar (se conecta solo en PrepararUI).</summary>
    public void PulsarContinuar() => continuarPulsado = true;

    static IEnumerator Rebote(Transform t, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = x / duracion;
            float escala = k < 0.5f ? Mathf.Lerp(1f, 1.18f, k * 2f) : Mathf.Lerp(1.18f, 1f, (k - 0.5f) * 2f);
            t.localScale = Vector3.one * escala;
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    /// <summary>
    /// Pop del botón Continuar: crece poquito y hacia arriba, sin que el borde de abajo baje
    /// (así no se asoma el fondo del panel por debajo).
    /// </summary>
    /// <summary>El botón Continuar aparece en fundido suave en vez de golpe.</summary>
    public static IEnumerator FundirBoton(GameObject boton, float duracion)
    {
        var grupo = boton.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = boton.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        float x = 0f;
        while (x < duracion && boton.activeInHierarchy)
        {
            x += Time.deltaTime;
            grupo.alpha = Mathf.SmoothStep(0f, 1f, x / duracion);
            yield return null;
        }
        grupo.alpha = 1f;
    }

    // ---------------------------------------------------------------- sonido del capítulo

    static AudioSource fuenteEfectos;

    /// <summary>Cambia la música con cruce suave. Si se prueba la escena sin pasar por el menú
    /// (no hay MusicManager), crea uno para que igual suene.</summary>
    public static void Musica(AudioClip clip)
    {
        if (clip == null) return;
        if (MusicManager.Instance == null)
        {
            var go = new GameObject("MusicManager (prueba en editor)");
            go.SetActive(false);   // así su Awake ya encuentra el AudioSource asignado
            var fuente = go.AddComponent<AudioSource>();
            fuente.playOnAwake = false;
            fuente.volume = 0.6f;
            var mm = go.AddComponent<MusicManager>();
            mm.audioSource = fuente;
            go.SetActive(true);
        }
        MusicManager.Instance.CambiarMusica(clip);
    }

    static AudioSource fuenteUnaVez;

    /// <summary>Apaga suavemente la música en loop y toca esta canción UNA sola vez (sin loop).</summary>
    public static void MusicaUnaVez(AudioClip clip, float volumen = 0.6f)
    {
        if (clip == null) return;
        if (MusicManager.Instance != null) MusicManager.Instance.DetenerMusica();
        if (fuenteUnaVez == null)
        {
            var go = new GameObject("Musica una vez");
            fuenteUnaVez = go.AddComponent<AudioSource>();
            fuenteUnaVez.playOnAwake = false;
            fuenteUnaVez.spatialBlend = 0f;
        }
        fuenteUnaVez.Stop();
        fuenteUnaVez.loop = false;
        fuenteUnaVez.clip = clip;
        fuenteUnaVez.volume = volumen;
        fuenteUnaVez.Play();
    }

    /// <summary>Igual que MusicaUnaVez, pero entra suavecito (sube el volumen poco a poco), sin llegar de golpe.</summary>
    public static IEnumerator MusicaUnaVezSuave(AudioClip clip, float volumen, float segundos)
    {
        if (clip == null) yield break;
        MusicaUnaVez(clip, 0f);
        for (float x = 0f; x < segundos && fuenteUnaVez != null; x += Time.deltaTime)
        {
            fuenteUnaVez.volume = volumen * Mathf.SmoothStep(0f, 1f, x / segundos);   // arranca suave y llega pareja a su volumen
            yield return null;
        }
        if (fuenteUnaVez != null) fuenteUnaVez.volume = volumen;
    }

    /// <summary>Efecto de sonido 2D (se oye igual en cualquier parte de la pantalla).</summary>
    public static void Sonido(AudioClip clip, float volumen = 1f)
    {
        if (clip == null) return;
        if (fuenteEfectos == null)
        {
            var go = new GameObject("Efectos de sonido");
            fuenteEfectos = go.AddComponent<AudioSource>();
            fuenteEfectos.playOnAwake = false;
            fuenteEfectos.spatialBlend = 0f;
        }
        fuenteEfectos.PlayOneShot(clip, volumen);
    }

    /// <summary>Muestra u oculta un panel con fade suave (al ocultar, lo desactiva al final).</summary>
    public static IEnumerator FundirPanel(GameObject panel, bool mostrar, float duracion)
    {
        if (panel == null) yield break;
        var grupo = panel.GetComponent<CanvasGroup>();
        if (grupo == null) grupo = panel.AddComponent<CanvasGroup>();
        float desde = mostrar ? 0f : grupo.alpha, hasta = mostrar ? 1f : 0f;
        if (mostrar) { grupo.alpha = 0f; panel.SetActive(true); }
        grupo.blocksRaycasts = mostrar;
        float x = 0f;
        while (x < duracion && panel.activeInHierarchy)
        {
            x += Time.deltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
        grupo.alpha = hasta;
        if (!mostrar) { panel.SetActive(false); grupo.alpha = 1f; grupo.blocksRaycasts = true; }
    }

    public static IEnumerator PopBoton(RectTransform rt, float duracion)
    {
        SonidosCap3.Pop();
        Vector2 inicio = rt.anchoredPosition;
        float alto = rt.rect.height;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float ola = Mathf.Sin(Mathf.Clamp01(x / duracion) * Mathf.PI);
            float escala = 1f + 0.05f * ola;
            rt.localScale = Vector3.one * escala;
            rt.anchoredPosition = inicio + Vector2.up * ((escala - 1f) * alto * 0.5f + 4f * ola);
            yield return null;
        }
        rt.localScale = Vector3.one;
        rt.anchoredPosition = inicio;
    }

    void OcultarDialogo()
    {
        if (panelDialogo != null) panelDialogo.SetActive(false);
    }

    // ---------------------------------------------------------------- ayudas

    void PrepararUI()
    {
        if (fundidoNegro != null) { fundidoNegro.gameObject.SetActive(true); fundidoNegro.alpha = 1f; fundidoNegro.blocksRaycasts = true; }
        if (titulo != null) { titulo.gameObject.SetActive(true); titulo.alpha = 0f; titulo.blocksRaycasts = false; }
        if (subtitulo != null) { subtitulo.gameObject.SetActive(true); subtitulo.alpha = 0f; subtitulo.blocksRaycasts = false; }
        if (botonContinuar != null)
        {
            botonContinuar.onClick.RemoveListener(PulsarContinuar);
            botonContinuar.onClick.AddListener(PulsarContinuar);
            botonContinuar.gameObject.SetActive(false);
        }
        if (checkContinuar != null) checkContinuar.SetActive(false);
        OcultarDialogo();
    }

    void SubirPersonajesAPlataforma()
    {
        // Los personajes se vuelven hijos de la plataforma para bajar con ella.
        if (jugador != null)
        {
            padreJugador = jugador.transform.parent;
            jugador.transform.SetParent(plataforma, true);
            jugador.transform.localPosition = posicionJugador;
        }
        if (guia != null)
        {
            padreGuia = guia.parent;
            guia.SetParent(plataforma, true);
            guia.localPosition = posicionGuia;
        }
        MirarHaciaCamara();
    }

    void BajarPersonajesDePlataforma()
    {
        if (jugador != null) jugador.transform.SetParent(padreJugador, true);
        if (guia != null) guia.SetParent(padreGuia, true);
    }

    void MirarHaciaCamara()
    {
        // De frente a la cámara (la cámara está en -Z de la plataforma).
        Quaternion deFrente = Quaternion.LookRotation(-plataforma.forward, Vector3.up);
        if (jugador != null) jugador.transform.rotation = deFrente * Quaternion.Euler(0f, 15f, 0f);
        if (guia != null) guia.rotation = deFrente * Quaternion.Euler(0f, -15f, 0f);
    }

    IEnumerator AlejarCamara()
    {
        Vector3 desde = offsetActual;
        float miradaDesde = miradaActual;
        float t = 0f;
        while (t < duracionAlejar)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duracionAlejar);
            offsetActual = Vector3.Lerp(desde, offsetCamara, k);
            miradaActual = Mathf.Lerp(miradaDesde, alturaMirada, k);
            yield return null;
        }
        offsetActual = offsetCamara;
        miradaActual = alturaMirada;
    }

    void ColocarCamara(float giroGrados)
    {
        if (camara == null) return;
        Vector3 centro = plataforma.position;
        Vector3 offset = Quaternion.Euler(0f, giroGrados, 0f) * offsetActual;
        camara.transform.position = centro + offset;
        camara.transform.LookAt(centro + Vector3.up * miradaActual);
    }

    void AplicarAmbiente(float k)
    {
        Color fondo = Color.Lerp(colorPiel, colorNervios, k);
        if (camara != null)
        {
            camara.clearFlags = CameraClearFlags.SolidColor;
            camara.backgroundColor = fondo;
        }
        if (usarNeblina)
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = fondo;
            RenderSettings.fogDensity = Mathf.Lerp(neblinaArriba, neblinaAbajo, k);
        }
        if (luzPrincipal != null) luzPrincipal.intensity = Mathf.Lerp(intensidadArriba, intensidadAbajo, k);
    }

    bool tituloTerminado;

    IEnumerator TituloEnParalelo()
    {
        yield return MostrarTitulo();
        tituloTerminado = true;
    }

    IEnumerator MostrarTitulo()
    {
        if (titulo == null) yield break;
        // Por si el contenedor ("Presentacion Capitulo") quedó apagado en la escena: lo enciende.
        for (Transform p = titulo.transform.parent; p != null && !p.gameObject.activeSelf; p = p.parent)
            p.gameObject.SetActive(true);
        StartCoroutine(Fundir(subtitulo, 0f, 1f, 1.5f));
        yield return Fundir(titulo, 0f, 1f, 1.5f);
        yield return new WaitForSeconds(tiempoTitulo);
        StartCoroutine(Fundir(subtitulo, 1f, 0f, 1f));
        yield return Fundir(titulo, 1f, 0f, 1f);
    }

    static IEnumerator Fundir(CanvasGroup grupo, float desde, float hasta, float duracion)
    {
        if (grupo == null) yield break;
        grupo.gameObject.SetActive(true);
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        grupo.alpha = hasta;
        grupo.blocksRaycasts = false;
    }

    static void Reproducir(Animator anim, string estado, float transicion = 0.25f)
    {
        if (anim != null && anim.isActiveAndEnabled) anim.CrossFade(estado, transicion);
    }

    static void ReproducirYa(Animator anim, string estado)
    {
        if (anim != null && anim.isActiveAndEnabled) anim.Play(estado, 0, 0f);
    }

    /// <summary>Voltea suavemente a los dos personajes hacia la cámara (solo en horizontal).</summary>
    IEnumerator GirarHaciaCamara(float duracion)
    {
        if (camara == null) yield break;
        Transform[] quienes = { jugador != null ? jugador.transform : null, guia };
        var inicio = new Quaternion[2];
        var fin = new Quaternion[2];
        for (int i = 0; i < 2; i++)
        {
            if (quienes[i] == null) continue;
            Vector3 dir = camara.transform.position - quienes[i].position;
            dir.y = 0f;
            inicio[i] = quienes[i].rotation;
            fin[i] = dir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(dir) : inicio[i];
        }
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float k = duracion > 0f ? Mathf.SmoothStep(0f, 1f, t / duracion) : 1f;
            for (int i = 0; i < 2; i++) if (quienes[i] != null) quienes[i].rotation = Quaternion.Slerp(inicio[i], fin[i], k);
            yield return null;
        }
        for (int i = 0; i < 2; i++) if (quienes[i] != null) quienes[i].rotation = fin[i];
    }
}
