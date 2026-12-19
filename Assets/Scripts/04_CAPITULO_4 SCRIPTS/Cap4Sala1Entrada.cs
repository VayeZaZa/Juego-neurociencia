using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

/// <summary>
/// Capítulo 4 · Sala 1 «La entrada». Cae una hojita y la alarmita se asusta. El jugador dice qué cree que le pasa
/// a la casa y prueba el volumen con el Dial: alto (hoja), apagado (humo) y medio (gato y humo).
/// Termina cuando lo deja en medio; la perilla se devuelve sola y suben por el camino de luz.
/// </summary>
public class Cap4Sala1Entrada : MonoBehaviour
{
    [Header("Escena")]
    public GameObject escenario;
    public Light luz;
    public Transform puntoPersonajes;
    [Tooltip("Desde dónde entran caminando (al lado de la cámara)")]
    public Transform inicioCaminata;
    public Vector3 separacion = new Vector3(1.9f, 0f, 0f);
    public Transform puntoCamaraInicio, puntoCamaraGeneral, puntoCamaraPregunta, puntoCamaraJuego;
    [Tooltip("Plano de cerca para ver qué pasa después de mover el Dial")]
    public Transform puntoCamaraReaccion;
    [Tooltip("Cerquita de la alarmita: se le ve la cara cuando el volumen se vuelve a subir solo")]
    public Transform puntoCamaraSubida;
    [Tooltip("Plano puesto por Vale para «Algo le está subiendo el volumen…»")]
    public Transform puntoCamaraBuscar;
    public float velocidadCaminata = 3.4f;

    [Header("Alarmita")]
    [Tooltip("Qué tan rápido corre mientras grita (más bajo = más despacio y dura más)")]
    public float velocidadCarrera = 6.5f;
    [Tooltip("Segundos por letra cuando ella habla (más alto = más despacio)")]
    public float velocidadLetraAlarma = 0.085f;
    [Tooltip("La etiqueta roja con su nombre, en el cuadro de diálogo")]
    public GameObject etiquetaAlarma;
    [Tooltip("Partes del cuarto que se mecen juntas cuando la casa tiembla")]
    public Transform[] paredes;
    public AlarmitaCap4 alarmita;
    public Transform puntoAlarmita;
    [Tooltip("Por dónde corre asustada al caer la hoja")]
    public Transform[] carrera;
    [Tooltip("Losas del camino de luz, en orden")]
    public Transform[] losas;

    [Header("Lo que la puede despertar")]
    public Transform hoja;
    public float alturaHoja = 13f;
    [Tooltip("Dónde cae: sobre la alfombra")]
    public Transform puntoHoja;
    [Tooltip("Altura de la alfombra: la hoja nunca baja de ahí")]
    public float alturaAlfombra = 1.02f;
    public GatoCap4 gatito;
    public Transform gatoDesde, gatoHasta;
    public ParticleSystem humo;
    public Transform salidaHumo;
    public Transform tostador, pan;
    public AudioClip sonidoTostador;
    [Range(0f, 1f)] public float volumenTostador = 0.5f;
    [Tooltip("Cómo se va tiñendo el pan mientras se quema")]
    public Color panQuemado = new Color(0.36f, 0.27f, 0.27f);
    [Tooltip("Cosas del cuarto que tiemblan cuando la hojita la asusta")]
    public Transform[] muebles;
    [Tooltip("Onda que se abre en el piso donde cae la hoja")]
    public Renderer ondaPiso;
    public NeuronasCap4 neuronas;
    public AudioClip sonidoTemblor;

    [Header("La escapada")]
    [Tooltip("Escalones, de abajo hacia arriba: salen de la pared")]
    public Transform[] escalones;
    [Tooltip("Ya adentro de la puertita alta")]
    public Transform puertaAlta;
    [Tooltip("Dónde va la cámara respecto a la alarmita: corriendo por el piso y al llegar a la puertita")]
    public Vector3 camaraDetras = new Vector3(14f, 6f, 13f), camaraPuerta = new Vector3(21f, 7f, 9f);
    public Color colorPuerta = new Color(0.98f, 0.855f, 0.675f);

