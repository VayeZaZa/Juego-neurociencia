using System.Collections;
using System.Collections.Generic;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2 · Sala 2 «El Ferrari» (CONFLICTO, según el Excel).
/// Doble pasada por el mismo sendero, con la misma torcedura de tobillo:
///   Pasada 1 (imaginada): aparece un Ferrari. Decisión con tiempo 2A/2B.
///       2B: corre hasta ponerse a salvo → el dolor baja aunque la señal del tobillo no cambia.
///       2A: el Ferrari frena; «¿Y si siguiera ahí?» → arranca otra vez y el jugador corre.
///       Si no elige a tiempo: pantalla suave de «Reintentar».
///   Pasada 2: el mismo sendero vacío: misma señal, el dolor se queda alto.
/// Luego: tarjeta comparando las dos pasadas, «¿qué cambió?» (opciones o escribir la suya),
/// recuerdo guiado «¿has vivido algo parecido?» (se guarda para el capítulo 6) y frase final.
/// El guía no está «mirando» el peligro: las pasadas son una escena imaginada que él narra.
/// </summary>
public class Cap2Sala2Ferrari : MonoBehaviour
{
    [Header("Sonido")]
    public AudioClip musica;
    [Range(0f, 1f)] public float volumenMotor = 0.55f;

    [Header("Escena")]
    [Tooltip("Todo lo de la sala (la isla, el sendero, el Ferrari…): se oculta hasta que empieza")]
    public GameObject escenario;
    [Tooltip("Donde conversan el jugador y el guía (fuera de la escena imaginada)")]
    public Transform puntoPersonajes;
    public Vector3 separacionPersonajes = new Vector3(2.2f, 0f, 0f);
    [Tooltip("Primer plano al entrar (lejos); la cámara se acerca sola hasta el plano general")]
    public Transform puntoCamaraInicio;
    [Tooltip("Plano de los dos conversando")]
    public Transform puntoCamaraGeneral;
    public float duracionEntrada = 4f;
    [Tooltip("Hacia dónde quedan los cuerpos al conversar (0 = uno frente al otro, 1 = de frente a la cámara). Las cabezas giran solas para mirarse entre ellos")]
    [Range(0f, 1f)] public float aperturaGuiaSala = 0.85f;
    [Range(0f, 1f)] public float aperturaJugadorSala = 0.85f;

    [Header("El sendero (la escena imaginada)")]
    [Tooltip("Por donde camina el jugador; el último punto es donde se tuerce el tobillo")]
    public Transform[] caminoJugador;
    [Tooltip("Adonde corre (o cojea) después de torcerse el tobillo")]
    public Transform puntoSeguro;
    public float velocidadCaminar = 3.2f;
    public float velocidadCorrer = 8f;
    public float velocidadCojear = 1.4f;
    [Tooltip("Velocidad de la animación al cojear (lento = le duele)")]
    public float animCojear = 0.45f;

    [Header("Animaciones del jugador")]
    public string animCaminar = "Walking";
    public string animTropezar = "Tripping";
    [Tooltip("Segundo de la animación de tropezar en el que se queda quieto (agachado, con el tobillo torcido)")]
    public float congelarTropiezoEn = 0.85f;
    public string animCorrerHerido = "Injured Run";
    public string animGolpe = "Getting Hit";

    [Header("El Ferrari")]
    public Transform ferrari;
    [Tooltip("Inicio y fin del Ferrari: va en línea recta del primero al último (pasando por donde se cayó el jugador)")]
    public Transform[] caminoFerrari;
    [Tooltip("A cuántos metros del jugador está el Ferrari cuando aparece la decisión")]
    public float distanciaAlDecidir = 20f;
    public float velocidadFerrari = 22f;
    [Tooltip("Zigzag del Ferrari (como si viniera sin control)")]
    public float amplitudZigzag = 0.6f;
    public float frecuenciaZigzag = 2.6f;
    [Tooltip("2A: a qué distancia del jugador frena")]
    public float distanciaFrenazo = 9f;
    [Tooltip("Giro del modelo del carro (180 = el modelo viene mirando hacia atrás)")]
    public float giroModelo = 180f;

    [Header("Cámara en el sendero")]
    [Tooltip("Cámara que acompaña al jugador: X = al lado, Y = altura, Z = adelante (positivo = de frente, viéndolo venir)")]
    public Vector3 offsetSeguir = new Vector3(3.5f, 3.4f, 9.5f);
    public float alturaMirar = 2.6f;
    [Tooltip("Cuánto se corre la mirada hacia el Ferrari cuando aparece (0 = solo el jugador)")]
    [Range(0f, 1f)] public float mirarFerrari = 0.45f;
    [Tooltip("Como en la cinemática vieja: al torcerse el tobillo, la cámara gira rápido a este punto para ver venir el Ferrari")]
    public Transform puntoCamaraFerrari;
    public float duracionGiroCamara = 0.7f;

    [Header("Decisión con tiempo")]
    [Tooltip("Segundos (reales) para elegir antes de que llegue el Ferrari")]
    public float tiempoDecision = 5f;
    [Tooltip("Cámara lenta mientras se decide")]
    [Range(0.05f, 1f)] public float camaraLenta = 0.25f;

    [Header("UI")]
    public CanvasGroup medidores;
    public Image rellenoSenal;
    public Image rellenoDolor;
    public CanvasGroup vineta;
    public TMP_Text etiquetaImagina;
    [Tooltip("Segundos que se queda el letrero «Imaginando…» antes de desvanecerse")]
    public float tiempoEtiqueta = 2.2f;
    public CanvasGroup destello;
    [Tooltip("Bordes rojos que destellan un instante al torcerse el tobillo")]
    public CanvasGroup destelloBordes;
    public Image imagenDestello;
    public CanvasGroup panelDecision;
    public TMP_Text textoDecision;
    public Button botonA;
    public Button botonB;
    public Image barraTiempo;
    public CanvasGroup panelReintentar;
    public TMP_Text tituloReintentar;
    public TMP_Text textoReintentar;
    public Button botonReintentar;
    public CanvasGroup tarjetaComparacion;
    [Tooltip("Barras de la tarjeta: señal y dolor con el Ferrari, señal y dolor en el sendero vacío")]
    public Image compSenal1, compDolor1, compSenal2, compDolor2;
    public Cap2PanelEscribir panelEscribir;
    [Tooltip("El mismo banner azul con bombillo de la Sala 1")]
    public CanvasGroup bannerFrase;
    public TMP_Text textoBanner;

