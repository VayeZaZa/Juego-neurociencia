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
    public float velocidadCorrer = 5.2f;
    [Tooltip("A cuántos metros de llegar deja de correr y sigue caminando")]
    public float distanciaFrenarCorrer = 7.5f;
    [Tooltip("Velocidad tranquila con la que camina al final, ya a salvo")]
    public float velocidadAlLlegar = 2f;
    [Tooltip("Cojera sin Ferrari: rapidez del paso lento (pie bueno) y del paso corto y apurado (pie torcido)")]
    public float pasoPieBueno = 0.56f;
    public float pasoPieMalo = 1f;

    [Header("Animaciones del jugador")]
    public string animCaminar = "Walking";
    public string animTropezar = "Tripping";
    [Tooltip("La animación de tropezar empieza con pasos en el sitio: aquí (segundo) empieza de verdad el tropiezo")]
    public float inicioCaida = 0.69f;
    [Tooltip("Segundo de la animación en el que se queda quieto (yéndose hacia adelante, casi en el suelo)")]
    public float congelarTropiezoEn = 1.1f;
    [Tooltip("Cuánto dura el tropiezo en el juego; va frenando suave hasta quedarse quieto")]
    public float duracionTropiezo = 0.7f;
    [Tooltip("Corte rápido al pie cuando se tuerce el tobillo (segundos). 0 = sin corte")]
    public float duracionPlanoTobillo = 0.75f;
    [Tooltip("Cuánto se dobla el tobillo (grados)")]
    public float anguloTobillo = 42f;
    [Tooltip("Dónde va la cámara respecto al tobillo: x = hacia afuera del cuerpo, y = arriba, z = adelante")]
    public Vector3 camaraTobillo = new Vector3(2.2f, 0.6f, 1.05f);
    [Tooltip("La piedra con la que se tropieza: al tocarla con la punta del pie cae, y la piedra sale rodando")]
    public Transform piedra;
    public string animCorrerHerido = "Injured Run";
    public string animGolpe = "Getting Hit";

    [Header("El Ferrari")]
    public Transform ferrari;
    [Tooltip("Inicio y fin del Ferrari: va en línea recta del primero al último (pasando por donde se cayó el jugador)")]
    public Transform[] caminoFerrari;
    [Tooltip("A cuántos metros del jugador está el Ferrari cuando aparece la decisión")]
    public float distanciaAlDecidir = 15f;
    [Tooltip("A cuántos metros está cuando se acaba el tiempo; de ahí acelera y llega")]
    public float distanciaAlAcabar = 5f;
    public float velocidadFerrari = 26f;
    [Tooltip("Zigzag del Ferrari (como si viniera sin control)")]
    public float amplitudZigzag = 0.6f;
    public float frecuenciaZigzag = 2.6f;
    [Tooltip("2A: espacio que queda entre la trompa del carro y el jugador al frenar")]
    public float distanciaFrenazo = 2.5f;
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
    [Tooltip("Cada mitad de la tarjeta (sale primero la del Ferrari y luego la del sendero vacío)")]
    public CanvasGroup compColumna1, compColumna2, compPie;
    [Tooltip("El resultado de cada mitad («Casi no lo sentiste»…)")]
    public CanvasGroup compResultado1, compResultado2;
    [Tooltip("La manito que señala la barra del dolor")]
    public RectTransform compManito;
    [Tooltip("La tarjeta sale grande en el centro y, cuando habla el guía, sube y se achica para dejarle espacio")]
    public float compEscalaGrande = 1.35f;
    public Vector2 compPosGrande = new Vector2(0f, 0f);
    [Tooltip("Segundos para mirar cada resultado")]
    public float compPausa = 1.6f;
    public Cap2PanelEscribir panelEscribir;
    [Tooltip("El mismo banner azul con bombillo de la Sala 1")]
    public CanvasGroup bannerFrase;
    public TMP_Text textoBanner;
    [Tooltip("Dónde sale el banner en esta sala (0,0 = centro de la pantalla)")]
    public Vector2 posBanner = new Vector2(0f, 70f);

    [Header("Frases (Excel: Sala 2)")]
    [TextArea] public string fraseInicio = "Bienvenid{o} al sendero. Aquí vas a vivir la misma escena dos veces.";
    [TextArea] public string fraseImagina = "Imagina que caminas por aquí, tranquil{o}. Yo te acompaño con mi voz.";
    public string etiquetaPasada1 = "Imaginando…";
    [TextArea] public string preguntaDecision = "¡Viene un Ferrari! ¿Qué haces?";
    public string opcionA = "Me detengo y me protejo el tobillo.";
    public string opcionB = "Sigo avanzando hasta ponerme a salvo.";
    [TextArea] public string respuestaA = "Detenerte no es un error. Es lo que hace tu cuerpo cuando ya no siente peligro. ¿Y si el Ferrari siguiera ahí?";
    [TextArea] public string respuestaB = "¡Te pusiste a salvo! Tu tobillo seguía torcido, pero para tu cerebro lo más importante era escapar. Eso no es fuerza de voluntad.";
    [TextArea] public string fraseTrasCorrerA = "¿Lo notaste? Con el Ferrari cerca, tu cerebro decidió que el tobillo podía esperar.";
    public string tituloFallo = "¡Uy! El Ferrari fue más rápido";
    [TextArea] public string textoFallo = "Tranquil{o}, es solo una escena imaginada. Nadie salió herido… ¡ni el Ferrari!";
    public string textoBotonReintentar = "Reintentar";
    [TextArea] public string frasePasada2 = "Ahora, la misma escena, pero sin el Ferrari.";
    public string etiquetaPasada2 = "Otra vez, sin Ferrari";
    [TextArea] public string fraseGuia = "¿Te fijaste? Con el Ferrari, el tobillo casi no te dolió mientras corrías. Sin el Ferrari, te dolió mucho más.";
    [TextArea] public string fraseComparar = "El tobillo mandó la misma señal las dos veces. La señal no cambió: cambió la prioridad.";
    [TextArea] public string preguntaCambio = "¿Qué cambió entre la escena con Ferrari y la escena sin Ferrari?";
    public string[] opcionesCambio =
    {
        "Lo urgente era ponerme a salvo.",
        "La señal fue igual, el dolor no.",
        "Mi cerebro eligió lo más importante.",
    };
    [TextArea] public string fraseAmpliacion = "Cuando hay algo más urgente, tu cerebro puede bajar el dolor unos segundos. Cuando pasa la urgencia, el dolor vuelve.";
    [TextArea] public string fraseDosis = "Pero un dolor que dura mucho tiempo es diferente: no se trata de aguantar y correr, sino de avanzar poco a poco.";
    [TextArea] public string fraseRecuerdo = "Ahora piensa en ti.";
    [TextArea] public string preguntaRecuerdo = "¿Te ha pasado algo similar? Algo te dolía, pero en ese momento casi no lo notaste.";
    public string[] opcionesRecuerdo =
    {
        "Me lastimé jugando y lo sentí después.",
        "Estaba concentrad{o} y olvidé el dolor.",
        "Iba con prisa y el dolor se fue un rato.",
    };
    [TextArea] public string fraseGracias = "¡Gracias por contármelo! Lo voy a guardar, porque más adelante lo vamos a usar.";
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
    AudioClip clipMotor, clipBocina, clipFrenazo, clipGolpe, clipCrac;
    List<Vector3> rutaFerrari;
    float largoRutaFerrari;

    int decision;   // 0 = A, 1 = B, -1 = no eligió a tiempo
    bool reintentar;

    // caída
    bool tropezando;         // mientras es true, el pie de apoyo queda clavado y el cuerpo baja al suelo
    float pesoPies;
    bool corriendo;          // correr herido / cojear: los pies nunca se hunden en el piso
    float pesoPiso, pesoCojera;
    Quaternion troncoBase, troncoEscrito;
    bool troncoTocado;
    Transform pieApoyo;
    Vector3 pieApoyoPos, dirTropiezo;
    // tobillo torcido (pie izquierdo)
    float pesoTorcido, torcidoMeta, golpeTobillo = 1f;
    Quaternion pieBase, pieEscrito;
    bool pieTocado;
    SpriteRenderer brilloTobillo, estrellaTobillo;
    Vector3 piedraPos0;
    Quaternion piedraRot0;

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
        if (piedra != null) { piedraPos0 = piedra.position; piedraRot0 = piedra.rotation; }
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
        yield return EntrarAImaginacion(etiquetaPasada2, false);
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

    IEnumerator EntrarAImaginacion(string etiqueta, bool primeraVez)
    {
        D.UsarPlanos(null);
        D.cabezasEntreEllos = false;   // en la escena imaginada el jugador está solo
        yield return D.OcultarDialogo();
        yield return D.CambiarEscena(() =>
        {
            if (D.guia != null) D.guia.gameObject.SetActive(false);   // el guía no está en la escena: la narra
            DialogoCap2.Levantar(D.Jugador);
            tropezando = corriendo = paneo = false; pesoPies = pesoPiso = pesoCojera = 0f; pieApoyo = null; SoltarTobillo();
            if (panelReintentar != null) { panelReintentar.alpha = 0f; panelReintentar.gameObject.SetActive(false); }   // se quita ya en negro
            if (piedra != null) piedra.SetPositionAndRotation(piedraPos0, piedraRot0);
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
            tropezando = corriendo = paneo = false; pesoPies = pesoPiso = pesoCojera = 0f; pieApoyo = null; SoltarTobillo();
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
        float sImpacto = FrenteJugadorEnRuta() - LargoTrompaFerrari();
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
            // el Ferrari se acerca (despacio en cámara lenta) hasta quedar encima al acabarse el tiempo
            s = Mathf.Lerp(sDecidir, Mathf.Max(sDecidir, sImpacto - distanciaAlAcabar), k * k * 0.6f + k * 0.4f);
            PonerFerrari(s);
            temblor = Mathf.Max(temblor, 0.06f + 0.1f * k);
            yield return null;
        }
        if (botonA != null && decision != 0) botonA.transform.localScale = Vector3.one;
        if (botonB != null && decision != 1) botonB.transform.localScale = Vector3.one;
        if (decision >= 0) SonidosCap3.Click();
        // sin esperar a que se borren los botones: el Ferrari nunca se queda congelado
        if (decision < 0) { StartCoroutine(MostrarDecision(false)); yield return Atropello(s, sImpacto); yield break; }
        yield return MostrarDecision(false);

        if (decision == 1) yield return Correr(s, true);
        else yield return Frenar(s);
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
        var anim = D.AnimJugador;
        if (anim != null) { anim.speed = 1.25f; anim.CrossFadeInFixedTime(animCorrerHerido, 0.35f); }
        tropezando = false; corriendo = true; torcidoMeta = 0f;   // se levanta
        // el dolor se aparta mientras corre; la señal del tobillo sigue igual
        dolorMeta = 0.15f;
        Vector3 desde = D.Jugador.transform.position, hasta = Suelo(puntoSeguro.position);
        EmpezarPaneo(0.6f);
        float largo = Mathf.Max(0.01f, Vector3.Distance(desde, hasta)), hecho = 0f;
        float x = 0f;
        Vector3 dirRuta = (hasta - desde).normalized;
        bool ferrariPasa = ferrari == null, llego = false, caminando = false;
        while ((!llego || !ferrariPasa) && x < 12f)
        {
            x += Time.deltaTime;
            if (!llego)
            {
                // arranca de a poco mientras se levanta, corre, y al llegar baja a caminar hasta quedarse quieto
                float falta = largo - hecho;
                float v = velocidadCorrer * Mathf.Clamp01(x / 0.35f);
                v = Mathf.Min(v, Mathf.Lerp(velocidadAlLlegar, velocidadCorrer, Mathf.Clamp01((falta - distanciaFrenarCorrer + 3f) / 3f)));
                hecho += v * Time.deltaTime;
                panK = Mathf.Clamp01(hecho / largo);
                MoverJugador(desde + dirRuta * hecho, dirRuta);
                if (!caminando && falta < distanciaFrenarCorrer - 1f)
                {
                    caminando = true;
                    if (anim != null)
                    {
                        if (DialogoCap2.TieneParametro(anim, "Walking")) anim.SetBool("Walking", true);
                        anim.CrossFadeInFixedTime(animCaminar, 0.7f);
                    }
                }
                if (caminando && anim != null) anim.speed = Mathf.Clamp(v / velocidadCaminar, 0.45f, 1.35f);
                if (PuedeParar(largo - hecho)) { llego = true; QuedarTranquilo(dirRuta); }
            }
            // el Ferrari espera un instante (aún va lento) y luego pasa zumbando por donde estaba
            float vel = x < 0.95f ? velocidadFerrari * 0.06f : velocidadFerrari;
            sFerrari += vel * Time.deltaTime;
            if (sFerrari < largoRutaFerrari) { PonerFerrari(sFerrari); temblor = Mathf.Max(temblor, 0.08f); }
            else if (!ferrariPasa) { ferrariPasa = true; ferrari.gameObject.SetActive(false); }
            if (fuenteMotor != null) fuenteMotor.pitch = Mathf.Lerp(fuenteMotor.pitch, x < 0.8f ? 0.8f : 1.25f, Time.deltaTime * 3f);
            dolorMinPasada1 = Mathf.Min(dolorMinPasada1, dolor);
            yield return null;
        }
        if (ferrari != null) ferrari.gameObject.SetActive(false);
        if (fuenteMotor != null && fuenteMotor.isPlaying) StartCoroutine(ApagarMotor(1.2f));
        if (!llego) QuedarTranquilo(dirRuta);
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
        float sParar = FrenteJugadorEnRuta() - LargoTrompaFerrari() - distanciaFrenazo;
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
        // acelera de una desde donde venía, sin pausas, hasta tocarlo; y ahí sale la pantalla de reintentar
        StartCoroutine(CambiarTiempo(1f, 0.15f));
        if (fuenteMotor != null) fuenteMotor.pitch = 1.3f;
        float vel = velocidadFerrari * 0.3f;
        while (s < sImpacto)
        {
            vel = Mathf.MoveTowards(vel, velocidadFerrari * 1.2f, velocidadFerrari * 5f * Time.deltaTime);
            s = Mathf.Min(sImpacto, s + vel * Time.deltaTime);
            PonerFerrari(s);
            temblor = Mathf.Max(temblor, 0.25f);
            yield return null;
        }
        if (fuenteEfectos != null && clipGolpe != null) fuenteEfectos.PlayOneShot(clipGolpe, 0.8f);
        if (fuenteMotor != null) fuenteMotor.Stop();
        temblor = 0.35f;
        StartCoroutine(Destello(Color.white, 0.8f, 0.5f));
    }

    IEnumerator PantallaReintentar()
    {
        if (panelReintentar == null) yield break;
        if (tituloReintentar != null) tituloReintentar.text = DialogoCap2.Completar(tituloFallo);
        if (textoReintentar != null) textoReintentar.text = DialogoCap2.Completar(textoFallo);
        var txt = botonReintentar != null ? botonReintentar.GetComponentInChildren<TMP_Text>(true) : null;
        if (txt != null) txt.text = textoBotonReintentar;
        reintentar = false;
        StartCoroutine(DialogoCap2.Fundir(medidores, medidores != null ? medidores.alpha : 0f, 0f, 0.25f));   // que no se vean cortados detrás
        panelReintentar.gameObject.SetActive(true);
        StartCoroutine(DialogoCap2.PopSuave(panelReintentar.transform.GetChild(panelReintentar.transform.childCount - 1), 0.7f));
        yield return DialogoCap2.Fundir(panelReintentar, 0f, 1f, 0.35f);
        panelReintentar.blocksRaycasts = true;
        while (!reintentar) yield return null;
        if (botonReintentar != null) yield return DialogoCap2.Rebote(botonReintentar.transform, 0.25f);
        panelReintentar.blocksRaycasts = false;
        // el panel se queda hasta que la pantalla esté en negro (EntrarAImaginacion lo quita)
    }

    // ================================================================ pasada 2: el sendero vacío

    IEnumerator Pasada2()
    {
        yield return CaminarHastaTropezar();
        // silencio: no hay nada más urgente que el tobillo (la cámara se va suave al mismo plano del Ferrari)
        yield return CamaraAlFerrari(1.3f);
        yield return new WaitForSeconds(0.5f);
        // se levanta y sigue cojeando despacio y torpe: el dolor se queda alto
        var anim = D.AnimJugador;
        if (anim != null)
        {
            if (DialogoCap2.TieneParametro(anim, "Walking")) anim.SetBool("Walking", true);
            anim.speed = 0.6f;
            anim.CrossFadeInFixedTime(animCaminar, 0.35f);
        }
        tropezando = false; corriendo = true; torcidoMeta = 0.35f;   // sigue pisando mal
        Vector3 desde = D.Jugador.transform.position, hasta = Suelo(puntoSeguro.position);
        EmpezarPaneo(0.8f);
        float largo = Vector3.Distance(desde, hasta), hecho = 0f, x = 0f;
        Vector3 dirRuta = (hasta - desde).normalized, ladoPaso = Vector3.Cross(Vector3.up, dirRuta);
        while (!PuedeParar(largo - hecho) && x < 20f)
        {
            x += Time.deltaTime;
            // en los últimos metros se va enderezando y el paso se vuelve parejo y tranquilo
            float llegando = Mathf.SmoothStep(0f, 1f, 1f - Mathf.Clamp01((largo - hecho - 0.8f) / 3f));
            pesoCojera = Mathf.MoveTowards(pesoCojera, 1f - llegando, Time.deltaTime / 0.6f);
            torcidoMeta = 0.35f * (1f - llegando);
            // el pie torcido casi no aguanta: lo suelta rápido; con el bueno se demora
            float malo = PisaPieMalo();
            float paso = Mathf.Lerp(pasoPieBueno, pasoPieMalo, malo) * Mathf.Clamp01(x / 0.6f);
            paso = Mathf.Lerp(paso, velocidadAlLlegar * 0.9f / velocidadCaminar, llegando);
            if (anim != null) anim.speed = Mathf.Max(0.45f * Mathf.Clamp01(1f - x), paso);
            hecho += velocidadCaminar * paso * Time.deltaTime;
            float k = Mathf.Clamp01(hecho / largo);
            panK = k;
            // se va un poquito de lado: le cuesta ir derecho
            float ladeo = Mathf.Sin(hecho * 1.1f) * 0.22f * Mathf.Sin(k * Mathf.PI);
            MoverJugador(desde + dirRuta * hecho + ladoPaso * ladeo, dirRuta);
            // cada pisada con el pie torcido sube un poquito el dolor
            dolorMeta = 0.8f + 0.07f * malo;
            dolorPasada2 = Mathf.Max(dolorPasada2, dolorMeta * 0.97f);
            yield return null;
        }
        QuedarTranquilo(dirRuta);
        dolorMeta = 0.8f;
        yield return new WaitForSeconds(2.2f);
    }

    /// Ya casi llegó y justo tiene los pies juntos: es el momento natural para detenerse
    /// (si se para con una pierna estirada, el paso a la postura quieta se ve brusco).
    bool PuedeParar(float falta)
    {
        if (falta > 0.8f) return false;
        if (falta < -1.4f || D.AnimJugador == null) return true;
        var e = D.AnimJugador.GetCurrentAnimatorStateInfo(0);
        if (!e.IsName(animCaminar)) return false;
        float f = Mathf.Repeat(e.normalizedTime, 0.5f);
        return f > 0.4f && f < 0.49f;
    }

    /// Último pasito: la caminata se va mezclando con la postura quieta y el cuerpo avanza solo lo que
    /// todavía mueven las piernas, así nada patina ni se acelera de golpe.
    IEnumerator UltimoPaso(Vector3 dir)
    {
        var anim = D.AnimJugador;
        if (anim == null) yield break;
        float s0 = Mathf.Clamp(anim.speed, 0.4f, 1f), x = 0f;
        anim.CrossFadeInFixedTime(D.animIdleJugador, 0.9f);
        while (x < 2.5f)
        {
            yield return null;
            x += Time.deltaTime;
            bool mezcla = anim.IsInTransition(0);
            if (!mezcla && x > 0.1f) break;
            float w = mezcla ? Mathf.Clamp01(anim.GetAnimatorTransitionInfo(0).normalizedTime) : 0f;
            anim.speed = Mathf.Lerp(s0, 1f, w * w);
            D.Jugador.transform.position += dir * (velocidadCaminar * anim.speed * (1f - w) * Time.deltaTime);
        }
        anim.speed = 1f;
    }

    IEnumerator GirarDespues(float espera)
    {
        yield return new WaitForSeconds(espera);
        GirarHaciaCamara();
    }

    /// Termina de caminar y queda en su postura tranquila, girando despacio hacia nosotros (sin cortes).
    void QuedarTranquilo(Vector3 dir)
    {
        corriendo = false;
        torcidoMeta = 0f;
        var anim = D.AnimJugador;
        if (anim != null && DialogoCap2.TieneParametro(anim, "Walking")) anim.SetBool("Walking", false);
        StartCoroutine(UltimoPaso(dir));
        StartCoroutine(Enderezar());
        StartCoroutine(GirarDespues(0.6f));
    }

    IEnumerator Enderezar()
    {
        while (pesoCojera > 0f && !tropezando) { pesoCojera = Mathf.MoveTowards(pesoCojera, 0f, Time.deltaTime / 0.5f); yield return null; }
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
        bool toco = false;
        for (int i = 1; i < caminoJugador.Length && !toco; i++)
        {
            Vector3 a = D.Jugador.transform.position, b = Suelo(caminoJugador[i].position);
            dirPaso = b - a; dirPaso.y = 0f; dirPaso.Normalize();
            // en el último tramo sigue caminando hasta que el pie encuentra la piedra
            if (i == caminoJugador.Length - 1 && piedra != null) b += dirPaso * 2.5f;
            float dur = Vector3.Distance(a, b) / velocidadCaminar;
            float x = 0f;
            while (x < dur && !toco)
            {
                x += Time.deltaTime;
                MoverJugador(Vector3.Lerp(a, b, Mathf.Clamp01(x / dur)), b - a);
                toco = PieTocaPiedra(dirPaso);
                yield return null;
            }
        }
        if (anim != null && DialogoCap2.TieneParametro(anim, "Walking")) anim.SetBool("Walking", false);

        // la torcedura (misma señal en las dos pasadas): apenas el pie toca la piedra, se va hacia adelante
        yield return PlanoTobillo(dirPaso);
        StartCoroutine(RodarPiedra(dirPaso));
        if (fuenteEfectos != null && clipGolpe != null) fuenteEfectos.PlayOneShot(clipGolpe, 0.25f);
        temblor = 0.25f;
        if (anim != null)
        {
            pieApoyo = null;
            dirTropiezo = dirPaso;
            tropezando = true; pesoPies = 1f;
            // va frenando: recorre justo el pedazo inicioCaida → congelarTropiezoEn
            float tramo = Mathf.Max(0.05f, congelarTropiezoEn - inicioCaida), dur = Mathf.Max(0.1f, duracionTropiezo);
            float hecho = 0f, x = 0f;
            anim.CrossFadeInFixedTime(animTropezar, 0.12f, 0, inicioCaida);
            while (x < dur)
            {
                x += Time.deltaTime;
                float u = Mathf.Clamp01(x / dur), meta = tramo * (1f - Mathf.Pow(1f - u, 1.5f));
                anim.speed = (meta - hecho) / Mathf.Max(0.0001f, Time.deltaTime);
                hecho = meta;
                yield return null;
            }
            anim.speed = 0f;   // se queda inclinado, con el tobillo torcido
        }
        yield return new WaitForSeconds(0.3f);
    }

    /// Corte rápido al pie: pisa la piedra, el tobillo se dobla (crac + destello rojo) y vuelve al plano general.
    IEnumerator PlanoTobillo(Vector3 dir)
    {
        var anim = D.AnimJugador;
        var pie = anim != null ? anim.GetBoneTransform(HumanBodyBones.LeftFoot) : null;
        bool corte = pie != null && duracionPlanoTobillo > 0.05f;
        if (corte)
        {
            anim.speed = 0.06f;   // el paso casi se detiene: toda la atención en el pie
            Vector3 afuera = -Vector3.Cross(Vector3.up, dir);
            Vector3 c = pie.position;
            fijaPos = c + afuera * camaraTobillo.x + Vector3.up * camaraTobillo.y + dir * camaraTobillo.z;
            fijaRot = Quaternion.LookRotation(c + Vector3.up * 0.15f - fijaPos, Vector3.up);
            camaraFija = true;
            D.PonerCamara(fijaPos, fijaRot);
            yield return new WaitForSeconds(0.14f);   // se alcanza a ver el pie llegando a la piedra
        }
        // ¡crac!
        torcidoMeta = 1f; golpeTobillo = 0f;
        if (fuenteEfectos != null && clipCrac != null) fuenteEfectos.PlayOneShot(clipCrac, 0.9f);
        StartCoroutine(DestelloRojo());
        senalMeta = 0.8f;
        dolorMeta = 0.8f;
        temblor = 0.12f;
        if (!corte) yield break;
        yield return new WaitForSeconds(Mathf.Max(0.1f, duracionPlanoTobillo - 0.14f));
        camaraFija = false;
        D.PonerCamara(camPos, camRot);
    }

    void SoltarTobillo()
    {
        pesoTorcido = torcidoMeta = 0f; golpeTobillo = 1f;
        if (brilloTobillo != null) brilloTobillo.enabled = false;
        if (estrellaTobillo != null) estrellaTobillo.enabled = false;
    }

    /// Dobla el pie izquierdo hacia adentro encima de la animación y pinta la señal roja en el tobillo.
    void TorcerTobillo()
    {
        pesoTorcido = Mathf.MoveTowards(pesoTorcido, torcidoMeta, Time.deltaTime / (torcidoMeta > pesoTorcido ? 0.1f : 0.35f));
        golpeTobillo = Mathf.Min(1f, golpeTobillo + Time.deltaTime / 0.45f);
        if (D == null || D.AnimJugador == null) return;
        var pie = D.AnimJugador.GetBoneTransform(HumanBodyBones.LeftFoot);
        if (pie == null) return;
        if (pesoTorcido > 0.001f)
        {
            // si la animación no reescribió el hueso, se parte de la pose de antes (no se acumula el giro)
            if (!pieTocado || pie.localRotation != pieEscrito) pieBase = pie.localRotation;
            pie.localRotation = pieBase;
            pie.rotation = Quaternion.AngleAxis(-anguloTobillo * pesoTorcido, D.Jugador.transform.forward) * pie.rotation;
            pieEscrito = pie.localRotation; pieTocado = true;
        }
        else pieTocado = false;

        // señal roja: late según la «señal del tobillo» del medidor
        bool ver = torcidoMeta > 0f || pesoTorcido > 0.01f || ((seguir || camaraFija) && senal > 0.05f);
        if (D.camara == null || (!ver && brilloTobillo == null)) return;
        if (brilloTobillo == null) CrearSenalTobillo();
        ver &= escenario != null && escenario.activeInHierarchy;
        brilloTobillo.enabled = ver;
        estrellaTobillo.enabled = ver && golpeTobillo < 1f;
        if (!ver) return;
        Transform cam = D.camara.transform;
        Vector3 pos = pie.position + (cam.position - pie.position).normalized * 0.55f;
        float late = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 7f);
        brilloTobillo.transform.SetPositionAndRotation(pos, cam.rotation);
        brilloTobillo.transform.localScale = Vector3.one * (1.15f + 0.2f * late);
        brilloTobillo.color = new Color(1f, 0.2f, 0.16f, Mathf.Clamp01(senal * 1.2f) * (0.36f + 0.24f * late));
        float g = 1f - (1f - golpeTobillo) * (1f - golpeTobillo);
        estrellaTobillo.transform.SetPositionAndRotation(pos, cam.rotation * Quaternion.Euler(0f, 0f, 12f));
        estrellaTobillo.transform.localScale = Vector3.one * Mathf.Lerp(0.7f, 2.1f, g);
        estrellaTobillo.color = new Color(1f, 0.32f, 0.25f, 1f - golpeTobillo * golpeTobillo);
    }

    void CrearSenalTobillo()
    {
        const int n = 128;
        var tb = new Texture2D(n, n, TextureFormat.RGBA32, false); var te = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tb.wrapMode = te.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f, d = Mathf.Sqrt(dx * dx + dy * dy);
                float b = Mathf.Clamp01(1f - d);
                tb.SetPixel(x, y, new Color(1f, 1f, 1f, b * b * (3f - 2f * b)));
                // rayitas alrededor, como el «¡au!» de los cómics
                float sector = Mathf.PI * 2f / 8f, ang = Mathf.Repeat(Mathf.Atan2(dy, dx), sector) - sector * 0.5f;
                float ancho = 0.085f * Mathf.Clamp01((0.98f - d) / 0.45f);
                float raya = d > 0.5f ? Mathf.Clamp01((ancho - Mathf.Abs(ang) * d) * n * 0.35f) : 0f;
                te.SetPixel(x, y, new Color(1f, 1f, 1f, raya));
            }
        tb.Apply(); te.Apply();
        brilloTobillo = NuevoSprite("Brillo Tobillo", tb, 50);
        estrellaTobillo = NuevoSprite("Estrella Tobillo", te, 51);
    }

    SpriteRenderer NuevoSprite(string nombre, Texture2D t, int orden)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), t.width);
        sr.sortingOrder = orden;
        return sr;
    }

    /// ¿La punta de algún pie ya llegó al borde de la piedra?
    bool PieTocaPiedra(Vector3 dir)
    {
        if (piedra == null || D.AnimJugador == null) return false;
        Vector3 lado = Vector3.Cross(Vector3.up, dir);
        float radio = piedra.lossyScale.z * 0.5f;
        foreach (var h in new[] { HumanBodyBones.LeftToes, HumanBodyBones.RightToes })
        {
            var pie = D.AnimJugador.GetBoneTransform(h);
            if (pie == null) continue;
            Vector3 r = piedraPos0 - pie.position; r.y = 0f;
            if (Mathf.Abs(Vector3.Dot(r, lado)) > piedra.lossyScale.x * 0.5f + 0.2f) continue;
            // 0.3 = lo que sobresale la punta del zapato + lo que avanza en un cuadro
            if (Vector3.Dot(r, dir) <= radio + 0.3f) return true;
        }
        return false;
    }

    /// La piedra sale rodando hacia adelante y a un lado (no queda debajo del cuerpo).
    IEnumerator RodarPiedra(Vector3 dir)
    {
        if (piedra == null) yield break;
        Vector3 ruta = dir * 1.6f - Vector3.Cross(Vector3.up, dir) * 2f;
        Vector3 eje = Vector3.Cross(Vector3.up, ruta).normalized;
        float alto = piedraPos0.y - Suelo(piedraPos0).y;
        float x = 0f, dur = 0.8f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur), e = 1f - (1f - k) * (1f - k);
            Vector3 pos = Suelo(piedraPos0 + ruta * e);
            pos.y += alto + Mathf.Abs(Mathf.Sin(e * Mathf.PI * 2f)) * 0.22f * (1f - k);
            piedra.SetPositionAndRotation(pos, Quaternion.AngleAxis(360f * e, eje) * piedraRot0);
            yield return null;
        }
    }

    static readonly HumanBodyBones[] huesosCuerpo =
    {
        HumanBodyBones.LeftToes, HumanBodyBones.RightToes, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg,
        HumanBodyBones.Hips, HumanBodyBones.Chest, HumanBodyBones.Head, HumanBodyBones.LeftHand, HumanBodyBones.RightHand,
    };

    /// Mientras tropieza: el pie que pisa no patina (el cuerpo avanza por encima de él) y el cuerpo baja
    /// hasta el suelo (la animación lo deja flotando). Al levantarse se suelta de a poco.
    void LateUpdate()
    {
        AjustarPies();
        InclinarTronco();
        TorcerTobillo();
    }

    /// Al cojear, el tronco se dobla hacia adelante y se ladea cuando pisa con el pie torcido.
    void InclinarTronco()
    {
        if (D == null || D.AnimJugador == null) return;
        var tronco = D.AnimJugador.GetBoneTransform(HumanBodyBones.Spine);
        if (tronco == null || pesoCojera <= 0.001f) { troncoTocado = false; return; }
        if (!troncoTocado || tronco.localRotation != troncoEscrito) troncoBase = tronco.localRotation;
        tronco.localRotation = troncoBase;
        var t = D.Jugador.transform;
        float malo = PisaPieMalo();
        tronco.rotation = Quaternion.AngleAxis((13f + 13f * malo) * pesoCojera, t.right)
                        * Quaternion.AngleAxis(Mathf.Lerp(-4f, 14f, malo) * pesoCojera, t.forward) * tronco.rotation;
        troncoEscrito = tronco.localRotation; troncoTocado = true;
    }

    /// 1 mientras el pie torcido (izquierdo) carga el peso en la animación de caminar; 0 con el bueno.
    float PisaPieMalo()
    {
        var e = D.AnimJugador.GetCurrentAnimatorStateInfo(0);
        if (!e.IsName(animCaminar)) return 0f;
        float f = Mathf.Repeat(e.normalizedTime, 1f);
        return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.32f, f)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 0.72f, f)));
    }

    void AjustarPies()
    {
        if (!tropezando) pesoPies = Mathf.MoveTowards(pesoPies, 0f, Time.deltaTime / 0.35f);
        pesoPiso = Mathf.MoveTowards(pesoPiso, corriendo ? 1f : 0f, Time.deltaTime / (corriendo ? 0.2f : 0.7f));
        if ((pesoPies <= 0f && pesoPiso <= 0f) || D == null || D.AnimJugador == null) return;
        var izq = D.AnimJugador.GetBoneTransform(HumanBodyBones.LeftToes);
        var der = D.AnimJugador.GetBoneTransform(HumanBodyBones.RightToes);
        if (izq == null || der == null) return;
        var t = D.Jugador.transform;
        if (tropezando)
        {
            // pisa el pie que está más abajo (con un margen para que no cambie a cada rato)
            var bajo = izq.position.y < der.position.y ? izq : der;
            var otro = bajo == izq ? der : izq;
            bool cambia = pieApoyo == null || (pieApoyo != bajo && otro.position.y - bajo.position.y > 0.08f);
            if (!cambia)
            {
                float falta = Vector3.Dot(pieApoyoPos - pieApoyo.position, dirTropiezo);
                if (falta > 0f) t.position += dirTropiezo * falta;
            }
            else pieApoyo = bajo;
            pieApoyoPos = pieApoyo.position;
        }
        float alto = Mathf.Min(izq.position.y, der.position.y) - t.position.y;
        float bajar = (alto - 0.04f) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.15f, 0.35f, alto));
        // la animación de correr herido mete los pies bajo el piso: se sube lo justo
        float subir = Mathf.Max(0f, 0.13f - alto);
        t.position = Suelo(t.position) + Vector3.up * (subir * pesoPiso - bajar * pesoPies);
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
        StartCoroutine(Girar(D.Jugador.transform, Plano(Vector3.Slerp(D.Jugador.transform.forward, aCam.normalized, 0.3f)), 1.8f));
    }

    static IEnumerator Girar(Transform t, Quaternion hasta, float dur)
    {
        Quaternion desde = t.rotation;
        float x = 0f;
        while (x < dur) { x += Time.deltaTime; t.rotation = Quaternion.Slerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / dur)); yield return null; }
    }

    // ================================================================ el Ferrari

    /// La parte del cuerpo que el Ferrari encontraría primero (en el suelo, la cabeza o las manos).
    float FrenteJugadorEnRuta()
    {
        float m = DistanciaEnRuta(D.Jugador.transform.position);
        if (D.AnimJugador != null)
            foreach (var h in huesosCuerpo)
            {
                var b = D.AnimJugador.GetBoneTransform(h);
                if (b != null) m = Mathf.Min(m, DistanciaEnRuta(b.position) - 0.35f);
            }
        return m;
    }

    /// Del centro del carro a la trompa.
    float LargoTrompaFerrari()
    {
        if (ferrari == null) return 3f;
        var mf = ferrari.GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return 5f;
        // el centro del modelo no está en la mitad del carro: se mide hasta la trompa de verdad
        var b = mf.sharedMesh.bounds;
        bool alReves = Mathf.Cos(giroModelo * Mathf.Deg2Rad) < 0f;
        return (alReves ? -b.min.z : b.max.z) * ferrari.lossyScale.z;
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
    IEnumerator CamaraAlFerrari(float dur = -1f)
    {
        if (puntoCamaraFerrari == null) yield break;
        seguir = false;
        camaraFija = false;
        SonidosCap3.Whoosh();
        yield return D.MoverCamara(puntoCamaraFerrari, dur > 0f ? dur : duracionGiroCamara);
        fijaPos = puntoCamaraFerrari.position; fijaRot = puntoCamaraFerrari.rotation;
        camaraFija = true;
    }

    // paneo: la cámara sale del plano del Ferrari y se desliza hacia la derecha al lado del jugador,
    // hasta quedar viéndolo de perfil y de cerca
    bool paneo;
    float panK, panAngulo0, panFuera, panVel, panSuave;
    Vector3 panPos0, panVelPos;
    Quaternion panRot0;
    [Tooltip("Dónde termina la cámara cuando el jugador queda a salvo (se puede mover en Play y se ve en vivo)")]
    public Transform puntoCamaraPerfil;

    void EmpezarPaneo(float suavidad)
    {
        if (D.camara == null || puntoCamaraPerfil == null) return;
        seguir = false;
        if (!camaraFija) { fijaPos = D.camara.transform.position; fijaRot = D.camara.transform.rotation; camaraFija = true; }
        panPos0 = fijaPos; panRot0 = fijaRot;
        panAngulo0 = panFuera = Vector3.SignedAngle(Plana(panRot0 * Vector3.forward), Plana(D.Jugador.transform.position - fijaPos), Vector3.up);
        panVel = panK = 0f; panVelPos = Vector3.zero; panSuave = suavidad;
        paneo = true;
    }

    static Vector3 Plana(Vector3 v) { v.y = 0f; return v; }

    void Panear(float dt)
    {
        float k = Mathf.SmoothStep(0f, 1f, panK);
        fijaPos = Vector3.SmoothDamp(fijaPos, Vector3.Lerp(panPos0, puntoCamaraPerfil.position, k), ref panVelPos, panSuave, Mathf.Infinity, dt);
        // el jugador empieza donde estaba en el cuadro y termina en el centro
        panFuera = Mathf.SmoothDamp(panFuera, Mathf.Lerp(panAngulo0, 0f, k), ref panVel, panSuave, Mathf.Infinity, dt);
        Vector3 a = Plana(D.Jugador.transform.position - fijaPos);
        if (a.sqrMagnitude < 0.01f) return;
        float giro = Quaternion.LookRotation(a).eulerAngles.y - panFuera;
        Vector3 e0 = panRot0.eulerAngles;
        Quaternion meta = Quaternion.Euler(Mathf.LerpAngle(e0.x, puntoCamaraPerfil.eulerAngles.x, k), giro, Mathf.LerpAngle(e0.z, 0f, k));
        meta = Quaternion.Slerp(meta, puntoCamaraPerfil.rotation, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.6f, 1f, panK)));
        fijaRot = Quaternion.Slerp(fijaRot, meta, 1f - Mathf.Exp(-dt * 6f));
    }

    void EmpezarSeguir()
    {
        camaraFija = false; paneo = false;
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
            if (paneo && D.Jugador != null) Panear(Mathf.Min(dt, 0.05f));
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
        foreach (var g in new[] { compColumna1, compColumna2, compPie, compResultado1, compResultado2 }) if (g != null) g.alpha = 0f;
        if (compManito != null) compManito.gameObject.SetActive(false);
        var rt = (RectTransform)tarjetaComparacion.transform;
        if (!compMedida) { compPos0 = rt.anchoredPosition; compEsc0 = rt.localScale.x; compMedida = true; }
        rt.anchoredPosition = compPosGrande; rt.localScale = Vector3.one * compEscalaGrande;
        tarjetaComparacion.gameObject.SetActive(true);
        SonidosCap3.Pop();
        yield return DialogoCap2.Fundir(tarjetaComparacion, 0f, 1f, 0.6f);
        // primero el Ferrari con su resultado; después, el sendero vacío con el suyo
        yield return MostrarColumna(compColumna1, compSenal1, 0.8f, compDolor1, Mathf.Clamp(dolorMinPasada1, 0.1f, 0.3f), compResultado1);
        yield return MostrarColumna(compColumna2, compSenal2, 0.8f, compDolor2, Mathf.Clamp(dolorPasada2, 0.7f, 0.9f), compResultado2);
        yield return Manito(null);
        yield return DialogoCap2.Fundir(compPie, 0f, 1f, 0.7f);
        yield return new WaitForSeconds(compPausa);
        // sube y se achica para dejarle espacio al guía
        float x = 0f;
        while (x < 0.8f)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / 0.8f);
            rt.anchoredPosition = Vector2.Lerp(compPosGrande, compPos0, k);
            rt.localScale = Vector3.one * Mathf.Lerp(compEscalaGrande, compEsc0, k);
            yield return null;
        }
    }

    bool compMedida;
    Vector2 compPos0;
    float compEsc0;

    IEnumerator MostrarColumna(CanvasGroup columna, Image senalB, float vSenal, Image dolorB, float vDolor, CanvasGroup resultado)
    {
        yield return DialogoCap2.Fundir(columna, 0f, 1f, 0.6f);
        yield return new WaitForSeconds(0.3f);
        yield return LlenarBarra(senalB, vSenal, 1.1f);
        yield return new WaitForSeconds(0.5f);
        // la manito va a la barra del dolor y la señala mientras se llena
        yield return Manito(dolorB != null ? dolorB.transform.parent as RectTransform : null);
        yield return LlenarBarra(dolorB, vDolor, 1.3f);
        yield return new WaitForSeconds(0.25f);
        SonidosCap3.Pop();
        if (resultado != null) StartCoroutine(DialogoCap2.PopSuave(resultado.transform, 0.5f));
        yield return DialogoCap2.Fundir(resultado, 0f, 1f, 0.4f);
        yield return new WaitForSeconds(compPausa);
    }

    Coroutine manitoVa;

    /// Lleva la manito a la barra (null = se desvanece). Señala siempre desde el borde de afuera de la
    /// tarjeta (la mitad izquierda, desde la izquierda) para no tapar la otra mitad. Se queda dando toquecitos.
    IEnumerator Manito(RectTransform barra)
    {
        if (compManito == null) yield break;
        var img = compManito.GetComponent<Graphic>();
        if (manitoVa != null) { StopCoroutine(manitoVa); manitoVa = null; }
        // si ya estaba en la otra mitad, se desvanece allí (no cruza por encima de la tarjeta)
        if (compManito.gameObject.activeSelf)
        {
            Vector2 p = compManito.anchoredPosition;
            yield return MoverManito(img, p, p, 1f, 0f, 0.35f);
            compManito.gameObject.SetActive(false);
        }
        if (barra == null) yield break;
        var tarjeta = (RectTransform)compManito.parent;
        bool izquierda = tarjeta.InverseTransformPoint(barra.TransformPoint(barra.rect.center)).x < 0f;
        float lado = izquierda ? -1f : 1f;
        Vector2 punta = tarjeta.InverseTransformPoint(barra.TransformPoint(new Vector3(izquierda ? barra.rect.xMin : barra.rect.xMax, barra.rect.center.y)));
        Vector2 hasta = punta + new Vector2(lado * (compManito.rect.height * 0.5f + 4f), 0f);
        compManito.localRotation = Quaternion.Euler(0f, 0f, -90f * lado);
        compManito.localScale = new Vector3(lado, 1f, 1f);
        compManito.gameObject.SetActive(true);
        yield return MoverManito(img, hasta + new Vector2(lado * 25f, 0f), hasta, 0f, 1f, 0.5f);
        manitoVa = StartCoroutine(ToquecitosManito(hasta, lado));
    }

    IEnumerator MoverManito(Graphic img, Vector2 desde, Vector2 hasta, float a0, float a1, float dur)
    {
        float x = 0f;
        while (x < dur)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / dur);
            compManito.anchoredPosition = Vector2.Lerp(desde, hasta, k);
            if (img != null) { var c = img.color; c.a = Mathf.Lerp(a0, a1, k); img.color = c; }
            yield return null;
            x += Time.deltaTime;
        }
        compManito.anchoredPosition = hasta;
        if (img != null) { var c = img.color; c.a = a1; img.color = c; }
    }

    IEnumerator ToquecitosManito(Vector2 pos, float lado)
    {
        float x = 0f;
        while (true)
        {
            x += Time.deltaTime;
            compManito.anchoredPosition = pos + Vector2.right * (lado * 7f * (0.5f - 0.5f * Mathf.Cos(x * 4f)));
            yield return null;
        }
    }

    static IEnumerator LlenarBarra(Image im, float hasta, float dur)
    {
        if (im == null) yield break;
        float x = 0f;
        while (x < dur) { x += Time.deltaTime; Barra(im, hasta * Mathf.SmoothStep(0f, 1f, x / dur)); yield return null; }
        Barra(im, hasta);
    }

    IEnumerator MostrarBanner()
    {
        if (bannerFrase == null) { yield return D.Guia(fraseCierre); yield break; }
        if (textoBanner != null) textoBanner.text = fraseCierre;
        ((RectTransform)bannerFrase.transform).anchoredPosition = posBanner;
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

        // crac del tobillo: tres chasquidos secos muy seguidos
        int nc = (int)(f * 0.22f); var cr = new float[nc];
        foreach (var golpe in new[] { new Vector2(0f, 0.55f), new Vector2(0.028f, 0.9f), new Vector2(0.06f, 0.4f) })
            for (int i = (int)(golpe.x * f); i < nc; i++)
            {
                float t = i / (float)f - golpe.x;
                cr[i] += golpe.y * ((float)(rnd.NextDouble() * 2.0 - 1.0) * 0.6f * Mathf.Exp(-t * 260f)
                       + 0.5f * Mathf.Sin(2f * Mathf.PI * 950f * t) * Mathf.Exp(-t * 130f)
                       + 0.4f * Mathf.Sin(2f * Mathf.PI * 190f * t) * Mathf.Exp(-t * 45f));
            }
        for (int i = 0; i < nc; i++) cr[i] = Mathf.Clamp(cr[i], -0.95f, 0.95f);
        clipCrac = AudioClip.Create("Crac tobillo", nc, 1, f, false); clipCrac.SetData(cr, 0);

        fuenteMotor = gameObject.AddComponent<AudioSource>();
        fuenteMotor.clip = clipMotor; fuenteMotor.loop = true; fuenteMotor.playOnAwake = false; fuenteMotor.spatialBlend = 0f;
        fuenteEfectos = gameObject.AddComponent<AudioSource>();
        fuenteEfectos.playOnAwake = false; fuenteEfectos.spatialBlend = 0f;
    }
}
