using System;
using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Capítulo 3 · Tramo 1 "La red encendida".
/// 1. Cámara en la figura del cuerpo; el Guía la presenta.
/// 2. Predicción con el Panel Respuestas; la respuesta queda en la tarjeta de la esquina.
/// 3. El jugador toca pie, mano y espalda directo en la figura (halos que respiran + manito de ayuda).
///    Cada parte enciende su camino de pulsos hacia la columna y la cabeza, y su ícono se colorea.
/// 4. Se compara la predicción. 5. Cierre + aviso "¡Mapa de sensores desbloqueado!" -> Tramo 2.
/// Se inicia con Iniciar() (evento "Al Terminar" de la cinemática El descenso).
/// </summary>
public class Tramo1RedEncendida : MonoBehaviour
{
    [Serializable]
    public class ParteCuerpo
    {
        public string nombre = "Pie";
        [Tooltip("Zona que se toca: un collider más grande que la parte, fácil de tocar en celular")]
        public Collider zonaToque;
        [Tooltip("Halo (anillo de brillo) que respira mientras falta tocar esta parte")]
        public SpriteRenderer halo;
        [Tooltip("Pulsos de este camino: el componente empieza apagado y se enciende al tocar")]
        public PulsosRedNervios pulsos;
        [Tooltip("Nervios (líneas o piezas del modelo) que cambian al material encendido")]
        public Renderer[] nervios;
        [Tooltip("Ícono de avance en la UI (gris -> color al explorar)")]
        public Image icono;
        [TextArea] public string frase;
        [HideInInspector] public bool tocada;
        [NonSerialized] public float radioHalo;
        [NonSerialized] public float extraActual = 1f;
    }

    [Header("Ritmo entre escenas")]
    [Tooltip("Pausa al terminar el tramo, antes de pasar a la siguiente escena")]
    public float esperaAntesDeCambiar = 2f;

    [Header("Personajes")]
    public GameObject avatarHombre;
    public GameObject avatarMujer;
    public Transform guia;
    public Animator animGuia;
    [Tooltip("Dónde quedan los personajes (el jugador a la izquierda del punto y el Guía a la derecha)")]
    public Transform puntoPersonajes;
    public Vector3 separacionPersonajes = new Vector3(2f, 0f, 0f);
    [Tooltip("Hacia dónde mira el Guía (entre la cámara y la figura: queda de 3/4)")]
    public Transform mirarHacia;
    [Tooltip("Hacia dónde mira el jugador (normalmente la figura). Si está vacío usa 'Mirar Hacia'.")]
    public Transform mirarJugadorHacia;
    public string animIdleJugador = "Happy Idle";
    public string animIdleGuia = "Fishing Idle";

    public string animAlegreJugador = "Excited";

    [Header("Escenario")]
    [Tooltip("Figura y decorado del tramo: se ocultan hasta que empieza (para que no se vean durante la bajada)")]
    public GameObject escenario;
    [Tooltip("Color de fondo y neblina del tramo (más oscuro para que resalte el cuerpo)")]
    public Color colorFondo = new Color(0.06f, 0.08f, 0.18f);
    public float neblina = 0.016f;

    [Header("Cámara")]
    public Camera camara;
    [Tooltip("Posición y rotación de la cámara mirando la figura")]
    public Transform puntoCamara;

    [Header("Figura y partes")]
    public ParteCuerpo[] partes;
    [Tooltip("Material brillante para los nervios encendidos (C3_Brillo)")]
    public Material materialEncendido;
    [Tooltip("Camino común columna -> cabeza: se enciende con la primera parte tocada")]
    public PulsosRedNervios pulsosColumnaCabeza;
    public Renderer[] nerviosColumnaCabeza;
    public Color colorHalo = new Color(0.55f, 0.95f, 1f, 0.9f);

    [Header("Ayuda para tocar")]
    [Tooltip("Manito 'toca aquí' (sprite en el mundo) que señala la siguiente parte")]
    public SpriteRenderer manito;
    public float alturaManito = 2.2f;
    [Tooltip("Segundos sin tocar nada para que vuelva a aparecer la manito")]
    public float esperaAyuda = 6f;
    public Color colorIconoApagado = new Color(0.6f, 0.6f, 0.65f, 0.55f);
    public Color colorIconoEncendido = new Color(0.55f, 0.92f, 1f, 1f);