    [Header("Frases (Excel: Sala 2)")]
    [TextArea] public string fraseInicio = "Bienvenid{o} al sendero. Aquí vas a vivir la misma escena dos veces.";
    [TextArea] public string fraseImagina = "Imagina que vas caminando por aquí, tranquil{o}. Yo no voy a estar mirando: te acompaño con mi voz.";
    public string etiquetaPasada1 = "Imaginando…";
    [TextArea] public string preguntaDecision = "¡Viene un Ferrari! ¿Qué haces?";
    public string opcionA = "Me detengo y me protejo el tobillo.";
    public string opcionB = "Sigo avanzando hasta ponerme a salvo.";
    [TextArea] public string respuestaA = "Detenerte no es un error. Es lo que hace un sistema que ya no percibe peligro inmediato. ¿Y si el Ferrari siguiera ahí?";
    [TextArea] public string respuestaB = "Fíjate en lo que acaba de ocurrir: la señal del tobillo no cambió, cambió la prioridad. Eso es modulación, no fuerza de voluntad.";
    [TextArea] public string fraseTrasCorrerA = "¿Lo notaste? Con el Ferrari encima, tu cerebro decidió que el tobillo podía esperar.";
    public string tituloFallo = "¡Uy! El Ferrari fue más rápido";
    [TextArea] public string textoFallo = "Tranquil{o}: es solo una escena imaginada. Nadie salió herido… ni siquiera el Ferrari.";
    public string textoBotonReintentar = "Reintentar";
    [TextArea] public string frasePasada2 = "Ahora, la misma escena… pero esta vez el sendero está vacío.";
    public string etiquetaPasada2 = "Otra vez, sin Ferrari";
    [TextArea] public string fraseGuia = "¿Te has fijado en que el tobillo dejó de doler mientras corrías? La señal no cambió. Cambió la prioridad.";
    [TextArea] public string fraseComparar = "Mira las dos escenas juntas: la misma señal del tobillo… y un dolor muy distinto.";
    [TextArea] public string preguntaCambio = "¿Qué cambió entre las dos escenas?";
    public string[] opcionesCambio =
    {
        "Con el Ferrari, lo urgente era ponerme a salvo.",
        "El tobillo mandó la misma señal, pero el dolor fue distinto.",
        "Mi cerebro decidió qué era lo más importante.",
    };
    [TextArea] public string fraseAmpliacion = "El cerebro puede bajar el dolor unos segundos cuando hay algo más urgente, y eso dura lo que dura la urgencia.";
    [TextArea] public string fraseDosis = "Guárdate la diferencia: en un peligro el cuerpo aparta el dolor solo; en el dolor persistente no se avanza con adrenalina, se avanza con dosis.";
    [TextArea] public string fraseRecuerdo = "Ahora piensa en ti.";
    [TextArea] public string preguntaRecuerdo = "¿Has vivido algo parecido? Algo te dolía y, por estar pendiente de otra cosa, casi no lo notaste.";
    public string[] opcionesRecuerdo =
    {
        "Jugando o haciendo deporte, me golpeé y no lo sentí hasta después.",
        "Estaba muy concentrad{o} en algo y olvidé que me dolía.",
        "Con un susto, el dolor desapareció un rato.",
    };
    [TextArea] public string fraseGracias = "Gracias por contármelo. Lo voy a guardar: más adelante lo vamos a necesitar.";
    [TextArea] public string fraseCierre = "La señal no cambió. Cambió la prioridad.";

    [Header("Al terminar (Sala 3)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Empieza directo en esta sala al dar Play (se salta el prólogo y la Sala 1)")]
    public bool probarDirecto = false;
    public Cap2Prologo prologo;
    public Cap2Sala1Tablero sala1;

    public const string ClaveDecision = "Cap2v2_Sala2_Decision";       // 1 = 2A (se detiene), 2 = 2B (sigue)
    public const string ClaveCambio = "Cap2v2_Sala2_QueCambio";
    public const string ClaveRecuerdo = "Cap2_RecuerdoDolor";            // se usa en el capítulo 6
    public const string ClaveCompletada = "Cap2v2_Sala2_Completada";

    DialogoCap2 D => DialogoCap2.I;
    bool iniciada;

    // medidores (0 a 1)
    float senal, dolor, senalMeta, dolorMeta, velSenal, velDolor;
    // lo que se vio en cada pasada (para la tarjeta)
    float dolorMinPasada1 = 0.2f, dolorPasada2 = 0.8f;

    // cámara que sigue
    bool seguir;
    Vector3 camPos, camVel, dirCamara;
    Quaternion camRot;
    float temblor, pesoFerrari;

    // Ferrari
    float altoSueloFerrari, tiempoZigzag;
    bool altoMedido;
    AudioSource fuenteMotor, fuenteEfectos;
    AudioClip clipMotor, clipBocina, clipFrenazo, clipGolpe;
    List<Vector3> rutaFerrari;
    float largoRutaFerrari;

    int decision;   // 0 = A, 1 = B, -1 = no eligió a tiempo
    bool reintentar;

    void Awake()
    {
#if UNITY_EDITOR
        if (probarDirecto)
        {
            if (prologo != null)
            {
                prologo.enabled = false;
                if (prologo.portada != null) prologo.portada.gameObject.SetActive(false);
            }
            if (sala1 != null) { sala1.probarDirecto = false; sala1.enabled = false; }
        }
#endif
        foreach (var g in new[] { medidores, vineta, destello, destelloBordes, panelDecision, panelReintentar, tarjetaComparacion })
            if (g != null) { g.alpha = 0f; g.blocksRaycasts = false; g.gameObject.SetActive(false); }
        if (panelEscribir != null) panelEscribir.gameObject.SetActive(false);
        if (botonA != null) botonA.onClick.AddListener(() => Decidir(0));
        if (botonB != null) botonB.onClick.AddListener(() => Decidir(1));
        if (botonReintentar != null) botonReintentar.onClick.AddListener(() => { if (!reintentar) { reintentar = true; SonidosCap3.Click(); } });
        if (ferrari != null) ferrari.gameObject.SetActive(false);
        CrearSonidos();
        if (escenario != null) escenario.SetActive(false);
    }

    IEnumerator Start()
    {
#if UNITY_EDITOR
        yield return null;
        if (probarDirecto) Iniciar();
#else
        yield break;
#endif
    }

    void OnDisable() { Time.timeScale = 1f; }

    /// <summary>Empieza la sala (se conecta al «Al Terminar» de la Sala 1).</summary>
    public void Iniciar()
    {
        if (iniciada) return;
        iniciada = true;
        StartCoroutine(Secuencia());
    }

    // ================================================================ la sala