    [Header("Dial (el mismo del capítulo 3)")]
    public CanvasGroup grupoDial;
    public RectTransform perilla;
    public RectTransform manito;
    [Tooltip("Ángulo de «apagado» (a la izquierda). «Alto» es el mismo, a la derecha")]
    public float anguloMax = 60f;
    public float radioManito = 104f;

    [Header("Notita y letrero")]
    public CanvasGroup notita;
    public TMP_Text textoNotita;
    public CanvasGroup letrero;
    public TMP_Text textoLetrero;

    [Header("Sonido")]
    public AudioClip musica;

    [Header("Frases")]
    public string gritoAlarmita = "¡Aaah! ¡Peligro, peligro!";
    public string fraseHoja = "Tranquila... era solo una hoja.";
    public string pregunta = "¿Qué crees que le pasa a esta casa?";
    public string opcionA = "Reacciona demasiado.";
    public string opcionB = "Debe estar muy dañada.";
    [TextArea] public string respuestaA = "Buena observación. Parece que tiene el volumen muy alto.";
    [TextArea] public string respuestaB = "No vayamos tan rápido. Una alarma muy sensible puede sonar fuerte sin que haya un gran daño.";
    [TextArea] public string fraseNotita = "Dejemos tu respuesta en esta notita. Al final la miramos.";
    [TextArea] public string fraseDial = "Usa tu Dial. Gira la perilla y mira qué la despierta.";
    public string fraseAlto = "¡Uy! Hasta una hoja la asusta.";
    public string fraseApagado = "Mmm... así tampoco. No avisó del humo. Prueba dejarla en medio.";
    public string fraseMedio = "¡Eso! La hoja y el gatito no eran peligro, por eso no sonó.";
    public string fraseMedio2 = "El humo sí importa. ¡Ahora avisa cuando debe!";
    public string fraseSeSubio = "¡Ay! ¡Se volvió a subir! ¡Peligro! ¡Peligro!";
    public string fraseBuscar = "Algo le está subiendo el volumen. ¡Vamos a buscarlo!";
    public string fraseSeVa = "¡Se va! ¡Sigámosla!";
    public string fraseLetrero = "Con el volumen muy alto, cualquier roce suena.";

    [Header("Al terminar (Sala 2)")]
    public UnityEvent alTerminar;

    public const string ClaveCreencia = "Cap4_Creencia";          // 1 = reacciona demasiado, 2 = está dañada
    public const string ClaveCompletada = "Cap4_Sala1_Completada";

    enum Nivel { Apagado, Medio, Alto }

    DialogoCap2 D => DialogoCap2.I;
    float angulo, anguloPrevio;
    bool enDial, girando;
    Vector3 escalaHoja;
    Transform dibujoHoja;
    Vector3[] puntasHoja;

    void Awake()
    {
        escalaHoja = hoja.localScale;
        var malla = hoja.GetComponentInChildren<MeshFilter>(true);
        dibujoHoja = malla.transform;
        puntasHoja = malla.sharedMesh.vertices;
        ondaPiso.gameObject.SetActive(false);
        humo.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        foreach (var e in escalones) e.gameObject.SetActive(false);
        foreach (var l in losas) l.gameObject.SetActive(false);
        hoja.gameObject.SetActive(false);
        gatito.gameObject.SetActive(false);
        foreach (var g in new[] { grupoDial, notita, letrero }) { g.alpha = 0f; g.gameObject.SetActive(false); }
        manito.gameObject.SetActive(false);
        escenario.SetActive(false);   // se enciende al empezar (cada lugar tiene su propia luz)
    }

    bool yaAdentro;

    /// <summary>Enciende el cuarto mientras la cámara todavía viene de afuera (la luz la pone la llegada).</summary>
    public void PrepararAdentro()
    {
        yaAdentro = true;
        luz.enabled = false;
        escenario.SetActive(true);
        alarmita.gameObject.SetActive(true);
        alarmita.transform.SetPositionAndRotation(puntoAlarmita.position, puntoAlarmita.rotation);
    }

    public void Empezar() => StartCoroutine(Secuencia());