    [Header("UI (la misma del capítulo)")]
    public CanvasGroup fundidoNegro;
    public GameObject panelDialogo;
    public TMP_Text textoNombre;
    public TMP_Text textoDialogo;
    public Button botonContinuar;
    public Sprite spriteCheck;
    public GameObject panelRespuestas;
    public TMP_Text textoPregunta;
    public Button[] botonesRespuesta;
    public TMP_Text[] textosRespuesta;
    public GameObject[] checksRespuesta;
    public Button botonConfirmar;
    [Tooltip("Tarjeta de la esquina con la predicción")]
    public CanvasGroup tarjetaPrediccion;
    public TMP_Text textoTarjeta;
    [Tooltip("Fila con los 3 íconos de avance")]
    public CanvasGroup iconosAvance;
    [Tooltip("Aviso grande del final")]
    public CanvasGroup avisoMapa;

    [Header("Frases ({nombre} = nombre del jugador, {o} = o/a según el avatar)")]
    [TextArea] public string fraseInicio = "Mira, este es tu cuerpo por dentro. Antes de explorar, quiero saber qué piensas.";
    [TextArea] public string preguntaPrediccion = "¿Cuándo crees que trabajan tus nervios?";
    public string respuestaA = "Trabajan todo el tiempo, aunque no duela.";
    public string respuestaB = "Solo trabajan cuando algo me duele.";
    [TextArea] public string fraseExplorar = "Toca el pie, la mano y la espalda para ver qué pasa.";
    [TextArea] public string compararA = "¡Así es! Tus nervios vigilan mucho más de lo que llega a doler.";
    [TextArea] public string compararB = "Es una idea común, pero le falta algo: tus nervios detectan primero, y luego tu cerebro decide si duele.";
    [TextArea] public string fraseCierre = "Tus nervios patrullan en silencio. No esperan al dolor para existir.";

    [Header("Tiempos")]
    public float duracionFundido = 1f;
    public float velocidadEscritura = 0.035f;
    public float tiempoAviso = 2.5f;

    [Header("Al terminar (ej: empezar el Tramo 2)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Salta la cinemática y empieza este tramo apenas se da Play.")]
    public bool probarSinCinematica = false;
    public CinematicaDescensoCap3 cinematica;
    [Tooltip("Repetir el tramo aunque ya se haya completado.")]
    public bool repetirSiempreEnEditor = true;

    public const string ClavePrediccion = "Cap3_Prediccion";   // 1 = A, 2 = B
    public const string ClaveCompletado = "Cap3_Tramo1_Completado";

    GameObject jugador;
    Animator animJugador;
    bool sinContinuar;   // la próxima frase se dice sin botón Continuar (pasa sola)
    bool continuarPulsado, iniciado, explorando, confirmado;
    int opcionElegida = -1;
    ParteCuerpo parteTocada, parteBajoMouse;
    float ultimoToque;

    void Awake()
    {
#if UNITY_EDITOR
        // Para probar el tramo sin esperar la cinemática: se apaga antes de que arranque.
        if (probarSinCinematica && cinematica != null) cinematica.enabled = false;
#endif
    }