    IEnumerator Secuencia()
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        D.aperturaGuia = aperturaGuiaSala;
        D.aperturaJugador = aperturaJugadorSala;
        D.cabezasEntreEllos = true;   // cuerpos hacia la cámara, cabezas mirándose entre ellos
        yield return D.CambiarEscena(() =>
        {
            if (escenario != null) escenario.SetActive(true);
            if (sala1 != null && sala1.escenario != null) sala1.escenario.SetActive(false);
            D.PonerCamara(puntoCamaraInicio);
            D.ColocarPersonajes(puntoPersonajes, separacionPersonajes, null, null);
            if (D.guia != null) D.guia.gameObject.SetActive(true);
        });
        yield return D.MoverCamara(puntoCamaraGeneral, duracionEntrada);
        D.UsarPlanos(puntoCamaraGeneral);
        yield return D.Guia(fraseInicio);
        yield return D.Guia(fraseImagina);

        // ---------------- Pasada 1: con peligro
        bool hecha = false;
        bool primeraVez = true;
        while (!hecha)
        {
            yield return EntrarAImaginacion(etiquetaPasada1, primeraVez);
            primeraVez = false;
            yield return Pasada1();
            hecha = decision >= 0;
            if (!hecha) yield return PantallaReintentar();
        }
        Progreso.GuardarNumero(ClaveDecision, decision + 1);

        // ---------------- Pasada 2: el sendero vacío
        yield return D.Guia(frasePasada2);
        yield return EntrarAImaginacion(etiquetaPasada2, false, rebobinar: true);
        yield return Pasada2();

        // ---------------- De vuelta: comparar y escribir
        yield return VolverDeImaginacion();
        yield return D.Guia(fraseGuia);
        yield return MostrarComparacion();
        yield return D.Guia(fraseComparar);
        yield return D.OcultarDialogo();
        yield return DialogoCap2.Fundir(tarjetaComparacion, tarjetaComparacion != null ? tarjetaComparacion.alpha : 0f, 0f, 0.4f);
        if (tarjetaComparacion != null) tarjetaComparacion.gameObject.SetActive(false);

        if (panelEscribir != null)
        {
            yield return panelEscribir.Preguntar(preguntaCambio, opcionesCambio);
            PlayerPrefs.SetString(ClaveCambio, panelEscribir.Texto);
            PlayerPrefs.Save();
        }
        yield return D.Guia(fraseAmpliacion);
        yield return D.Guia(fraseDosis);

        // ---------------- Recuerdo guiado (se reutiliza en el capítulo 6)
        yield return D.Guia(fraseRecuerdo);
        if (panelEscribir != null)
        {
            yield return D.OcultarDialogo();
            yield return panelEscribir.Preguntar(preguntaRecuerdo, opcionesRecuerdo);
            PlayerPrefs.SetString(ClaveRecuerdo, panelEscribir.Texto);
            PlayerPrefs.Save();
        }
        yield return D.Guia(fraseGracias);