    IEnumerator Secuencia()
    {
        if (!yaAdentro) CinematicaDescensoCap3.Musica(musica);   // si vienen de afuera, entran en silencio
        D.UsarPlanos(null);
        // 1. entran. Si vienen de la llegada, la cámara ya está cruzando la puerta: siguen de largo, sin negro
        if (yaAdentro)
        {
            luz.enabled = true;
            Vector3 lado = puntoPersonajes.rotation * separacion, atras = inicioCaminata.position - puntoPersonajes.position;
            Vector3 j = puntoPersonajes.position - lado, g = puntoPersonajes.position + lado;
            yield return D.CaminarJuntos(j + atras, j, g + atras, g, velocidadCaminata);
            // quedan los dos de espaldas, apenas girados hacia ella
            Vector3 fondo = alarmita.transform.position + puntoPersonajes.forward * 32f;
            StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, fondo));
            yield return Cap4Comun.Mirar(D.guia, fondo);
        }
        else
        {
            yield return D.CambiarEscena(() =>
            {
                escenario.SetActive(true);
                D.PonerCamara(puntoCamaraInicio);
                alarmita.transform.SetPositionAndRotation(puntoAlarmita.position, puntoAlarmita.rotation);
                D.ColocarPersonajes(puntoPersonajes, separacion, alarmita.transform, alarmita.transform);
            });
            yield return new WaitForSeconds(0.8f);
            yield return D.MoverCamara(puntoCamaraGeneral, 3.2f);
        }

        // 2. cae una hojita: para ella es como si temblara todo, y sale corriendo
        D.guiaNosMira = false;   // está de espaldas: que no tuerza la cabeza hacia la cámara
        yield return CaerHoja();
        StartCoroutine(Temblar());
        StartCoroutine(alarmita.Sonar(3.4f));
        yield return new WaitForSeconds(0.7f);
        yield return GritarCorriendo(gritoAlarmita);   // corre en círculos gritando y frena delante del guía
        alarmita.mirada = hoja;                        // «¿una hoja?»
        if (yaAdentro) CinematicaDescensoCap3.Musica(musica);   // pasó el susto: la música vuelve suave
        yield return D.Guia(fraseHoja);
        alarmita.mirada = null;   // la hoja se queda ahí, en la alfombra
        yield return D.OcultarDialogo();

        // 3. qué cree el jugador; queda en la notita para el cierre
        // estaban de espaldas mirándola: ahora se voltean juntos, suave, para verse y vernos (el guía por su derecha)
        yield return D.Encarar(1.6f, puntoCamaraGeneral, true);
        D.guiaNosMira = true;
        D.UsarPlanos(puntoCamaraGeneral);
        yield return D.PlanoPregunta(puntoCamaraPregunta);
        yield return D.Guia(pregunta);
        yield return D.Preguntar(pregunta, opcionA, opcionB);
        Progreso.GuardarNumero(ClaveCreencia, D.Respuesta + 1);
        yield return D.Guia(D.Respuesta == 0 ? respuestaA : respuestaB);
        textoNotita.text = "Tu respuesta:\n" + (D.Respuesta == 0 ? opcionA : opcionB);
        SonidosCap3.Pop();
        StartCoroutine(DialogoCap2.PopSuave(notita.transform, 0.7f));
        yield return DialogoCap2.Fundir(notita, 0f, 1f, 0.5f);
        yield return D.Guia(fraseNotita);
        StartCoroutine(Cap4Comun.Apagar(notita, 0.6f));

        // 4. el Dial: lo presenta desde aquí, y la cámara se mueve justo cuando el Dial va a salir
        yield return D.Guia(fraseDial);
        D.UsarPlanos(null);
        yield return D.OcultarDialogo();
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, alarmita.transform.position));
        StartCoroutine(Cap4Comun.Mirar(D.guia, alarmita.transform.position));
        StartCoroutine(alarmita.Mirar(puntoCamaraReaccion.position, 1f));   // de frente, para verle la carita
        yield return D.MoverCamara(puntoCamaraJuego, 2f);
        yield return JugarDial();

        // 5. la perilla se devuelve sola: de cerca, para ver cómo le cambia la carita
        yield return SubirseSola();
        yield return D.OcultarDialogo();
        yield return Cap4Comun.MostrarLetrero(letrero, textoLetrero, fraseLetrero);
        Progreso.Marcar(ClaveCompletada);
        if (puntoCamaraBuscar != null) StartCoroutine(D.MoverCamara(puntoCamaraBuscar, 2f));   // se va suave al plano mientras habla
        yield return D.Guia(fraseBuscar);
        yield return D.OcultarDialogo();

        yield return Escapar();
        alTerminar?.Invoke();
    }

    IEnumerator SubirseSola()
    {
        StartCoroutine(alarmita.Mirar(puntoCamaraSubida.position, 1f));
        yield return D.MoverCamara(puntoCamaraSubida, 1.8f);
        yield return MostrarDial(true);
        yield return new WaitForSeconds(0.8f);
        yield return GirarSola(-anguloMax, 1.8f);
        alarmita.Animar(AlarmitaCap4.Animo.Asustada);
        yield return alarmita.Sonar(1.3f);
        yield return MostrarDial(false);
        float letra = D.velocidadEscritura;
        D.velocidadEscritura = velocidadLetraAlarma;
        yield return D.HablaVoz("Alarma", fraseSeSubio, etiquetaAlarma);
        D.velocidadEscritura = letra;
        yield return D.MoverCamara(puntoCamaraJuego, 1.8f);
    }

    // ---------------------------------------------------------------- el juego del Dial

    IEnumerator JugarDial()
    {
        Nivel actual = Nivel.Alto;
        angulo = -anguloMax;
        AplicarPerilla();
        const bool conManito = true;
        while (true)
        {
            yield return MostrarDial(true);
            Nivel nuevo = actual;
            while (nuevo == actual)      // hasta que la deje en otra marca
            {
                yield return EsperarGiro(conManito);
                nuevo = angulo > anguloMax * 0.5f ? Nivel.Apagado : angulo < -anguloMax * 0.5f ? Nivel.Alto : Nivel.Medio;
                yield return GirarSola(nuevo == Nivel.Apagado ? anguloMax : nuevo == Nivel.Alto ? -anguloMax : 0f, 0.25f);
            }
            actual = nuevo;
            SonidosCap3.Click();
            // se va el Dial y la cámara se acerca a ver qué pasa
            yield return new WaitForSeconds(0.3f);
            StartCoroutine(MostrarDial(false));
            yield return D.MoverCamara(puntoCamaraReaccion, 1.6f);
            if (actual == Nivel.Alto)
            {
                alarmita.Animar(AlarmitaCap4.Animo.Asustada);
                yield return CaerHoja();
                StartCoroutine(Temblar());
                yield return alarmita.Sonar(1.6f);
                yield return D.GuiaYSigue(fraseAlto);
            }
            else if (actual == Nivel.Apagado)
            {
                alarmita.Animar(AlarmitaCap4.Animo.Apagada);
                yield return new WaitForSeconds(0.6f);
                yield return Humear(6f);      // sale humo y ella ni se entera
                yield return D.GuiaYSigue(fraseApagado);
            }
            else
            {
                alarmita.Animar(AlarmitaCap4.Animo.Contenta);
                yield return new WaitForSeconds(0.5f);
                yield return CaerHoja();        // la misma hoja: ahora no tiembla nada, y ahí se queda
                yield return new WaitForSeconds(1.2f);
                yield return PasarGato();       // el gato tampoco la asusta
                StartCoroutine(Humear(7f));   // el humo sí importa: se enciende y avisa
                yield return new WaitForSeconds(1f);
                alarmita.mirada = salidaHumo;
                alarmita.sorprendida = true;    // «¡oh!», pero contenta: avisa sin asustarse
                yield return new WaitForSeconds(1.6f);
                yield return alarmita.Sonar(2.2f, 0.45f);
                yield return new WaitForSeconds(1.4f);
                alarmita.mirada = null;
                alarmita.sorprendida = false;   // pasó el humo: vuelve a sonreír
                SonidosCap3.Campanita();
                yield return D.GuiaYSigue(fraseMedio);
                yield return D.GuiaYSigue(fraseMedio2);
                yield return D.OcultarDialogo();
                yield break;
            }
            yield return D.OcultarDialogo();
            yield return D.MoverCamara(puntoCamaraJuego, 1.4f);
        }
    }

    IEnumerator MostrarDial(bool mostrar)
    {
        if (grupoDial.gameObject.activeSelf == mostrar) yield break;
        grupoDial.gameObject.SetActive(true);
        grupoDial.blocksRaycasts = false;
        yield return DialogoCap2.Fundir(grupoDial, mostrar ? 0f : 1f, mostrar ? 1f : 0f, 0.5f);
        if (!mostrar) grupoDial.gameObject.SetActive(false);
    }

    /// Espera a que el jugador gire la perilla y la suelte. La manito va desde donde está la perilla hasta «medio», espera un poquito y repite.
    IEnumerator EsperarGiro(bool conManito)
    {
        manito.gameObject.SetActive(conManito);
        manito.localScale = new Vector3(angulo < 0f ? -1f : 1f, 1f, 1f);   // la flechita apunta hacia donde hay que girar
        float tiempo = 0f;
        girando = false;
        enDial = true;
        while (enDial)
        {
            ActualizarDial();
            if (girando) manito.gameObject.SetActive(false);
            if (manito.gameObject.activeSelf)
            {
                tiempo += Time.deltaTime;
                float a = Mathf.Lerp(angulo, 0f, Mathf.SmoothStep(0f, 1f, Mathf.Repeat(tiempo, 2.1f) / 1.8f)) * Mathf.Deg2Rad;
                manito.anchoredPosition = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)) * radioManito;
            }
            yield return null;
        }
        manito.gameObject.SetActive(false);
    }

    void ActualizarDial()
    {
        var puntero = Pointer.current;
        if (puntero == null) return;
        var lienzo = grupoDial.GetComponentInParent<Canvas>().rootCanvas;
        Camera camUI = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
        Vector2 pos = puntero.position.ReadValue();
        Vector2 centro = RectTransformUtility.WorldToScreenPoint(camUI, perilla.position);
        float a = Mathf.Atan2(pos.y - centro.y, pos.x - centro.x) * Mathf.Rad2Deg - 90f;   // 0 = arriba, positivo = izquierda
        if (!girando)
        {
            if (puntero.press.wasPressedThisFrame && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)grupoDial.transform, pos, camUI))
            {
                girando = true;
                anguloPrevio = a;
            }
            return;
        }
        if (puntero.press.isPressed)
        {
            angulo = Mathf.Clamp(angulo + Mathf.DeltaAngle(anguloPrevio, a), -anguloMax, anguloMax);
            anguloPrevio = a;
            AplicarPerilla();
        }
        else { girando = false; enDial = false; }
    }

    IEnumerator GirarSola(float hasta, float duracion)
    {
        float desde = angulo, x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            angulo = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / duracion));
            AplicarPerilla();
            yield return null;
        }
        angulo = hasta;
        AplicarPerilla();
    }

    void AplicarPerilla() => perilla.localEulerAngles = new Vector3(0f, 0f, angulo);

    // ---------------------------------------------------------------- hoja, gato y humo

    /// Corre asustada en círculos mientras habla; cuando termina de hablar, frena en su sitio y mira al guía.
    IEnumerator GritarCorriendo(string frase)
    {
        bool dijo = false;
        float letra = D.velocidadEscritura;
        D.velocidadEscritura = velocidadLetraAlarma;
        StartCoroutine(Cap4Comun.Hacer(D.HablaVozYSigue("Alarma", frase, etiquetaAlarma), () => dijo = true));
        var puntos = new Vector3[carrera.Length];
        for (int i = 0; i < carrera.Length; i++) puntos[i] = carrera[i].position;
        yield return alarmita.Correr(puntos, velocidadCarrera, D.guia.position);
        while (!dijo) yield return null;
        D.velocidadEscritura = letra;
        yield return new WaitForSeconds(0.4f);
    }

    /// La hoja baja meciéndose y queda sobre la alfombra, al lado de la alarmita, que la sigue con los ojos.
    IEnumerator CaerHoja()
    {
        Vector3 suelo = puntoHoja.position;
        alarmita.mirada = hoja;
        if (hoja.gameObject.activeSelf)
        {
            // ya estaba en la alfombra: un vientico la levanta y vuelve a caer
            SonidosCap3.Whoosh();
            Vector3 abajo = hoja.position; Quaternion giro = hoja.rotation, derecha = Quaternion.Euler(10f, 10f, 0f);
            for (float y = 0f; y < 1.3f; y += Time.deltaTime)
            {
                float q = Mathf.SmoothStep(0f, 1f, y / 1.3f);
                hoja.position = Vector3.Lerp(abajo, suelo + Vector3.up * alturaHoja, q) + Vector3.right * Mathf.Sin(q * Mathf.PI * 2f) * 1.6f;
                hoja.rotation = Quaternion.Slerp(giro, derecha, q) * Quaternion.Euler(0f, 0f, Mathf.Sin(q * Mathf.PI * 2f) * 25f);
                ApoyarHoja();
                yield return null;
            }
        }
        hoja.localScale = escalaHoja;
        hoja.position = suelo + Vector3.up * alturaHoja;
        hoja.gameObject.SetActive(true);
        float x = 0f;
        const float dur = 2.6f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur), vaiven = Mathf.Sin(k * Mathf.PI * 3f) * (1f - k);
            hoja.position = suelo + new Vector3(vaiven * 2.2f, alturaHoja * (1f - k), 0f);
            hoja.rotation = Quaternion.Euler(Mathf.Lerp(10f, 76f, k), Mathf.Lerp(10f, 205f, k), vaiven * 45f);
            ApoyarHoja();
            yield return null;
        }
        alarmita.mirada = null;
    }

    /// Si alguna punta quedaría metida en la alfombra, sube la hoja lo justo para que se apoye encima.
    void ApoyarHoja()
    {
        float abajo = float.MaxValue;
        foreach (var v in puntasHoja) abajo = Mathf.Min(abajo, dibujoHoja.TransformPoint(v).y);
        if (abajo < alturaAlfombra) hoja.position += Vector3.up * (alturaAlfombra - abajo);
    }

    /// Con el volumen alto, una hojita se siente como un temblor: la onda sale de la hoja y mueve las cosas del cuarto.
    IEnumerator Temblar(float fuerza = 1f)
    {
        CinematicaDescensoCap3.Sonido(sonidoTemblor, 0.7f * fuerza);
        int n = muebles.Length;
        var pos = new Vector3[n]; var rot = new Quaternion[n]; var espera = new float[n];
        for (int i = 0; i < n; i++)
        {
            pos[i] = muebles[i].localPosition; rot[i] = muebles[i].localRotation;
            espera[i] = Vector3.Distance(muebles[i].position, hoja.position) / 90f;
        }
        int m = paredes.Length;
        var posPared = new Vector3[m]; var rotPared = new Quaternion[m];
        for (int i = 0; i < m; i++) { posPared[i] = paredes[i].localPosition; rotPared[i] = paredes[i].localRotation; }
        Quaternion hoja0 = hoja.rotation;
        Vector3 hojaPos = hoja.position;
        ondaPiso.transform.position = new Vector3(hoja.position.x, escenario.transform.position.y + 0.45f, hoja.position.z);
        ondaPiso.gameObject.SetActive(true);
        var bloque = new MaterialPropertyBlock();
        Color c = alarmita.aroFuerte;
        const float dur = 3f;
        neuronas.agitar = 1f;
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            for (int i = 0; i < n; i++)
            {
                float q = Mathf.Clamp01((x - espera[i]) / 2.4f), e = q > 0f ? (1f - q) * (1f - q) * fuerza : 0f;
                muebles[i].localPosition = pos[i] + Vector3.up * Mathf.Abs(Mathf.Sin(x * 17f + i)) * 0.6f * e;
                muebles[i].localRotation = rot[i] * Quaternion.Euler(Mathf.Sin(x * 23f + i * 2f) * 1.4f * e, 0f, Mathf.Sin(x * 26f + i) * 3f * e);
            }
            float k = x / dur, fza = fuerza * Mathf.Clamp01(x / 0.15f) * (1f - k) * (1f - k);
            D.sacudida = fza;
            // toda la casa se mece de lado a lado
            for (int i = 0; i < m; i++)
            {
                paredes[i].localPosition = posPared[i] + Vector3.right * Mathf.Sin(x * 15f) * 0.3f * fza;
                paredes[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(x * 13f + 1f) * 0.55f * fza) * rotPared[i];
            }
            hoja.rotation = hoja0 * Quaternion.Euler(0f, 0f, Mathf.Sin(x * 34f) * 7f * (1f - k));
            hoja.position = hojaPos;
            ApoyarHoja();
            ondaPiso.transform.localScale = Vector3.one * Mathf.Lerp(2f, 24f, 1f - (1f - k) * (1f - k));
            c.a = 0.6f * (1f - k) * Mathf.Clamp01(x / 0.1f);
            bloque.SetColor("_BaseColor", c);
            ondaPiso.SetPropertyBlock(bloque);
            yield return null;
        }
        for (int i = 0; i < n; i++) { muebles[i].localPosition = pos[i]; muebles[i].localRotation = rot[i]; }
        for (int i = 0; i < m; i++) { paredes[i].localPosition = posPared[i]; paredes[i].localRotation = rotPared[i]; }
        D.sacudida = 0f;
        hoja.SetPositionAndRotation(hojaPos, hoja0);
        neuronas.agitar = 0f;
        ondaPiso.gameObject.SetActive(false);
    }

    /// Llega caminando, maúlla y se acuesta feliz. Ella solo lo mira.
    IEnumerator PasarGato()
    {
        alarmita.mirada = gatito.cabeza;
        yield return gatito.Caminar(gatoDesde.position, gatoHasta.position, 11.5f);
        yield return gatito.Girar(Vector3.Lerp(alarmita.transform.position, D.camara.transform.position, 0.6f), 1f);
        yield return gatito.Maullar();
        yield return gatito.Acostarse(2.2f);
        yield return new WaitForSeconds(1.4f);
        alarmita.mirada = null;
    }

    /// El pan se quema: chisporrotea, se oscurece y suelta humo mientras brinca.
    IEnumerator Humear(float segundos)
    {
        float x = 0f;
        Quaternion tostadorBase = tostador.localRotation;
        Vector3 panBase = pan.localPosition;
        var dibujoPan = pan.GetComponent<Renderer>();
        var tinte = new MaterialPropertyBlock();
        Color claro = dibujoPan.sharedMaterial.GetColor("_BaseColor");
        CinematicaDescensoCap3.Sonido(sonidoTostador, volumenTostador);
        humo.Play();
        while (x < segundos)
        {
            x += Time.deltaTime;
            float borde = Mathf.Clamp01(Mathf.Min(x / 0.6f, (segundos - x) / 0.6f));
            tostador.localRotation = tostadorBase * Quaternion.Euler(0f, 0f, Mathf.Sin(x * 31f) * 1.1f * borde);
            pan.localPosition = panBase + Vector3.up * (0.9f * Mathf.Sin(Mathf.Clamp01(x / 0.5f) * Mathf.PI) + Mathf.Abs(Mathf.Sin(x * 15f)) * 0.12f * borde);
            tinte.SetColor("_BaseColor", Color.Lerp(claro, panQuemado, Mathf.SmoothStep(0f, 1f, x / 2.5f)));
            dibujoPan.SetPropertyBlock(tinte);
            yield return null;
        }
        humo.Stop(true, ParticleSystemStopBehavior.StopEmitting);   // lo que queda se va disolviendo solo
        tostador.localRotation = tostadorBase; pan.localPosition = panBase;
        for (float y = 0f; y < 1.5f; y += Time.deltaTime)   // el pan vuelve a su color sin que se note
        {
            tinte.SetColor("_BaseColor", Color.Lerp(panQuemado, claro, y / 1.5f));
            dibujoPan.SetPropertyBlock(tinte);
            yield return null;
        }
        dibujoPan.SetPropertyBlock(null);
    }

    // ---------------------------------------------------------------- la escapada

    /// La alarmita sale corriendo, de la pared salen escalones y se va por la puertita alta. Los dos se quedan mirándola y la cámara es la que la persigue.
    IEnumerator Escapar()
    {
        bool escapo = false;
        StartCoroutine(SacarEscalones());
        yield return alarmita.Sonar(0.8f);
        StartCoroutine(Cap4Comun.Hacer(Huir(), () => escapo = true));
        StartCoroutine(DecirSeVa());
        D.camaraLibre = true;      // desde aquí la cámara va detrás de ella
        Transform camara = D.camara.transform;
        Vector3 vel = Vector3.zero, mira = alarmita.transform.position + Vector3.up * 4.5f, velMira = Vector3.zero;
        float arranque = 0f, salida = 0f, altoPiso = alarmita.transform.position.y, altoPuerta = puertaAlta.position.y;
        var tapa = D.fundidoNegro.GetComponent<UnityEngine.UI.Image>();
        Color antes = tapa.color;
        Quaternion rot0 = camara.rotation;
        while (salida < 2.6f)
        {
            float dt = Time.deltaTime;
            arranque += dt;
            if (arranque < 1.6f) { GirarHaciaElla(D.Jugador.transform); GirarHaciaElla(D.guia); }
            float sube = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(altoPiso, altoPuerta, alarmita.transform.position.y));
            Vector3 ella = alarmita.transform.position;
            if (escapo)
            {
                // ya se fue: acercamiento lento a la puertita y su color cubre la pantalla
                if (salida == 0f) { tapa.color = colorPuerta; StartCoroutine(CubrirConColor()); }
                salida += dt;
                ella = puertaAlta.position + Vector3.right * 3.5f;
            }
            Vector3 detras = Vector3.Lerp(camaraDetras, camaraPuerta, sube);
            if (escapo) detras *= 0.72f;
            Vector3 meta = ella + detras;
            camara.position = Vector3.SmoothDamp(camara.position, meta, ref vel, escapo ? 1.1f : 0.75f);
            mira = Vector3.SmoothDamp(mira, ella + Vector3.up * Mathf.Lerp(4.2f, 5.6f, sube), ref velMira, 0.35f);
            Quaternion giro = Quaternion.LookRotation(mira - camara.position);
            camara.rotation = Quaternion.Slerp(rot0, giro, Mathf.SmoothStep(0f, 1f, arranque / 1.2f));
            yield return null;
        }
        D.camaraLibre = false;
        D.StartCoroutine(DevolverColor(tapa, antes));
    }

    IEnumerator DecirSeVa()
    {
        yield return new WaitForSeconds(0.5f);
        yield return D.GuiaYSigue(fraseSeVa);
        yield return D.OcultarDialogo();
    }

    IEnumerator CubrirConColor()
    {
        yield return new WaitForSeconds(1f);
        SonidosCap3.Whoosh();
        yield return DialogoCap2.Fundir(D.fundidoNegro, 0f, 1f, 1.2f);
    }

    IEnumerator DevolverColor(UnityEngine.UI.Image tapa, Color color)
    {
        while (D.fundidoNegro.alpha > 0.02f) yield return null;
        tapa.color = color;
    }

    void GirarHaciaElla(Transform quien)
    {
        Vector3 dir = alarmita.transform.position - quien.position; dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f) quien.rotation = Quaternion.Slerp(quien.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-5f * Time.deltaTime));
    }

    IEnumerator Huir()
    {
        foreach (var l in losas) l.gameObject.SetActive(false);
        var camino = new Vector3[losas.Length];
        for (int i = 0; i < losas.Length; i++) camino[i] = losas[i].position + Vector3.up * 0.15f;
        StartCoroutine(EncenderLosas());
        yield return alarmita.Correr(camino, 11.5f, null, 1.2f);
        // arriba se voltea un momentico, da un brinco y se va
        yield return alarmita.Mirar(D.camara.transform.position, 0.3f);
        yield return alarmita.Sonar(0.7f, 0.6f);
        yield return alarmita.Correr(new[] { puertaAlta.position }, 9f);
        SonidosCap3.Pop();
        alarmita.gameObject.SetActive(false);
    }

    IEnumerator EncenderLosas()
    {
        foreach (var l in losas) { StartCoroutine(Cap4Comun.Crecer(l)); yield return new WaitForSeconds(0.2f); }
    }

    /// Los escalones salen de la pared uno por uno, con un rebotico.
    IEnumerator SacarEscalones()
    {
        yield return new WaitForSeconds(0.5f);
        foreach (var e in escalones) { StartCoroutine(Sacar(e)); SonidosCap3.Pop(); yield return new WaitForSeconds(0.22f); }
    }

    static IEnumerator Sacar(Transform e)
    {
        Vector3 fin = e.localPosition, ini = fin + Vector3.left * 11f;
        e.localPosition = ini;
        e.gameObject.SetActive(true);
        for (float x = 0f; x < 0.55f; x += Time.deltaTime)
        {
            float k = x / 0.55f, u = k - 1f;
            e.localPosition = Vector3.LerpUnclamped(ini, fin, 1f + 2.2f * u * u * u + 1.2f * u * u);
            yield return null;
        }
        e.localPosition = fin;
    }
}