    void Start()
    {
        jugador = Progreso.Avatar == 2 ? avatarMujer : avatarHombre;
        animJugador = jugador != null ? jugador.GetComponent<Animator>() : null;
        PrepararUI();
        foreach (var p in partes) PrepararParte(p);
        if (pulsosColumnaCabeza != null) pulsosColumnaCabeza.enabled = false;
        if (manito != null) manito.gameObject.SetActive(false);
        if (escenario != null) escenario.SetActive(false);
#if UNITY_EDITOR
        if (probarSinCinematica)
        {
            if (avatarHombre != null) avatarHombre.SetActive(jugador == avatarHombre);
            if (avatarMujer != null) avatarMujer.SetActive(jugador == avatarMujer);
            if (camara != null) { camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color(0.12f, 0.17f, 0.30f); }
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.12f, 0.17f, 0.30f);
            RenderSettings.fogDensity = 0.018f;
            if (fundidoNegro != null) { fundidoNegro.gameObject.SetActive(true); fundidoNegro.alpha = 1f; }
            Iniciar();
        }
#endif
    }

    /// <summary>Empieza el tramo (se conecta al "Al Terminar" de la cinemática).</summary>
    public void Iniciar()
    {
        if (iniciado) return;
        iniciado = true;
        bool saltar = Progreso.EstaMarcado(ClaveCompletado);
#if UNITY_EDITOR
        if (repetirSiempreEnEditor) saltar = false;
#endif
        if (saltar) { alTerminar?.Invoke(); return; }
        StartCoroutine(Secuencia());
    }

    // ---------------------------------------------------------------- secuencia

    IEnumerator Secuencia()
    {
        // 1. Fundido a la figura del cuerpo
        yield return Fundir(fundidoNegro, fundidoNegro != null ? fundidoNegro.alpha : 0f, 1f, duracionFundido);
        if (escenario != null) escenario.SetActive(true);
        AplicarFondo();
        ColocarPersonajes();
        // "Excited" trae giro propio: sin esto el jugador se va girando con cada celebración
        if (animJugador != null) animJugador.applyRootMotion = false;
        if (camara != null && puntoCamara != null)
        {
            camara.gameObject.SetActive(true);
            camara.transform.SetPositionAndRotation(puntoCamara.position, puntoCamara.rotation);
        }
        yield return Fundir(fundidoNegro, 1f, 0f, duracionFundido);

        yield return HablaGuia(fraseInicio);
        yield return EsperarContinuar();

        // 2. Predicción
        // Primero la pregunta con calma; las respuestas salen al pulsar Continuar
        yield return HablaGuia(preguntaPrediccion);
        yield return EsperarContinuar();
        yield return Preguntar();
        Progreso.GuardarNumero(ClavePrediccion, opcionElegida + 1);
        MostrarTarjeta();

        // 3. Explorar tocando la figura
        yield return HablaGuia(fraseExplorar);
        yield return EsperarContinuar();
        OcultarDialogo();
        StartCoroutine(Fundir(iconosAvance, 0f, 1f, 0.5f));
        foreach (var p in partes) if (p.halo != null) p.halo.gameObject.SetActive(true);
        while (true)
        {
            parteTocada = null;
            ultimoToque = Time.time;
            explorando = true;
            MostrarManito(true);
            while (parteTocada == null) yield return null;
            explorando = false;
            MostrarManito(false);
            yield return EncenderParte(parteTocada);
            yield return HablaGuia(parteTocada.frase);
            yield return EsperarContinuar();
            OcultarDialogo();
            if (Array.TrueForAll(partes, x => x.tocada)) break;
        }

        // 4. Comparar la predicción (la tarjeta da un saltito para llamar la atención)
        if (tarjetaPrediccion != null) yield return Rebote(tarjetaPrediccion.transform, 0.4f);
        yield return HablaGuia(opcionElegida == 0 ? compararA : compararB);
        yield return EsperarContinuar();

        // 5. Cierre
        yield return HablaGuia(fraseCierre);
        yield return EsperarContinuar();
        OcultarDialogo();
        StartCoroutine(Fundir(tarjetaPrediccion, 1f, 0f, 0.6f));
        StartCoroutine(Fundir(iconosAvance, 1f, 0f, 0.6f));
        // Celebración: el Guía aplaude y el jugador se alegra mientras sale el aviso
        if (animGuia != null && TieneParametro(animGuia, "Aplaudir")) animGuia.SetBool("Aplaudir", true);
        if (animJugador != null && animJugador.isActiveAndEnabled) animJugador.CrossFade(animAlegreJugador, 0.3f);
        yield return MostrarAviso();
        if (animGuia != null && TieneParametro(animGuia, "Aplaudir")) animGuia.SetBool("Aplaudir", false);
        if (animJugador != null && animJugador.isActiveAndEnabled) animJugador.CrossFade(animIdleJugador, 0.4f);

        // un respiro antes de cambiar de escena, para que no sea de golpe
        yield return new WaitForSeconds(esperaAntesDeCambiar);
        // el giro propio del baile sigue apagado: si se enciende aquí, la muñeca se mueve mientras se va a negro
        Progreso.Marcar(ClaveCompletado);
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- explorar

    void Update()
    {
        if (!explorando || camara == null) return;

        // PC: la parte se ilumina un poco al pasar el mouse por encima
        parteBajoMouse = null;
        if (Mouse.current != null) parteBajoMouse = ParteEn(Mouse.current.position.ReadValue());

        var puntero = Pointer.current;
        if (puntero != null && puntero.press.wasPressedThisFrame)
        {
            var p = ParteEn(puntero.position.ReadValue());
            if (p != null) { parteTocada = p; return; }
        }

        // Si pasa un rato sin tocar, la manito vuelve a aparecer
        if (manito != null && !manito.gameObject.activeSelf && Time.time - ultimoToque > esperaAyuda) MostrarManito(true);
    }

    ParteCuerpo ParteEn(Vector2 pantalla)
    {
        Ray rayo = camara.ScreenPointToRay(pantalla);
        foreach (var hit in Physics.RaycastAll(rayo, 500f))
            foreach (var p in partes)
                if (!p.tocada && p.zonaToque == hit.collider) return p;
        return null;
    }

    void LateUpdate()
    {
        if (camara == null) return;
        Quaternion haciaCamara = camara.transform.rotation;

        // Halos que "respiran" suave en las partes que faltan (crecen con transición si el mouse está encima)
        float ola = Mathf.Sin(Time.time * 2.4f);
        float respirar = 1f + 0.08f * ola;
        foreach (var p in partes)
        {
            if (p.halo == null || !p.halo.gameObject.activeSelf) continue;
            p.extraActual = Mathf.MoveTowards(p.extraActual, p == parteBajoMouse ? 1.2f : 1f, Time.deltaTime * 1.5f);
            p.halo.transform.rotation = haciaCamara;
            p.halo.transform.localScale = Vector3.one * respirar * p.extraActual;
            Color c = colorHalo;
            c.a = colorHalo.a * (0.8f + 0.2f * ola);
            p.halo.color = c;
        }

        // Manito que sube y baja sobre la siguiente parte
        if (manito != null && manito.gameObject.activeSelf)
        {
            var objetivo = SiguienteParte();
            if (objetivo == null || objetivo.zonaToque == null) { manito.gameObject.SetActive(false); return; }
            // La punta del dedo queda justo encima del halo, recta en pantalla (usa el "arriba" de la cámara)
            Vector3 centro = objetivo.halo != null ? objetivo.halo.transform.position : objetivo.zonaToque.bounds.center;
            float radio = objetivo.radioHalo > 0f ? objetivo.radioHalo : alturaManito;   // medida fija: no salta con el halo
            float rebote = (0.5f + 0.5f * Mathf.Sin(Time.time * 3f)) * radio * 0.25f;    // sube y baja suave
            manito.transform.rotation = haciaCamara;
            manito.transform.position = centro + camara.transform.up * (radio * 0.5f + rebote) - camara.transform.forward * 0.3f;
        }
    }

    ParteCuerpo SiguienteParte()
    {
        foreach (var p in partes) if (!p.tocada) return p;
        return null;
    }

    void MostrarManito(bool mostrar)
    {
        if (manito == null) return;
        manito.gameObject.SetActive(mostrar && SiguienteParte() != null);
        if (mostrar) ultimoToque = Time.time;
    }

    void PrepararParte(ParteCuerpo p)
    {
        p.tocada = false;
        p.extraActual = 1f;
        if (p.halo != null)
        {
            // Radio del halo en su tamaño normal (se mide una vez, antes de que empiece a respirar)
            p.halo.transform.localScale = Vector3.one;
            p.radioHalo = p.halo.sprite != null ? p.halo.sprite.bounds.extents.y * p.halo.transform.lossyScale.y : 0f;
            p.halo.gameObject.SetActive(false);
        }
        if (p.pulsos != null) p.pulsos.enabled = false;
        if (p.icono != null) p.icono.color = colorIconoApagado;
    }

    IEnumerator EncenderParte(ParteCuerpo p)
    {
        p.tocada = true;
        if (p.halo != null) p.halo.gameObject.SetActive(false);
        CambiarMaterial(p.nervios);
        if (p.pulsos != null) p.pulsos.enabled = true;   // al encenderse crea sus pulsos
        if (p.icono != null)
        {
            p.icono.color = colorIconoEncendido;
            StartCoroutine(Rebote(p.icono.transform, 0.35f));
        }
        StartCoroutine(AlegriaJugador());
        if (pulsosColumnaCabeza != null && !pulsosColumnaCabeza.enabled)
        {
            yield return new WaitForSeconds(0.6f);
            pulsosColumnaCabeza.enabled = true;
            CambiarMaterial(nerviosColumnaCabeza);
        }
        yield return new WaitForSeconds(0.8f);
    }

    /// <summary>El jugador se alegra un momento cuando se enciende una parte y vuelve a su idle.</summary>
    IEnumerator AlegriaJugador()
    {
        if (animJugador == null || !animJugador.isActiveAndEnabled) yield break;
        animJugador.CrossFade(animAlegreJugador, 0.3f);
        yield return new WaitForSeconds(2.2f);
        animJugador.CrossFade(animIdleJugador, 0.4f);
    }

    static bool TieneParametro(Animator anim, string nombre)
    {
        foreach (var p in anim.parameters) if (p.name == nombre) return true;
        return false;
    }

    void CambiarMaterial(Renderer[] lista)
    {
        if (lista == null || materialEncendido == null) return;
        foreach (var r in lista) if (r != null) r.sharedMaterial = materialEncendido;
    }

    // ---------------------------------------------------------------- predicción

    IEnumerator Preguntar()
    {
        OcultarDialogo();
        opcionElegida = -1;
        confirmado = false;
        if (textoPregunta != null) textoPregunta.text = preguntaPrediccion;
        string[] textos = { respuestaA, respuestaB };
        for (int i = 0; i < botonesRespuesta.Length; i++)
        {
            bool usada = i < textos.Length;
            if (botonesRespuesta[i] != null) botonesRespuesta[i].gameObject.SetActive(usada);
            if (usada && i < textosRespuesta.Length && textosRespuesta[i] != null) textosRespuesta[i].text = textos[i];
            if (i < checksRespuesta.Length && checksRespuesta[i] != null) checksRespuesta[i].SetActive(false);
        }
        if (botonConfirmar != null) botonConfirmar.gameObject.SetActive(false);
        if (panelRespuestas != null) yield return CinematicaDescensoCap3.FundirPanel(panelRespuestas, true, 0.6f);
        while (!confirmado) yield return null;
        if (botonConfirmar != null) yield return Rebote(botonConfirmar.transform, 0.25f);
        if (panelRespuestas != null) yield return CinematicaDescensoCap3.FundirPanel(panelRespuestas, false, 0.4f);
    }

    void Seleccionar(int i)
    {
        if (panelRespuestas == null || !panelRespuestas.activeSelf || confirmado) return;
        opcionElegida = i;
        SonidosCap3.Click();
        for (int j = 0; j < checksRespuesta.Length; j++)
            if (checksRespuesta[j] != null) checksRespuesta[j].SetActive(j == i);
        if (i < checksRespuesta.Length && checksRespuesta[i] != null) StartCoroutine(Rebote(checksRespuesta[i].transform, 0.22f));
        if (botonConfirmar != null && !botonConfirmar.gameObject.activeSelf)
        {
            botonConfirmar.gameObject.SetActive(true);
            StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonConfirmar.gameObject, 0.4f));
        }
    }

    void Confirmar()
    {
        if (panelRespuestas != null && panelRespuestas.activeSelf && opcionElegida >= 0) { confirmado = true; SonidosCap3.Click(); }
    }

    void MostrarTarjeta()
    {
        if (textoTarjeta != null) textoTarjeta.text = "Tu idea:\n" + (opcionElegida == 0 ? respuestaA : respuestaB);
        if (tarjetaPrediccion != null)
        {
            StartCoroutine(Fundir(tarjetaPrediccion, 0f, 1f, 0.7f));
            StartCoroutine(PopSuave(tarjetaPrediccion.transform, 0.9f));
        }
    }

    /// <summary>Aparece creciendo despacito desde un poco más pequeño, con un leve pasarse y asentarse.</summary>
    static IEnumerator PopSuave(Transform t, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / duracion);
            // ease-out suave con un pequeño "pasarse" (máx ~3 %)
            float c = 1.2f;
            float e = 1f + (c + 1f) * Mathf.Pow(k - 1f, 3f) + c * Mathf.Pow(k - 1f, 2f);
            t.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, e);
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    IEnumerator MostrarAviso()
    {
        if (avisoMapa == null) yield break;
        SonidosCap3.Premio();
        StartCoroutine(Rebote(avisoMapa.transform, 0.5f));
        yield return Fundir(avisoMapa, 0f, 1f, 0.5f);
        yield return new WaitForSeconds(RitmoDialogo.Automatico ? Mathf.Min(tiempoAviso, 1.5f) : tiempoAviso);
        yield return RitmoDialogo.PausaLetrero();
        yield return Fundir(avisoMapa, 1f, 0f, 0.6f);
    }

    void AplicarFondo()
    {
        if (camara != null)
        {
            camara.clearFlags = CameraClearFlags.SolidColor;
            camara.backgroundColor = colorFondo;
        }
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = colorFondo;
        RenderSettings.fogDensity = neblina;
    }

    // ---------------------------------------------------------------- personajes

    void ColocarPersonajes()
    {
        if (puntoPersonajes == null) return;
        Vector3 centro = puntoPersonajes.position;
        Vector3 lado = puntoPersonajes.rotation * separacionPersonajes;
        if (jugador != null) { jugador.transform.position = centro - lado; MirarA(jugador.transform, mirarJugadorHacia != null ? mirarJugadorHacia : mirarHacia); }
        if (guia != null) { guia.position = centro + lado; MirarA(guia, mirarHacia); }
        ReproducirYa(animJugador, animIdleJugador);
        ReproducirYa(animGuia, animIdleGuia);
    }

    void MirarA(Transform t, Transform objetivo)
    {
        if (objetivo == null) { t.rotation = puntoPersonajes.rotation; return; }
        Vector3 dir = objetivo.position - t.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.LookRotation(dir);
    }

    // ---------------------------------------------------------------- diálogo (igual que la cinemática)

    IEnumerator HablaGuia(string frase)
    {
        GuiaHablando(true);
        yield return Escribir("GUÍA", frase);
        GuiaHablando(false);
    }

    void GuiaHablando(bool hablando)
    {
        if (animGuia == null || !animGuia.isActiveAndEnabled) return;
        foreach (var p in animGuia.parameters)
            if (p.name == "Hablando") { animGuia.SetBool("Hablando", hablando); return; }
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
        // {o} = "a" si el avatar es mujer, "o" si es hombre (ej: "sentad{o}")
        string texto = PalabrasResaltadas.Aplicar(frase.Replace("{nombre}", Progreso.NombreJugador).Replace("{o}", Progreso.Avatar == 2 ? "a" : "o"));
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
        var imagen = botonContinuar.GetComponent<Image>();
        Sprite original = imagen != null ? imagen.sprite : null;
        if (imagen != null && spriteCheck != null) imagen.sprite = spriteCheck;
        yield return CinematicaDescensoCap3.PopBoton((RectTransform)botonContinuar.transform, 0.3f);
        yield return new WaitForSeconds(0.35f);
        botonContinuar.gameObject.SetActive(false);
        if (imagen != null) imagen.sprite = original;
        continuarPulsado = false;
    }

    void MostrarContinuar(bool mostrar)
    {
        if (botonContinuar == null) return;
        if (!mostrar) { botonContinuar.gameObject.SetActive(false); return; }
        if (botonContinuar.gameObject.activeSelf) return;
        botonContinuar.transform.localScale = Vector3.one;
        botonContinuar.gameObject.SetActive(true);
        StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonContinuar.gameObject, 0.5f));
    }

    void PulsarContinuar() => continuarPulsado = true;

    void OcultarDialogo()
    {
        if (panelDialogo != null) panelDialogo.SetActive(false);
    }

    void PrepararUI()
    {
        // Los botones son compartidos con la cinemática: se agrega un oyente propio sin quitar los demás.
        // Solo cuenta mientras este tramo espera (continuarPulsado se reinicia antes de cada espera).
        if (botonContinuar != null) botonContinuar.onClick.AddListener(PulsarContinuar);
        for (int i = 0; i < botonesRespuesta.Length; i++)
        {
            int n = i;
            if (botonesRespuesta[i] != null) botonesRespuesta[i].onClick.AddListener(() => Seleccionar(n));
        }
        if (botonConfirmar != null) botonConfirmar.onClick.AddListener(Confirmar);
        foreach (var g in new[] { tarjetaPrediccion, iconosAvance, avisoMapa })
            if (g != null) { g.alpha = 0f; g.blocksRaycasts = false; g.interactable = false; g.gameObject.SetActive(true); }
    }

    // ---------------------------------------------------------------- ayudas

    static IEnumerator Rebote(Transform t, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = x / duracion;
            float escala = 1f + 0.08f * Mathf.Sin(k * Mathf.PI);   // saltito suave, sin golpes
            t.localScale = Vector3.one * escala;
            yield return null;
        }
        t.localScale = Vector3.one;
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

    static void ReproducirYa(Animator anim, string estado)
    {
        if (anim != null && anim.isActiveAndEnabled) anim.Play(estado, 0, 0f);
    }
}