        // ---------------- Cierre
        yield return D.OcultarDialogo();
        D.GuiaAplaude(true);
        StartCoroutine(D.Alegria());
        yield return MostrarBanner();
        D.GuiaAplaude(false);
        yield return new WaitForSeconds(1f);
        D.cabezasEntreEllos = false;
        Progreso.Marcar(ClaveCompletada);
        alTerminar?.Invoke();
    }

    // ================================================================ entrar / salir de la escena imaginada

    IEnumerator EntrarAImaginacion(string etiqueta, bool primeraVez, bool rebobinar = false)
    {
        D.UsarPlanos(null);
        D.cabezasEntreEllos = false;   // en la escena imaginada el jugador está solo
        yield return D.OcultarDialogo();
        if (rebobinar) StartCoroutine(Destello(new Color(0.75f, 0.87f, 1f), 0.9f, 0.6f));
        yield return D.CambiarEscena(() =>
        {
            if (D.guia != null) D.guia.gameObject.SetActive(false);   // el guía no está en la escena: la narra
            DialogoCap2.Levantar(D.Jugador);
            Vector3 p0 = caminoJugador[0].position;
            Vector3 p1 = caminoJugador.Length > 1 ? caminoJugador[1].position : p0 + Vector3.forward;
            D.Jugador.transform.SetPositionAndRotation(Suelo(p0), Plano(p1 - p0));
            DialogoCap2.ReproducirYa(D.AnimJugador, D.animIdleJugador);
            if (D.AnimJugador != null) D.AnimJugador.speed = 1f;
            if (ferrari != null) ferrari.gameObject.SetActive(false);
            senal = senalMeta = 0f; dolor = dolorMeta = 0f;
            PintarMedidores();
            EmpezarSeguir();
            if (etiquetaImagina != null) { etiquetaImagina.text = etiqueta; GrupoEtiqueta().alpha = 0f; }
            if (vineta != null) { vineta.gameObject.SetActive(true); vineta.alpha = 1f; }
            if (medidores != null) { medidores.gameObject.SetActive(true); medidores.alpha = 1f; }
        });
        StartCoroutine(MostrarEtiqueta());
    }

    /// El letrero («Imaginando…», «Otra vez, sin Ferrari») sale como título de escena:
    /// aparece suave, se queda un momento y se desvanece (para no dejar ruido en pantalla).
    IEnumerator MostrarEtiqueta()
    {
        if (etiquetaImagina == null) yield break;
        var grupo = GrupoEtiqueta();
        Transform t = grupo.transform;
        StartCoroutine(DialogoCap2.PopSuave(t, 0.8f));
        yield return DialogoCap2.Fundir(grupo, 0f, 1f, 0.6f);
        yield return new WaitForSeconds(tiempoEtiqueta);
        yield return DialogoCap2.Fundir(grupo, 1f, 0f, 0.9f);
    }

    CanvasGroup GrupoEtiqueta()
    {
        var go = etiquetaImagina.transform.parent != null ? etiquetaImagina.transform.parent.gameObject : etiquetaImagina.gameObject;
        var g = go.GetComponent<CanvasGroup>();
        if (g == null) g = go.AddComponent<CanvasGroup>();
        g.blocksRaycasts = false;
        return g;
    }

    IEnumerator VolverDeImaginacion()
    {
        yield return D.CambiarEscena(() =>
        {
            seguir = false;
            camaraFija = false;
            Time.timeScale = 1f;
            if (ferrari != null) ferrari.gameObject.SetActive(false);
            if (fuenteMotor != null) fuenteMotor.Stop();
            if (vineta != null) vineta.gameObject.SetActive(false);
            if (medidores != null) medidores.gameObject.SetActive(false);
            if (D.guia != null) D.guia.gameObject.SetActive(true);
            if (D.AnimJugador != null) D.AnimJugador.speed = 1f;
            D.ColocarPersonajes(puntoPersonajes, separacionPersonajes, null, null);
            D.PonerCamara(puntoCamaraGeneral);
        });
        D.UsarPlanos(puntoCamaraGeneral);
        D.cabezasEntreEllos = true;
    }

    // ================================================================ pasada 1: con el Ferrari

    IEnumerator Pasada1()
    {
        decision = -1;
        yield return CaminarHastaTropezar();

        // el motor se oye antes de verlo; la cámara gira rápido hacia donde viene (como la cinemática vieja)
        PrepararFerrari();
        if (fuenteMotor != null) { fuenteMotor.volume = 0f; fuenteMotor.pitch = 0.8f; fuenteMotor.Play(); }
        float s = 0f;
        // donde la trompa del carro apenas toca al jugador (nunca lo atraviesa)
        float sImpacto = DistanciaEnRuta(D.Jugador.transform.position) - MitadLargoFerrari() - 0.5f;
        float sDecidir = Mathf.Max(0f, sImpacto - distanciaAlDecidir);
        PonerFerrari(0f);
        yield return CamaraAlFerrari();
        // aparece a toda velocidad
        if (fuenteEfectos != null && clipBocina != null) fuenteEfectos.PlayOneShot(clipBocina, 0.7f);
        while (s < sDecidir)
        {
            s += velocidadFerrari * Time.deltaTime;
            PonerFerrari(Mathf.Min(s, sDecidir));
            temblor = Mathf.Max(temblor, 0.12f);
            yield return null;
        }

        // cámara lenta y decisión con tiempo (en tiempo real)
        yield return CambiarTiempo(camaraLenta, 0.35f);
        yield return MostrarDecision(true);
        float t = 0f;
        while (decision < 0 && t < tiempoDecision)
        {
            t += Time.unscaledDeltaTime;
            float k = t / tiempoDecision;
            Barra(barraTiempo, 1f - k);
            // los dos botones laten por turnos para que se note que hay que elegir ya
            float lat = Mathf.Sin(t * 5.5f);
            if (botonA != null) botonA.transform.localScale = Vector3.one * (1f + 0.035f * Mathf.Max(0f, lat));
            if (botonB != null) botonB.transform.localScale = Vector3.one * (1f + 0.035f * Mathf.Max(0f, -lat));
            // el Ferrari se acerca (despacio en cámara lenta) hasta casi tocarlo al acabarse el tiempo
            s = Mathf.Lerp(sDecidir, sImpacto - 1.5f, k * k * 0.6f + k * 0.4f);
            PonerFerrari(s);
            temblor = Mathf.Max(temblor, 0.06f + 0.1f * k);
            yield return null;
        }
        if (botonA != null && decision != 0) botonA.transform.localScale = Vector3.one;
        if (botonB != null && decision != 1) botonB.transform.localScale = Vector3.one;
        if (decision >= 0) SonidosCap3.Click();
        yield return MostrarDecision(false);

        if (decision == 1) yield return Correr(s, true);
        else if (decision == 0) yield return Frenar(s);
        else yield return Atropello(s, sImpacto);
    }

    void Decidir(int i)
    {
        if (decision >= 0 || panelDecision == null || !panelDecision.gameObject.activeSelf) return;
        decision = i;
        Button b = i == 0 ? botonA : botonB;
        if (b != null) StartCoroutine(ReboteReal(b.transform));
    }

    /// 2B (y 2A después de «¿y si siguiera ahí?»): corre cojeando rápido hasta ponerse a salvo; el dolor baja.
    IEnumerator Correr(float sFerrari, bool hablar)
    {
        StartCoroutine(CambiarTiempo(1f, 0.6f));
        SeguirDesdeAqui();
        var anim = D.AnimJugador;
        if (anim != null) { anim.speed = 1.25f; anim.CrossFade(animCorrerHerido, 0.15f); }
        // el dolor se aparta mientras corre; la señal del tobillo sigue igual
        dolorMeta = 0.15f;
        Vector3 desde = D.Jugador.transform.position, hasta = Suelo(puntoSeguro.position);
        float dur = Vector3.Distance(desde, hasta) / velocidadCorrer;
        float x = 0f;
        bool ferrariPasa = ferrari == null, llego = false;
        while ((x < dur || !ferrariPasa) && x < 12f)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur);
            if (!llego) MoverJugador(Vector3.Lerp(desde, hasta, k), hasta - desde);
            if (k >= 1f && !llego)
            {
                llego = true;
                if (anim != null) { anim.speed = 1f; anim.CrossFade(D.animIdleJugador, 0.35f); }
            }
            // el Ferrari espera un instante (aún va lento) y luego pasa zumbando por donde estaba
            float vel = x < 0.8f ? velocidadFerrari * 0.15f : velocidadFerrari;
            sFerrari += vel * Time.deltaTime;
            if (sFerrari < largoRutaFerrari) { PonerFerrari(sFerrari); temblor = Mathf.Max(temblor, 0.08f); }
            else if (!ferrariPasa) { ferrariPasa = true; ferrari.gameObject.SetActive(false); }
            if (fuenteMotor != null) fuenteMotor.pitch = Mathf.Lerp(fuenteMotor.pitch, x < 0.8f ? 0.8f : 1.25f, Time.deltaTime * 3f);
            dolorMinPasada1 = Mathf.Min(dolorMinPasada1, dolor);
            yield return null;
        }
        if (ferrari != null) ferrari.gameObject.SetActive(false);
        if (fuenteMotor != null && fuenteMotor.isPlaying) StartCoroutine(ApagarMotor(1.2f));
        if (!llego && anim != null) { anim.speed = 1f; anim.CrossFade(D.animIdleJugador, 0.35f); }
        GirarHaciaCamara();
        yield return new WaitForSeconds(0.8f);
        dolorMinPasada1 = Mathf.Min(dolorMinPasada1, dolor);
        if (hablar) yield return D.Guia(respuestaB);
        // ya a salvo: «eso dura lo que dura la urgencia», el dolor vuelve poco a poco
        dolorMeta = 0.6f;
        yield return new WaitForSeconds(1.2f);
    }

    /// 2A: el Ferrari frena justo delante. «¿Y si siguiera ahí?» → arranca otra vez y el jugador corre.
    IEnumerator Frenar(float s)
    {
        yield return CambiarTiempo(1f, 0.3f);
        if (fuenteEfectos != null && clipFrenazo != null) fuenteEfectos.PlayOneShot(clipFrenazo, 0.8f);
        float sParar = DistanciaEnRuta(D.Jugador.transform.position) - distanciaFrenazo;
        float s0 = s, x = 0f, dur = 0.9f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur);
            PonerFerrari(Mathf.Lerp(s0, Mathf.Max(s0, sParar), 1f - (1f - k) * (1f - k)), 1f - k);
            temblor = Mathf.Max(temblor, 0.15f * (1f - k));
            if (fuenteMotor != null) fuenteMotor.pitch = Mathf.Lerp(1.1f, 0.6f, k);
            yield return null;
        }
        s = Mathf.Max(s0, sParar);
        yield return new WaitForSeconds(0.6f);
        yield return D.Guia(respuestaA);
        yield return D.OcultarDialogo();
        // el Ferrari ruge otra vez…
        if (fuenteEfectos != null && clipBocina != null) fuenteEfectos.PlayOneShot(clipBocina, 0.8f);
        if (fuenteMotor != null) fuenteMotor.pitch = 1.1f;
        temblor = 0.2f;
        yield return new WaitForSeconds(0.5f);
        yield return Correr(s, false);
        yield return D.Guia(fraseTrasCorrerA);
    }

    /// No eligió a tiempo: el Ferrari llega, destello blanco suave y pantalla de reintentar.
    IEnumerator Atropello(float s, float sImpacto)
    {
        // el carro avanza lo justo hasta tocarlo, se frena ahí, y de una sale la pantalla de reintentar
        yield return CambiarTiempo(1f, 0.1f);
        float x = 0f, s0 = s;
        while (x < 0.18f) { x += Time.deltaTime; PonerFerrari(Mathf.Lerp(s0, sImpacto, x / 0.18f), 0.3f); yield return null; }
        if (fuenteEfectos != null && clipGolpe != null) fuenteEfectos.PlayOneShot(clipGolpe, 0.8f);
        if (fuenteMotor != null) fuenteMotor.Stop();
        temblor = 0.35f;
        StartCoroutine(Destello(Color.white, 0.8f, 0.5f));
        yield return new WaitForSeconds(0.12f);
    }

    IEnumerator PantallaReintentar()
    {
        if (panelReintentar == null) yield break;
        if (tituloReintentar != null) tituloReintentar.text = DialogoCap2.Completar(tituloFallo);
        if (textoReintentar != null) textoReintentar.text = DialogoCap2.Completar(textoFallo);
        var txt = botonReintentar != null ? botonReintentar.GetComponentInChildren<TMP_Text>(true) : null;
        if (txt != null) txt.text = textoBotonReintentar;
        reintentar = false;
        panelReintentar.gameObject.SetActive(true);
        StartCoroutine(DialogoCap2.PopSuave(panelReintentar.transform.GetChild(panelReintentar.transform.childCount - 1), 0.7f));
        yield return DialogoCap2.Fundir(panelReintentar, 0f, 1f, 0.35f);
        panelReintentar.blocksRaycasts = true;
        while (!reintentar) yield return null;
        if (botonReintentar != null) yield return DialogoCap2.Rebote(botonReintentar.transform, 0.25f);
        panelReintentar.blocksRaycasts = false;
        yield return DialogoCap2.Fundir(panelReintentar, 1f, 0f, 0.4f);
        panelReintentar.gameObject.SetActive(false);
    }

    // ================================================================ pasada 2: el sendero vacío

    IEnumerator Pasada2()
    {
        yield return CaminarHastaTropezar();
        yield return new WaitForSeconds(1.6f);   // silencio: no hay nada más urgente que el tobillo
        // se levanta y sigue cojeando despacio: el dolor se queda alto
        var anim = D.AnimJugador;
        if (anim != null) { anim.speed = animCojear; anim.CrossFade(animCorrerHerido, 0.4f); }
        Vector3 desde = D.Jugador.transform.position, hasta = Suelo(puntoSeguro.position);
        float dur = Vector3.Distance(desde, hasta) / velocidadCojear;
        float x = 0f;
        while (x < dur)
        {
            x += Time.deltaTime;
            MoverJugador(Vector3.Lerp(desde, hasta, Mathf.Clamp01(x / dur)), hasta - desde);
            // cada paso con el pie torcido sube un poquito el dolor
            dolorMeta = 0.8f + 0.06f * Mathf.Max(0f, Mathf.Sin(x * 4f));
            dolorPasada2 = Mathf.Max(dolorPasada2, dolorMeta * 0.97f);
            yield return null;
        }
        if (anim != null) { anim.speed = 1f; anim.CrossFade(D.animIdleJugador, 0.4f); }
        dolorMeta = 0.8f;
        GirarHaciaCamara();
        yield return new WaitForSeconds(1.5f);
    }

    // ================================================================ caminar y tropezar (igual en las dos pasadas)

    IEnumerator CaminarHastaTropezar()
    {
        var anim = D.AnimJugador;
        if (anim != null)
        {
            anim.speed = 1f;
            if (DialogoCap2.TieneParametro(anim, "Walking")) anim.SetBool("Walking", true);
            anim.CrossFade(animCaminar, 0.25f);
        }
        Vector3 dirPaso = D.Jugador.transform.forward;
        for (int i = 1; i < caminoJugador.Length; i++)
        {
            Vector3 a = D.Jugador.transform.position, b = Suelo(caminoJugador[i].position);
            dirPaso = b - a; dirPaso.y = 0f; dirPaso.Normalize();
            float dur = Vector3.Distance(a, b) / velocidadCaminar;
            float x = 0f;
            while (x < dur)
            {
                x += Time.deltaTime;
                MoverJugador(Vector3.Lerp(a, b, Mathf.Clamp01(x / dur)), b - a);
                yield return null;
            }
        }
        if (anim != null && DialogoCap2.TieneParametro(anim, "Walking")) anim.SetBool("Walking", false);

        // la torcedura (misma señal en las dos pasadas): apenas el pie toca la piedra, cae de una.
        // El cuerpo sigue un poquito hacia adelante por el impulso y frena (no se queda clavado).
        if (anim != null) anim.CrossFade(animTropezar, 0.06f);
        StartCoroutine(Impulso(dirPaso, 0.7f, 0.4f));
        yield return new WaitForSeconds(0.12f);
        if (fuenteEfectos != null && clipGolpe != null) fuenteEfectos.PlayOneShot(clipGolpe, 0.35f);
        StartCoroutine(DestelloRojo());
        temblor = 0.25f;
        senalMeta = 0.8f;
        dolorMeta = 0.8f;
        yield return new WaitForSeconds(Mathf.Max(0f, congelarTropiezoEn - 0.12f));
        if (anim != null) anim.speed = 0f;   // se queda agachado, con el tobillo torcido
        yield return new WaitForSeconds(0.3f);
    }

    IEnumerator Impulso(Vector3 dir, float distancia, float dur)
    {
        Vector3 desde = D.Jugador.transform.position;
        float x = 0f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur);
            D.Jugador.transform.position = Suelo(desde + dir * distancia * (1f - (1f - k) * (1f - k)));
            yield return null;
        }
    }

    /// Mini destello rojo en los bordes de la pantalla al torcerse el tobillo.
    IEnumerator DestelloRojo()
    {
        if (destelloBordes == null) { yield return Destello(new Color(1f, 0.45f, 0.4f), 0.35f, 0.6f); yield break; }
        destelloBordes.gameObject.SetActive(true);
        float x = 0f, dur = 0.55f;
        while (x < dur)
        {
            x += Time.unscaledDeltaTime;
            float k = x / dur;
            destelloBordes.alpha = k < 0.18f ? k / 0.18f : 1f - (k - 0.18f) / 0.82f;
            yield return null;
        }
        destelloBordes.alpha = 0f;
        destelloBordes.gameObject.SetActive(false);
    }

    void MoverJugador(Vector3 pos, Vector3 dir)
    {
        var t = D.Jugador.transform;
        t.position = Suelo(pos);
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.Slerp(t.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 8f);
    }

    void GirarHaciaCamara()
    {
        if (D.camara == null) return;
        Vector3 aCam = D.camara.transform.position - D.Jugador.transform.position;
        StartCoroutine(Girar(D.Jugador.transform, Plano(Vector3.Slerp(D.Jugador.transform.forward, aCam.normalized, 0.5f)), 0.6f));
    }

    static IEnumerator Girar(Transform t, Quaternion hasta, float dur)
    {
        Quaternion desde = t.rotation;
        float x = 0f;
        while (x < dur) { x += Time.deltaTime; t.rotation = Quaternion.Slerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / dur)); yield return null; }
    }

    // ================================================================ el Ferrari

    /// Media longitud del carro (de su centro a la trompa).
    float MitadLargoFerrari()
    {
        if (ferrari == null) return 3f;
        var mf = ferrari.GetComponent<MeshFilter>();
        return mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds.extents.z * ferrari.lossyScale.z : 5f;
    }

    void PrepararFerrari()
    {
        rutaFerrari = new List<Vector3>();
        if (caminoFerrari.Length > 0) rutaFerrari.Add(caminoFerrari[0].position);
        if (caminoFerrari.Length > 1) rutaFerrari.Add(caminoFerrari[caminoFerrari.Length - 1].position);
        largoRutaFerrari = rutaFerrari.Count > 1 ? Vector3.Distance(rutaFerrari[0], rutaFerrari[1]) : 0f;
        tiempoZigzag = 0f;
        if (ferrari != null)
        {
            ferrari.gameObject.SetActive(true);
            // altura de la carrocería sobre las ruedas (se mide ya visible: apagado no tiene tamaño)
            if (!altoMedido) { altoSueloFerrari = ferrari.position.y - Limites(ferrari).min.y; altoMedido = true; }
            PonerFerrari(0f);
        }
    }

    /// Pone el Ferrari a «s» metros de su punto de inicio, como en la cinemática del cap 2 viejo:
    /// avanza DERECHO hacia el jugador, siempre mirando al frente, y se sacude de lado a lado (zigzag)
    /// como un carro sin control. zigzag = 0 lo deja quieto de lado (al frenar).
    void PonerFerrari(float s, float zigzag = 1f)
    {
        if (ferrari == null || rutaFerrari == null || rutaFerrari.Count < 2) return;
        Vector3 pos, dir;
        PuntoEnRuta(s, out pos, out dir);
        Vector3 lado = Vector3.Cross(Vector3.up, dir).normalized;
        tiempoZigzag += Time.deltaTime;   // en cámara lenta también se mueve más lento
        float fase = tiempoZigzag * frecuenciaZigzag;
        pos += lado * (Mathf.Sin(fase) * amplitudZigzag * zigzag);
        // el carro gira un poquito hacia donde se va moviendo y se ladea en las curvas (como un carro de verdad)
        float vLado = Mathf.Cos(fase) * frecuenciaZigzag * amplitudZigzag * zigzag;
        float giro = Mathf.Clamp(Mathf.Atan2(vLado, Mathf.Max(1f, velocidadFerrari)) * Mathf.Rad2Deg * 2.2f, -9f, 9f);
        Quaternion rot = Plano(dir) * Quaternion.Euler(0f, giro, -giro * 0.35f) * Quaternion.Euler(0f, giroModelo, 0f);
        ferrari.SetPositionAndRotation(Suelo(pos) + Vector3.up * altoSueloFerrari, rot);
        // volumen del motor según qué tan cerca está de la cámara
        if (fuenteMotor != null && D.camara != null)
        {
            float d = Vector3.Distance(ferrari.position, D.camara.transform.position);
            fuenteMotor.volume = volumenMotor * Mathf.Clamp01(1.4f - d / 45f);
        }
        pesoFerrari = 1f;
    }

    /// Línea recta del primer al último punto del camino del Ferrari (pasado el final, sigue derecho).
    void PuntoEnRuta(float s, out Vector3 pos, out Vector3 dir)
    {
        Vector3 a = rutaFerrari[0], b = rutaFerrari[rutaFerrari.Count - 1];
        dir = b - a; dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) dir = Vector3.forward;
        dir.Normalize();
        pos = a + dir * Mathf.Max(0f, s);
    }

    /// Cuántos metros del recorrido del Ferrari hay hasta el punto más cercano a «p».
    float DistanciaEnRuta(Vector3 p)
    {
        float mejor = float.MaxValue, sMejor = 0f, acum = 0f;
        for (int i = 1; i < rutaFerrari.Count; i++)
        {
            Vector3 a = rutaFerrari[i - 1], b = rutaFerrari[i];
            Vector3 ab = b - a; ab.y = 0f;
            Vector3 ap = p - a; ap.y = 0f;
            float l = ab.magnitude;
            float k = l > 0.001f ? Mathf.Clamp01(Vector3.Dot(ap, ab) / (l * l)) : 0f;
            float d = (ap - ab * k).magnitude;
            if (d < mejor) { mejor = d; sMejor = acum + l * k; }
            acum += Vector3.Distance(a, b);
        }
        return sMejor;
    }

    IEnumerator ApagarMotor(float dur)
    {
        float v0 = fuenteMotor.volume, x = 0f;
        while (x < dur) { x += Time.deltaTime; fuenteMotor.volume = Mathf.Lerp(v0, 0f, x / dur); yield return null; }
        fuenteMotor.Stop();
    }

    // ================================================================ cámara que sigue al jugador

    bool camaraFija;
    Vector3 fijaPos;
    Quaternion fijaRot;

    /// Paneo rápido al punto de cámara del Ferrari; ahí se queda (temblando) mientras se decide.
    IEnumerator CamaraAlFerrari()
    {
        if (puntoCamaraFerrari == null) yield break;
        seguir = false;
        camaraFija = false;
        SonidosCap3.Whoosh();
        yield return D.MoverCamara(puntoCamaraFerrari, duracionGiroCamara);
        fijaPos = puntoCamaraFerrari.position; fijaRot = puntoCamaraFerrari.rotation;
        camaraFija = true;
    }

    /// Vuelve a seguir al jugador partiendo de donde está la cámara (sin saltos).
    void SeguirDesdeAqui()
    {
        if (seguir || D.camara == null) return;
        camaraFija = false;
        camPos = D.camara.transform.position; camRot = D.camara.transform.rotation; camVel = Vector3.zero;
        Vector3 f = D.Jugador.transform.forward; f.y = 0f;
        if (f.sqrMagnitude > 0.01f) dirCamara = f.normalized;
        seguir = true;
    }

    void EmpezarSeguir()
    {
        camaraFija = false;
        seguir = true;
        temblor = 0f; pesoFerrari = 0f;
        Vector3 p0 = caminoJugador[0].position;
        Vector3 p1 = caminoJugador.Length > 1 ? caminoJugador[caminoJugador.Length - 1].position : p0 + Vector3.forward;
        dirCamara = Plano(p1 - p0) * Vector3.forward;
        CalcularCamara(out camPos, out camRot);
        camVel = Vector3.zero;
        D.PonerCamara(camPos, camRot);
    }

    void CalcularCamara(out Vector3 pos, out Quaternion rot)
    {
        Vector3 j = D.Jugador.transform.position;
        Quaternion giro = Quaternion.LookRotation(dirCamara, Vector3.up);
        pos = j + giro * offsetSeguir;
        Vector3 mirar = j + Vector3.up * alturaMirar;
        if (ferrari != null && ferrari.gameObject.activeInHierarchy && pesoFerrari > 0.01f)
        {
            mirar = Vector3.Lerp(mirar, ferrari.position + Vector3.up * 1.2f, mirarFerrari * pesoFerrari);
            pos += giro * new Vector3(0f, 0.8f, -2.5f) * pesoFerrari;   // se abre un poco para ver a los dos
        }
        rot = Quaternion.LookRotation(mirar - pos, Vector3.up);
    }

    void Update()
    {
        // medidores
        float dt = Time.unscaledDeltaTime;
        senal = Mathf.SmoothDamp(senal, senalMeta, ref velSenal, 0.25f, Mathf.Infinity, dt);
        dolor = Mathf.SmoothDamp(dolor, dolorMeta, ref velDolor, 0.45f, Mathf.Infinity, dt);
        PintarMedidores();

        float tt = Time.unscaledTime * 22f;
        if (camaraFija && D != null)
        {
            temblor = Mathf.MoveTowards(temblor, 0f, dt * 0.6f);
            Vector3 sac = new Vector3(Mathf.PerlinNoise(tt, 0f) - 0.5f, Mathf.PerlinNoise(0f, tt) - 0.5f, 0f) * temblor;
            D.PonerCamara(fijaPos + fijaRot * sac, fijaRot);
            return;
        }
        if (!seguir || D == null || D.Jugador == null) return;
        if (ferrari == null || !ferrari.gameObject.activeInHierarchy) pesoFerrari = Mathf.MoveTowards(pesoFerrari, 0f, dt);
        // la cámara gira despacito siguiendo hacia dónde va el jugador
        Vector3 f = D.Jugador.transform.forward; f.y = 0f;
        if (f.sqrMagnitude > 0.01f && D.AnimJugador != null && D.AnimJugador.speed > 0.01f)
            dirCamara = Vector3.Slerp(dirCamara, f.normalized, dt * 0.6f);
        Vector3 meta; Quaternion rotMeta;
        CalcularCamara(out meta, out rotMeta);
        camPos = Vector3.SmoothDamp(camPos, meta, ref camVel, 0.45f, Mathf.Infinity, dt);
        camRot = Quaternion.Slerp(camRot, rotMeta, dt * 4f);
        // temblor (Ferrari, golpe)
        temblor = Mathf.MoveTowards(temblor, 0f, dt * 0.6f);
        Vector3 sacudida = new Vector3(Mathf.PerlinNoise(tt, 0f) - 0.5f, Mathf.PerlinNoise(0f, tt) - 0.5f, 0f) * temblor;
        D.PonerCamara(camPos + camRot * sacudida, camRot);
    }

    void PintarMedidores()
    {
        Barra(rellenoSenal, senal);
        Barra(rellenoDolor, dolor);
    }

    // ================================================================ UI

    IEnumerator MostrarDecision(bool mostrar)
    {
        if (panelDecision == null) yield break;
        if (mostrar)
        {
            if (textoDecision != null) textoDecision.text = DialogoCap2.Completar(preguntaDecision);
            SetTexto(botonA, opcionA); SetTexto(botonB, opcionB);
            Barra(barraTiempo, 1f);
            panelDecision.gameObject.SetActive(true);
            panelDecision.blocksRaycasts = true;
        }
        else panelDecision.blocksRaycasts = false;
        float x = 0f, dur = mostrar ? 0.35f : 0.3f, a0 = panelDecision.alpha;
        while (x < dur)
        {
            x += Time.unscaledDeltaTime;
            panelDecision.alpha = Mathf.Lerp(a0, mostrar ? 1f : 0f, Mathf.SmoothStep(0f, 1f, x / dur));
            yield return null;
        }
        panelDecision.alpha = mostrar ? 1f : 0f;
        if (!mostrar) panelDecision.gameObject.SetActive(false);
    }

    /// Llena una barra de 0 a 1: el relleno se estira desde la izquierda y conserva sus puntas redondas
    /// (antes se recortaba y se veía cortado).
    static void Barra(Image im, float v)
    {
        if (im == null) return;
        v = Mathf.Clamp01(v);
        var rt = im.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = new Vector2(v, 1f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        // muy corta ya no cabe la punta redonda: mejor no mostrarla
        var padre = rt.parent as RectTransform;
        im.enabled = padre == null || padre.rect.width * v >= padre.rect.height;
    }

    static void SetTexto(Button b, string texto)
    {
        if (b == null) return;
        var t = b.GetComponentInChildren<TMP_Text>(true);
        if (t != null) t.text = DialogoCap2.Completar(texto);
    }

    IEnumerator MostrarComparacion()
    {
        if (tarjetaComparacion == null) yield break;
        yield return D.OcultarDialogo();
        foreach (var im in new[] { compSenal1, compDolor1, compSenal2, compDolor2 }) Barra(im, 0f);
        tarjetaComparacion.gameObject.SetActive(true);
        SonidosCap3.Pop();
        StartCoroutine(DialogoCap2.PopSuave(tarjetaComparacion.transform, 0.6f));
        yield return DialogoCap2.Fundir(tarjetaComparacion, 0f, 1f, 0.4f);
        // las barras se llenan una tras otra
        yield return LlenarBarra(compSenal1, 0.8f);
        yield return LlenarBarra(compSenal2, 0.8f);
        yield return LlenarBarra(compDolor1, Mathf.Clamp(dolorMinPasada1, 0.1f, 0.4f));
        yield return LlenarBarra(compDolor2, Mathf.Clamp(dolorPasada2, 0.7f, 0.9f));
    }

    static IEnumerator LlenarBarra(Image im, float hasta)
    {
        if (im == null) yield break;
        float x = 0f;
        while (x < 0.5f) { x += Time.deltaTime; Barra(im, Mathf.SmoothStep(0f, hasta, x / 0.5f)); yield return null; }
        Barra(im, hasta);
    }

    IEnumerator MostrarBanner()
    {
        if (bannerFrase == null) { yield return D.Guia(fraseCierre); yield break; }
        if (textoBanner != null) textoBanner.text = fraseCierre;
        bannerFrase.gameObject.SetActive(true);
        SonidosCap3.Premio();
        StartCoroutine(DialogoCap2.PopSuave(bannerFrase.transform, 0.9f));
        yield return DialogoCap2.Fundir(bannerFrase, 0f, 1f, 0.6f);
        bannerFrase.blocksRaycasts = false;
        D.GuiaHablando(true);
        yield return new WaitForSeconds(Mathf.Max(3.5f, fraseCierre.Length * 0.065f));
        D.GuiaHablando(false);
        yield return new WaitForSeconds(0.5f);
        yield return DialogoCap2.Fundir(bannerFrase, 1f, 0f, 0.6f);
        bannerFrase.gameObject.SetActive(false);
    }

    /// Destello de pantalla completa (rojo suave al torcerse, blanco en el golpe, celeste al rebobinar).
    IEnumerator Destello(Color color, float fuerza, float dur)
    {
        if (destello == null) yield break;
        if (imagenDestello != null) imagenDestello.color = color;
        destello.gameObject.SetActive(true);
        float x = 0f;
        while (x < dur)
        {
            x += Time.unscaledDeltaTime;
            float k = x / dur;
            destello.alpha = fuerza * (k < 0.15f ? k / 0.15f : 1f - (k - 0.15f) / 0.85f) * 0.85f;
            yield return null;
        }
        destello.alpha = 0f;
        destello.gameObject.SetActive(false);
    }

    IEnumerator CambiarTiempo(float hasta, float dur)
    {
        float desde = Time.timeScale, x = 0f;
        while (x < dur)
        {
            x += Time.unscaledDeltaTime;
            Time.timeScale = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / dur));
            yield return null;
        }
        Time.timeScale = hasta;
    }

    static IEnumerator ReboteReal(Transform t)
    {
        float x = 0f;
        while (x < 0.22f) { x += Time.unscaledDeltaTime; t.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(Mathf.Clamp01(x / 0.22f) * Mathf.PI)); yield return null; }
        t.localScale = Vector3.one;
    }

    // ================================================================ ayudas

    /// El punto pegado al suelo de la sala (la isla no es plana).
    Vector3 Suelo(Vector3 p)
    {
        var golpes = Physics.RaycastAll(p + Vector3.up * 25f, Vector3.down, 60f);
        float mejor = float.MaxValue; Vector3 r = p;
        foreach (var g in golpes)
        {
            if (escenario != null && !g.collider.transform.IsChildOf(escenario.transform)) continue;
            if (ferrari != null && g.collider.transform.IsChildOf(ferrari)) continue;
            if (g.distance < mejor) { mejor = g.distance; r = g.point; }
        }
        return r;
    }

    static Quaternion Plano(Vector3 dir) { dir.y = 0f; return dir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(dir) : Quaternion.identity; }

    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    static Bounds Limites(Transform t)
    {
        var b = new Bounds(t.position, Vector3.zero); bool primero = true;
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (primero) { b = r.bounds; primero = false; } else b.Encapsulate(r.bounds);
        }
        return b;
    }

    // ================================================================ sonidos hechos por código (no hay motor ni bocina en el proyecto)

    void CrearSonidos()
    {
        const int f = 44100;
        // motor: zumbido grave en loop (todas las frecuencias enteras → el loop no se nota)
        var m = new float[f];
        for (int i = 0; i < f; i++)
        {
            float t = i / (float)f;
            float saw = 0f;
            for (int h = 1; h <= 6; h++) saw += Mathf.Sin(2f * Mathf.PI * 46f * h * t) / h;
            float pulso = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 23f * t);
            m[i] = 0.35f * saw * pulso;
        }
        clipMotor = AudioClip.Create("Motor Ferrari", f, 1, f, false); clipMotor.SetData(m, 0);
        // bocina: dos notas juntas
        int nb = (int)(f * 0.55f); var b = new float[nb];
        for (int i = 0; i < nb; i++)
        {
            float t = i / (float)f;
            float env = Mathf.Clamp01(t / 0.02f) * Mathf.Clamp01((0.55f - t) / 0.08f);
            float s = 0f;
            for (int h = 1; h <= 7; h += 2) s += (Mathf.Sin(2f * Mathf.PI * 370f * h * t) + Mathf.Sin(2f * Mathf.PI * 466f * h * t)) / h;
            b[i] = 0.22f * s * env;
        }
        clipBocina = AudioClip.Create("Bocina", nb, 1, f, false); clipBocina.SetData(b, 0);
        // frenazo: chirrido agudo que se apaga
        var rnd = new System.Random(3);
        int nf = (int)(f * 1.0f); var fr = new float[nf];
        float fase = 0f;
        for (int i = 0; i < nf; i++)
        {
            float t = i / (float)f;
            float frec = 2300f + 250f * Mathf.Sin(t * 37f) + (float)(rnd.NextDouble() - 0.5) * 300f;
            fase += 2f * Mathf.PI * frec / f;
            float env = Mathf.Clamp01(t / 0.03f) * Mathf.Pow(1f - t, 1.5f);
            fr[i] = 0.25f * (Mathf.Sin(fase) + 0.3f * (float)(rnd.NextDouble() - 0.5)) * env;
        }
        clipFrenazo = AudioClip.Create("Frenazo", nf, 1, f, false); clipFrenazo.SetData(fr, 0);
        // golpe sordo
        int ng = (int)(f * 0.35f); var g = new float[ng];
        for (int i = 0; i < ng; i++)
        {
            float t = i / (float)f;
            g[i] = 0.6f * Mathf.Sin(2f * Mathf.PI * (90f - 120f * t) * t) * Mathf.Exp(-t * 12f) + 0.15f * (float)(rnd.NextDouble() - 0.5) * Mathf.Exp(-t * 30f);
        }
        clipGolpe = AudioClip.Create("Golpe", ng, 1, f, false); clipGolpe.SetData(g, 0);

        fuenteMotor = gameObject.AddComponent<AudioSource>();
        fuenteMotor.clip = clipMotor; fuenteMotor.loop = true; fuenteMotor.playOnAwake = false; fuenteMotor.spatialBlend = 0f;
        fuenteEfectos = gameObject.AddComponent<AudioSource>();
        fuenteEfectos.playOnAwake = false; fuenteEfectos.spatialBlend = 0f;
    }
}
