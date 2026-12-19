using System.Collections;
using System.Collections.Generic;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Capítulo 4 · Sala 4 «El panel del Dial» y el cierre. En el último piso la alarma se esconde detrás del panel porque
/// cree que la van a apagar. El jugador pone su Dial en el hueco y hacen tres rondas (idea tranquila, respirar y subir y
/// bajar los hombros): la primera casi no cambia nada, la segunda un poquito y la tercera la deja tranquila. Pregunta de
/// la visita familiar (4A/4B del Excel). Afuera la casa ya sonríe, se repite la pregunta de la notita, y el Dial
/// evoluciona: le sale una ventanita y la alarma se mete a vivir ahí.
/// </summary>
public class Cap4Sala4Panel : MonoBehaviour
{
    [Header("Escena")]
    public GameObject escenario;
    public GameObject escenarioAnterior;
    public Transform puntoPersonajes, inicioCaminata;
    public Vector3 separacion = new Vector3(1.9f, 0f, 0f);
    public float velocidadCaminata = 3.4f;
    [Tooltip("Cuánto se acerca sola la cámara en este cuarto mientras hablan (0 = nada)")]
    public float acercamientoCuarto = 0.1f;
    float acercamientoGuardado = -1f;
    public Light luzCuarto;

    [Header("Cámaras")]
    public Transform puntoCamaraInicio;
    public Transform puntoCamaraGeneral, puntoCamaraPanel, puntoCamaraRonda, puntoCamaraPregunta;
    [Tooltip("Desde dónde la mira la cámara de cerca cuando grita (respecto a ella)")]
    public Vector3 acercamientoAlarma = new Vector3(-4f, 1.2f, 13f);

    [Header("Alarma")]
    public AlarmitaCap4 alarmita;
    public GameObject etiquetaAlarma;
    [Tooltip("La etiqueta amarilla «TÚ» del cuadro de diálogo (como en el vidrio del capítulo 3)")]
    public GameObject etiquetaTu;
    [Tooltip("Detrás del panel, asomadita, y ya tranquila frente al panel")]
    public Transform puntoEscondida, puntoAsomada, puntoCalma, puntoSentada;
    [Tooltip("Cómo queda el jugador en la pregunta de la visita familiar (girado hacia la cámara)")]
    public Transform puntoJugadorPregunta;

    [Header("El panel")]
    [Tooltip("El Dial del panel (sale cuando el jugador lo pone en el hueco)")]
    public Transform dialPanel;
    public Transform perillaPanel;
    [Tooltip("La silueta del hueco, que brilla invitando a poner el Dial")]
    public Renderer hueco;
    public Collider toqueHueco;
    [Tooltip("Luz suave de la silueta del hueco")]
    public Color colorHueco = new Color(1f, 0.95f, 0.82f, 0.45f);
    public Light luzPanel;
    [Tooltip("La terraza con la consola: se calma (cielo, lucecitas, agujas) junto con la perilla")]
    public TerrazaCap4 terraza;
    [Tooltip("Ángulo de la perilla: alto (rojo) y medio (tranquila). Igual que en la Sala 1: alto = -60, medio = 0")]
    public float anguloAlto = -60f, anguloMedio = 0f;
    [Tooltip("Color de la alarma después de la segunda ronda")]
    public Color naranja = new Color(0.97f, 0.66f, 0.46f);
    [Tooltip("Cuánto baja la perilla después de cada ronda (0 = alto, 1 = medio)")]
    public float[] bajaRonda = { 0.12f, 0.45f, 1f };

    [Header("El Dial del jugador (la misma imagen de la Sala 1)")]
    public CanvasGroup grupoDial;
    public RectTransform dialUI;
    public RectTransform manito;

    [Header("Rondas")]
    public CanvasGroup grupoIdeas;
    [Tooltip("Altura del centro de las ideas y separación entre ellas")]
    public float altoIdeas = -10f, separacionIdeas = 112f;
    [Tooltip("Qué tan pegada al botón va la manito (más = más cerca)")]
    public float manitoAdentro = 15f;
    public Button[] botonesIdea;
    public TMP_Text[] textosIdea;
    public CanvasGroup grupoRespira;
    public RectTransform circuloRespira;
    public Image imagenRespira;
    public Sprite spriteTomaAire, spriteSueltaAire;
    public float segundosTomar = 3.5f, segundosSoltar = 4f;
    public CanvasGroup grupoHombros;
    public Button botonHombros;
    public TMP_Text textoHombros;
    [Tooltip("Cuánto se encogen los hombros (grados)")]
    public float anguloHombros = 40f;
    [Tooltip("Cámara de frente para ver a los dos subir los hombros")]
    public Transform puntoCamaraHombros;
    [Tooltip("Pared que cierra el cuarto por detrás (solo se ve en el plano de frente)")]
    public GameObject paredDetras;
    public float segundosSubir = 3.5f, segundosArriba = 1.5f, segundosBajar = 4f;
    [Tooltip("Tamaño de las flechitas al lado del guía y del jugador")]
    public float tamanoFlechitas = 70f;
    public Sprite spriteFlechita;
    [Tooltip("Dibujo del guía dando la instrucción (si están, reemplazan la flecha grande)")]
    public Sprite dibujoSube, dibujoBaja;
    [Tooltip("Cuánto sube el dibujito del guía con los hombros")]
    public float subeDibujo = 16f;
    [Tooltip("Dónde va cada flechita (dentro del letrero de los hombros)")]
    public Vector2 posFlechaGuia = new Vector2(-575.9f, -15.2f), posFlechaJugador = new Vector2(-79f, -18.5f);
    [Tooltip("Dónde va el banner azul de «Sube los hombros» (abajo, en medio de los dos)")]
    public Vector2 posBannerHombros = new Vector2(-268f, -172f);
    [Tooltip("Altura del banner de hombros en la pantalla (0 = borde de abajo, 1 = arriba)")]
    [Range(0f, 0.5f)] public float altoBannerHombros = 0.12f;
    [Header("Las tres cosas (solo la primera vez)")]
    [Tooltip("Letrero azul con los tres dibujitos")]
    public CanvasGroup grupoPasos;
    [Tooltip("Cada dibujito con su título, en orden")]
    public CanvasGroup[] dibujosPasos = new CanvasGroup[0];
    [Tooltip("La palabra de la frase del guía que hace salir cada dibujito")]
    public string[] palabrasPasos = { "pensar", "respirar", "moverse" };
    [Tooltip("Segundos mínimos entre un dibujito y el siguiente")]
    public float separacionDibujos = 1.6f;
    [Tooltip("Segundos que se quedan los dibujitos cuando el guía termina")]
    public float quedanDibujos = 3.5f;
    public string tituloPaso1 = "1. Elige una idea tranquila.", tituloPaso2 = "2. Respira despacio conmigo.", tituloPaso3 = "3. Sube y baja los hombros.";
    [Header("Figurita de los hombros")]
    public RectTransform cuerpoHombros;
    public RectTransform[] flechitasHombros;
    public float subeFigura = 16f;
    [Tooltip("En la toma de frente el jugador mira a la cámara; esto lo gira un poquito más (grados, 0 = derechito a la cámara)")]
    public float giroJugadorHombros = 0f;
    public CanvasGroup preguntaArriba;
    public TMP_Text textoPreguntaArriba;

    [Header("Cierre: afuera, con la casa tranquila")]
    public Cap4Llegada llegada;
    public GameObject caraAsustadaCasa, caraTranquilaCasa, cieloTranquilo;
    public Transform puntoPersonajesCierre, puntoAlarmitaCierre, puntoCamaraCierre, puntoCamaraCasaFeliz, puntoCamaraDial;
    [Tooltip("El letrero de las salas (sale «Recuerda...» como en las otras salas)")]
    public CanvasGroup letrero;
    [Header("La casa se calma (al salir)")]
    [Tooltip("Dónde empieza la cámara, desde los ojos de la casa (arriba y adelante)")]
    public Vector3 camaraCasaArriba = new Vector3(0f, 38f, 60f);
    [Tooltip("Dónde termina, frente a los ojitos de la casa")]
    public Vector3 camaraCasaOjos = new Vector3(0f, 1.5f, 38f);
    public float segundosCasaCalma = 5f;
    [Tooltip("Segundos en que el cielo tranquilo aparece fundiéndose")]
    public float segundosCielo = 3f;
    [Tooltip("Dónde queda el jugador afuera y la cámara cuando se acerca a ellos (si están vacíos, igual que en la pregunta)")]
    public Transform puntoJugadorAfuera, puntoCamaraAfuera, puntoAlarmitaAfuera;
    public TMP_Text textoLetrero;
    public CanvasGroup notita;
    public TMP_Text textoNotita;

    [Header("El Dial evoluciona")]
    public Transform dialViejo;
    public Transform dialNuevo;
    [Tooltip("Dentro de la ventanita: donde se acomoda la alarma, y qué tan pequeñita queda")]
    public Transform ventanita;
    public float escalaEnVentanita = 0.16f;
    public Light luzPremio;
    public float intensidadLuzPremio = 60f;
    [Tooltip("Después de la animación la luz baja a esta parte (para que el Dial se vea bien, sin quemarse)")]
    [Range(0f, 1f)] public float luzPremioDespues = 0.2f;
    [Tooltip("Cuánto se mece el Dial nuevo a los lados (grados), para que se note que es 3D")]
    public float mecerDial = 18f;
    [Tooltip("Cuando la alarma se calma, su nombre en el diálogo pasa de rojo a este verde (como ella): ya es amiga")]
    public Color colorNombreAmiga = new Color(0.56f, 0.86f, 0.72f);
    [Tooltip("Música del baile final: volumen y segundos que tarda en subir (para que no llegue de golpe)")]
    [Range(0f, 1f)] public float volumenCelebracion = 0.6f;
    public float subidaCelebracion = 1.2f;
    [Tooltip("Cámara del final, después de «¡Esto apenas empieza!»")]
    public Transform puntoCamaraFinal;
    [Tooltip("Al final el Dial flota al ladito del jugador: su alto comparado con el del jugador")]
    [Range(0.1f, 0.8f)] public float altoDialAlLado = 0.32f;
    [Tooltip("Dónde queda el Dial nuevo (dentro de su premio) mientras hablan al final, y cuando ya está pequeñito al lado del explorador")]
    public Vector3 dialEnDialogo = new Vector3(0.02f, 0.51f, -0.07f);
    public Vector3 dialAlLado = new Vector3(18f, 9.8f, -1.5f);
    public CanvasGroup panelLogro;
    public Button botonRecibir;
    public Sprite spriteRecibido;
    public AudioClip musicaCelebracion;
    [Header("Luz de transportación del Dial")]
    [Tooltip("Haz de luz que cae cuando aparece el Dial")]
    public Renderer hazLuz;
    [Tooltip("Destello blanco cuando el Dial cambia")]
    public Renderer destello;
    public ParticleSystem chispitas;
    [Tooltip("Al salir «Tu Dial evolucionó»: cuánto sube el Dial (con su luz) y qué tan pequeño queda, para que el letrero salga debajo")]
    public float subirDialLogro = 3.1f;
    public float achicarDialLogro = 0.56f;
    [Tooltip("Altura del letrero «Tu Dial evolucionó» desde el borde de abajo de la pantalla (hasta su centro)")]
    public float altoPanelLogro = 112f;

    [Header("Sonido")]
    public AudioClip musica;
    public AudioClip sonidoEncaja, sonidoBaja;
    [Range(0f, 1f)] public float volumen = 0.7f;

    [Header("Frases ({nombre} = nombre, {o} = o/a)")]
    public string gritoNoSeAcerquen = "¡No se acerquen! ¡Me van a apagar!";
    public string fraseNadie = "¡No, no! Nadie te va a apagar.";
    [TextArea] public string fraseHumo = "Si te apagáramos, no podrías avisar cuando algo de verdad quema... como el humo, ¿te acuerdas?";
    public string fraseUnPoquito = "Solo queremos bajarte un poquito el volumen.";
    public string fraseNadaMas = "¿Un poquito... nada más?";
    public string fraseNadaMasGuia = "Nada más.";
    public string frasePonDial = "{nombre}, pon tu Dial en el panel.";
    [TextArea] public string fraseBotonMagico = "Para calmar una alarma no hay un botón mágico.";
    [TextArea] public string fraseTresCosas = "Son tres pasos: pensar con calma, respirar despacio y moverse un poquito.";
    public string fraseElige = "Elige una idea tranquila.";
    public string[] ideas = { "Estoy a salvo.", "Puedo ir poco a poco.", "Mi alarma está sensible." };
    public string fraseRespira = "Ahora respira conmigo.";
    public string fraseHombros = "Y un movimiento pequeño: sube los hombros... y bájalos.";
    public string textoSube = "Sube los hombros", textoBaja = "Bájalos despacio";
    public string fraseYaEsta = "¿Ya está? ¡No me siento nada distinta!";
    public string fraseNormal = "Es normal. La primera vez casi no cambia nada. ¡Otra vez!";
    public string fraseBajo = "¿Viste? Bajó un poquito. ¡Vamos por la última!";
    public string fraseTranquila = "¡Hmmm, ya me siento más tranquila!";
    [TextArea] public string fraseRepetir = "No fue magia, fue repetir. Así como tu alarma aprendió a ponerse sensible, también puede aprender a calmarse.";
    public string pregunta = "Imagina que mañana viene tu familia de visita.\n¿Qué haces hoy?";
    public string opcionA = "Me quedo quiet{o} para agarrar fuerzas.";
    public string opcionB = "Hago algo de movimiento y dejo lo demás para mañana.";
    [TextArea] public string respuestaA = "Se entiende, quieres estar bien para ellos. Pero si no te mueves en todo el día, tu alarma no recibe noticias nuevas... y puede ponerse más sensible.";
    public string respuestaB = "¡Muy bien pensado! Así llegas con energía y tu cuerpo sigue practicando.";
    public string fraseRecuerda = "Recuerda: moverte poco a poco también le enseña a tu cuerpo que está a salvo.";

    public string fraseNotita = "Mira lo que dijiste al principio. ¿Y ahora, qué piensas que le pasaba?";
    public string preguntaNotita = "¿Y ahora, qué piensas que le pasaba a la casa?";
    public string notitaA = "Su alarma estaba muy sensible.";
    public string notitaB = "No estoy segur{o}.";
    public string respuestaNotitaA = "¡Eso es! Una alarma sensible puede calmarse... ¡justo como nosotros!";
    [TextArea] public string respuestaNotitaB = "¡Está bien dudar! Pero mírala: no le arreglamos nada, y ya está tranquila. No estaba rota... estaba asustada.";
    public string fraseGracias = "¡Gracias, {nombre}! Ahora solo voy a sonar cuando de verdad importe.";
    public string fraseConmigo = "Y... ¿puedo ir contigo?";
    public string vozPanel = "¡Tu Dial evolucionó! Ahora la alarma viaja contigo.";
    public string fraseVentanita = "Cuando mires tu Dial, ahí estará ella, contándote cómo está hoy el volumen.";
    public string fraseDescubriste = "Hoy descubriste que una casa ruidosa no es una casa rota. ¡Gracias por calmarla conmigo, {nombre}!";
    public string fraseAdonde = "¿Y ahora a dónde vamos?";
    public string fraseApenas = "A donde {nombre} quiera llevarnos. ¡Esto apenas empieza!";

    [Header("Al terminar (pantalla final)")]
    public UnityEvent alTerminar;

    public const string ClaveDecision = "Cap4_Decision4";            // 1 = se queda quieto, 2 = un poquito de movimiento
    public const string ClaveCreenciaFinal = "Cap4_CreenciaFinal";    // 1 = sensible, 2 = no está seguro
    public const string ClaveDialEvolucionado = "Cap4_DialEvolucionado";
    public const string ClaveCompletada = "Cap4_Sala4_Completada";

    DialogoCap2 D => DialogoCap2.I;
    float perilla, perillaMeta, hombros, respira;
    Transform[] hombrosPersonajes;
    bool recibido, girandoDial;
    float meciendo;   // 0 = quieto, 1 = se mece del todo (sube despacito para que no dé un salto)
    int ideaElegida = -1;
    readonly System.Collections.Generic.List<int> ideasUsadas = new System.Collections.Generic.List<int>();
    MaterialPropertyBlock bloque;

    void Awake()
    {
        bloque = new MaterialPropertyBlock();
        Pintar(hueco, colorHueco);
        dialPanel.gameObject.SetActive(false);
        dialNuevo.gameObject.SetActive(false);
        if (dialViejo != null) dialViejo.gameObject.SetActive(false);
        if (hazLuz != null) hazLuz.gameObject.SetActive(false);
        if (destello != null) destello.gameObject.SetActive(false);
        foreach (var g in new[] { grupoIdeas, grupoRespira, grupoHombros, panelLogro }) { g.alpha = 0f; g.gameObject.SetActive(false); }
        if (luzPremio != null) luzPremio.intensity = 0f;
        for (int i = 0; i < botonesIdea.Length; i++) { int n = i; botonesIdea[i].onClick.AddListener(() => { if (ideaElegida < 0) ideaElegida = n; }); }
        botonHombros.onClick.AddListener(() => hombrosPulsado = true);
        botonRecibir.onClick.AddListener(() => recibido = true);
        escenario.SetActive(false);
    }

    bool hombrosPulsado;
    /// <summary>Para las pruebas automáticas: pone el Dial en el panel como si lo hubieran arrastrado.</summary>
    [System.NonSerialized] public bool soltarDial;

    void Update()
    {
        perilla = Mathf.Lerp(perilla, perillaMeta, 1f - Mathf.Exp(-2.2f * Time.deltaTime));
        if (perillaPanel != null) perillaPanel.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(anguloAlto, anguloMedio, perilla));
        meciendo = Mathf.MoveTowards(meciendo, girandoDial ? 1f : 0f, Time.deltaTime / 2.5f);
        if (meciendo > 0f && dialNuevo != null) dialNuevo.localRotation = Quaternion.Euler(0f, mecerDial * Mathf.SmoothStep(0f, 1f, meciendo) * Mathf.Sin(Time.time * 0.8f), 0f);   // se mece suavecito
    }

    /// Los hombros de los dos suben y bajan (se corre el hueso del hombro) y la alarma respira con el círculo.
    // ---- en los hombros, la jugadora copia la postura de brazos del guía
    // (se copia la dirección de cada hueso del brazo, no los «músculos», porque los dos modelos están armados distinto)
    float brazosComoGuia;
    [Tooltip("Cuánto más pegado al cuerpo va el brazo de arriba de la jugadora en los hombros (0 = igual que el guía, 1 = colgando)")]
    [Range(0f, 1f)] public float bajarBrazoArriba = 0.4f;
    [Tooltip("Cuánto se abren los antebrazos de la jugadora hacia adelante (0 = cruzados como el guía), para que no atraviesen la barriga")]
    [Range(0f, 1f)] public float abrirAntebrazo = 0f;
    [Tooltip("Lo mismo, pero cuando se juega con el hombre")]
    [Range(0f, 1f)] public float bajarBrazoArribaHombre = 0.1f, abrirAntebrazoHombre = 0.45f;
    [Tooltip("Tamaño de cada brazo del hombre en los hombros (por la perspectiva uno se ve más grande): izquierdo = el de la derecha de la cámara")]
    [Range(0.6f, 1.3f)] public float tamanoBrazoIzqHombre = 0.88f, tamanoBrazoDerHombre = 1.08f;
    [Tooltip("Cuánto se corre el hombre hacia atrás (lejos de la cámara) en los hombros, porque es más alto")]
    public float atrasHombre = 0.8f;
    [Tooltip("Tamaño del brazo del guía que queda al lado izquierdo de la cámara, en los hombros (se ve más grande por la perspectiva)")]
    [Range(0.6f, 1f)] public float tamanoBrazoGuia = 0.85f;
    bool brazoGuiaCambiado;
    Animator animGuiaBrazos, animJugadorBrazos;

    IEnumerator BrazosComoGuia(float hasta, float segundos)
    {
        float desde = brazosComoGuia;
        for (float t = 0f; t < segundos; t += Time.deltaTime)
        {
            brazosComoGuia = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / segundos));
            yield return null;
        }
        brazosComoGuia = hasta;
    }

    static readonly HumanBodyBones[][] cadenasBrazo =
    {
        new[] { HumanBodyBones.LeftShoulder, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand },
        new[] { HumanBodyBones.RightShoulder, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand },
    };

    static Quaternion MarcoCuerpo(Animator a)
    {
        Vector3 derecha = a.GetBoneTransform(HumanBodyBones.RightUpperArm).position - a.GetBoneTransform(HumanBodyBones.LeftUpperArm).position;
        derecha.y = 0f;
        return Quaternion.LookRotation(Vector3.Cross(derecha.normalized, Vector3.up), Vector3.up);
    }

    void CopiarBrazosDelGuia()
    {
        if (animGuiaBrazos == null) animGuiaBrazos = D.guia != null ? D.guia.GetComponentInChildren<Animator>() : null;
        if (animJugadorBrazos == null) animJugadorBrazos = D.Jugador != null ? D.Jugador.GetComponentInChildren<Animator>() : null;
        if (animGuiaBrazos == null || animJugadorBrazos == null || !animGuiaBrazos.isHuman || !animJugadorBrazos.isHuman) return;
        // pasa del cuerpo del guía al cuerpo de la jugadora (los dos de frente a la cámara)
        Quaternion marcoJugador = MarcoCuerpo(animJugadorBrazos);
        Quaternion paso = marcoJugador * Quaternion.Inverse(MarcoCuerpo(animGuiaBrazos));
        Vector3 ladoCuerpo = marcoJugador * Vector3.right;
        // primero el brazo derecho de la jugadora copia al guía; luego el izquierdo es su espejo
        // (así los dos brazos quedan iguales aunque el modelo esté armado distinto de cada lado)
        var dirDerecho = new Vector3[3];
        for (int paso2 = 0; paso2 < 2; paso2++)
        {
            int lado = paso2 == 0 ? 1 : 0;
            var cadena = cadenasBrazo[lado];
            Transform mano = animJugadorBrazos.GetBoneTransform(cadena[3]);
            Quaternion manoAntes = mano != null ? mano.localRotation : Quaternion.identity;
            // el hombro (clavícula) no se toca: la manga de este modelo va pegada al cuerpo y se estiraría
            for (int k = 1; k < 3; k++)
            {
                Transform j0 = animJugadorBrazos.GetBoneTransform(cadena[k]), j1 = animJugadorBrazos.GetBoneTransform(cadena[k + 1]);
                if (j0 == null || j1 == null) continue;
                Vector3 meta;
                if (lado == 1)
                {
                    Transform g0 = animGuiaBrazos.GetBoneTransform(cadena[k]), g1 = animGuiaBrazos.GetBoneTransform(cadena[k + 1]);
                    if (g0 == null || g1 == null) continue;
                    meta = paso * (g1.position - g0.position);
                    bool esHombre = animJugadorBrazos.name == "HOMBRE";
                    if (k == 1) meta = Vector3.Slerp(meta.normalized, Vector3.down, esHombre ? bajarBrazoArribaHombre : bajarBrazoArriba);   // el brazo de arriba más pegado al cuerpo, para que no se alargue
                    if (k == 2) meta = Vector3.Slerp(meta.normalized, marcoJugador * Vector3.forward, esHombre ? abrirAntebrazoHombre : abrirAntebrazo);   // menos cruzados: no atraviesan la barriga
                    dirDerecho[k] = meta.normalized;
                }
                else meta = dirDerecho[k] - 2f * Vector3.Dot(dirDerecho[k], ladoCuerpo) * ladoCuerpo;   // espejo
                if (meta.sqrMagnitude < 1e-6f) continue;
                Vector3 actual = j1.position - j0.position;
                Vector3 hacia = Vector3.Slerp(actual.normalized, meta.normalized, brazosComoGuia);
                j0.rotation = Quaternion.FromToRotation(actual, hacia) * j0.rotation;
            }
            // la muñeca se queda quieta, como la tenía (no se dobla)
            if (mano != null) mano.localRotation = manoAntes;
        }
        // el guía también queda parejo: su brazo derecho es el espejo del izquierdo,
        // y un poquito más chico, porque por la perspectiva de la cámara se ve más grande
        EspejoBrazos(animGuiaBrazos, 0, brazosComoGuia);
        Transform brazoGrande = animGuiaBrazos.GetBoneTransform(HumanBodyBones.RightUpperArm);
        if (brazoGrande != null) brazoGrande.localScale = Vector3.one * Mathf.Lerp(1f, tamanoBrazoGuia, brazosComoGuia);
        if (animJugadorBrazos.name == "HOMBRE")   // solo el hombre: sus dos brazos del mismo tamaño en cámara
        {
            var izq = animJugadorBrazos.GetBoneTransform(HumanBodyBones.LeftUpperArm);
            var der = animJugadorBrazos.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (izq != null) izq.localScale = Vector3.one * Mathf.Lerp(1f, tamanoBrazoIzqHombre, brazosComoGuia);
            if (der != null) der.localScale = Vector3.one * Mathf.Lerp(1f, tamanoBrazoDerHombre, brazosComoGuia);
        }
    }

    /// El brazo del otro lado se vuelve el espejo del brazo «modelo» (hombro, brazo y antebrazo), poco a poco según «cuanto».
    static void EspejoBrazos(Animator a, int ladoModelo, float cuanto)
    {
        Vector3 ladoCuerpo = MarcoCuerpo(a) * Vector3.right;
        var modelo = cadenasBrazo[ladoModelo];
        var copia = cadenasBrazo[1 - ladoModelo];
        Transform mano = a.GetBoneTransform(copia[3]);
        Quaternion manoAntes = mano != null ? mano.localRotation : Quaternion.identity;
        for (int k = 0; k < 3; k++)
        {
            Transform m0 = a.GetBoneTransform(modelo[k]), m1 = a.GetBoneTransform(modelo[k + 1]);
            Transform c0 = a.GetBoneTransform(copia[k]), c1 = a.GetBoneTransform(copia[k + 1]);
            if (m0 == null || m1 == null || c0 == null || c1 == null) continue;
            Vector3 d = (m1.position - m0.position).normalized;
            Vector3 meta = d - 2f * Vector3.Dot(d, ladoCuerpo) * ladoCuerpo;
            Vector3 actual = c1.position - c0.position;
            Vector3 hacia = Vector3.Slerp(actual.normalized, meta, cuanto);
            c0.rotation = Quaternion.FromToRotation(actual, hacia) * c0.rotation;
        }
        if (mano != null) mano.localRotation = manoAntes;
    }

    void LateUpdate()
    {
        if (brazosComoGuia > 0.001f) { CopiarBrazosDelGuia(); brazoGuiaCambiado = true; }
        else if (brazoGuiaCambiado && animGuiaBrazos != null)
        {
            var b = animGuiaBrazos.GetBoneTransform(HumanBodyBones.RightUpperArm);
            if (b != null) b.localScale = Vector3.one;   // vuelve a su tamaño de siempre
            if (animJugadorBrazos != null)
                foreach (var hb in new[] { HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm })
                {
                    var t = animJugadorBrazos.GetBoneTransform(hb);
                    if (t != null) t.localScale = Vector3.one;
                }
            brazoGuiaCambiado = false;
        }
        // los hombros se encogen hacia arriba: se gira el hueso del hombro para que el brazo suba (sin estirar la ropa)
        if (hombrosPersonajes != null && hombros > 0.001f)
            for (int i = 0; i < hombrosPersonajes.Length; i++)
            {
                var h = hombrosPersonajes[i];
                if (h == null || h.childCount == 0) continue;
                Vector3 dir = h.GetChild(0).position - h.position;
                Vector3 eje = Vector3.Cross(dir, Vector3.up);
                if (eje.sqrMagnitude < 1e-6f) continue;
                h.rotation = Quaternion.AngleAxis(anguloHombros * hombros, eje.normalized) * h.rotation;
            }
        if (alarmita != null && alarmita.isActiveAndEnabled)
        {
            if (respira > 0.001f) alarmita.cuerpo.localScale *= 1f + 0.07f * respira;
            if (hombros > 0.001f)
                for (int i = 0; i < alarmita.brazos.Length; i++)
                    alarmita.brazos[i].localRotation = Quaternion.Euler(0f, 0f, (i == 0 ? -1f : 1f) * 50f * hombros) * alarmita.brazos[i].localRotation;
        }
    }

    public void Empezar() => StartCoroutine(Secuencia(false));
    /// <summary>Para probar: alCierre = salta directo a la salida con la casa tranquila.</summary>
    public void Empezar(bool alCierre) => StartCoroutine(Secuencia(alCierre));

    /// <summary>Para probar: arranca directo en «Elige una idea tranquila» (el Dial ya puesto y la alarma a su lado).</summary>
    public void EmpezarEnRondas() => StartCoroutine(SecuenciaRondas());

    IEnumerator SecuenciaRondas()
    {
        manito.SetParent(grupoIdeas.transform.parent, true);
        manito.SetAsLastSibling();
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        float acercamientoNormal = D.acercamiento;
        yield return D.CambiarEscena(() =>
        {
            if (escenarioAnterior != null) escenarioAnterior.SetActive(false);
            escenario.SetActive(true);
            D.acercamiento = acercamientoCuarto;
            D.PonerCamara(puntoCamaraRonda);
            D.ColocarPersonajes(puntoPersonajes, separacion, null, null);
            alarmita.gameObject.SetActive(true);
            alarmita.transform.SetPositionAndRotation(puntoCalma.position, puntoCalma.rotation);
            alarmita.Animar(AlarmitaCap4.Animo.Asustada);
            perilla = perillaMeta = 0f;
            if (terraza != null) terraza.Poner(0f);
            hueco.gameObject.SetActive(false);
            dialPanel.gameObject.SetActive(true);
            // como quedan en el recorrido normal: ellos mirando hacia donde se asomó la alarma, y ella mirando a la cámara
            foreach (var quien in new[] { D.Jugador.transform, D.guia })
            {
                Vector3 m = puntoAsomada.position - quien.position; m.y = 0f;
                if (m.sqrMagnitude > 0.01f) quien.rotation = Quaternion.LookRotation(m);
            }
            Vector3 ac = puntoCamaraRonda.position - alarmita.transform.position; ac.y = 0f;
            if (ac.sqrMagnitude > 0.01f) alarmita.transform.rotation = Quaternion.LookRotation(ac);
        });
        PrepararHombros();
        for (int r = 0; r < 3; r++)
        {
            yield return Idea(r);
            yield return Respirar(r);
            yield return Hombros(r);   // (Hombros ya deja la cámara en su sitio)
            yield return Bajar(r);
        }
        yield return Decidir();
        acercamientoGuardado = acercamientoNormal;   // se devuelve ya afuera, con la pantalla en negro (si no, la cámara da un zoom raro)
        Progreso.Marcar(ClaveCompletada);
        yield return Cierre();
        yield return Evolucionar();
        yield return Despedida();
        alTerminar?.Invoke();
    }

    IEnumerator Secuencia(bool alCierre)
    {
        if (alCierre)
        {
            alarmita.amarillo = alarmita.menta;
            alarmita.Animar(AlarmitaCap4.Animo.Contenta);
            yield return Cierre();
            yield return Evolucionar();
            yield return Despedida();
            alTerminar?.Invoke();
            yield break;
        }
        // en el cuarto la cámara casi no se acerca sola (así queda donde la pusiste y no tapa al guía).
        // Se cambia ya en negro, dentro de Entrar: si se cambia aquí, la cámara de la Sala 3 da un salto antes del fundido
        float acercamientoNormal = D.acercamiento;
        yield return Entrar();
        yield return Convencerla();
        yield return PonerDial();
        yield return Rondas();
        yield return Decidir();
        acercamientoGuardado = acercamientoNormal;   // se devuelve ya afuera, con la pantalla en negro (si no, la cámara da un zoom raro)
        Progreso.Marcar(ClaveCompletada);
        yield return Cierre();
        yield return Evolucionar();
        yield return Despedida();
        alTerminar?.Invoke();
    }

    // ---------------------------------------------------------------- llegar

    /// Entran caminando al ático. La alarma ya está escondida detrás del panel, temblando.
    IEnumerator Entrar()
    {
        // la manito va por encima de los botones de esta sala
        manito.SetParent(grupoIdeas.transform.parent, true);
        manito.SetAsLastSibling();
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        Vector3 lado = puntoPersonajes.rotation * separacion, atras = inicioCaminata.position - puntoPersonajes.position;
        Vector3 j = puntoPersonajes.position - lado, g = puntoPersonajes.position + lado;
        bool llegaron = false;
        yield return D.CambiarEscena(() =>
        {
            if (escenarioAnterior != null) escenarioAnterior.SetActive(false);
            escenario.SetActive(true);
            D.acercamiento = acercamientoCuarto;
            D.PonerCamara(puntoCamaraInicio);
            D.ColocarPersonajes(puntoPersonajes, separacion, null, null);
            alarmita.gameObject.SetActive(true);
            alarmita.transform.SetPositionAndRotation(puntoEscondida.position, puntoEscondida.rotation);
            alarmita.Animar(AlarmitaCap4.Animo.Asustada);
            perilla = perillaMeta = 0f;
            if (terraza != null) terraza.Poner(0f);
            StartCoroutine(Cap4Comun.Hacer(D.CaminarJuntos(j + atras, j, g + atras, g, velocidadCaminata), () => llegaron = true));
        });
        // la cámara se acerca al mismo ritmo que caminan (llega cuando ellos llegan)
        float duracionCaminata = Vector3.Distance(inicioCaminata.position, puntoPersonajes.position) / Mathf.Max(0.1f, velocidadCaminata);
        bool camaraLista = false;
        StartCoroutine(Cap4Comun.Hacer(D.MoverCamara(puntoCamaraGeneral, Mathf.Max(3f, duracionCaminata)), () => camaraLista = true));
        while (!llegaron || !camaraLista) yield return null;
        StartCoroutine(Cap4Comun.Mirar(D.Jugador.transform, puntoAsomada.position));
        yield return Cap4Comun.Mirar(D.guia, puntoAsomada.position);
    }

    /// Se asoma, grita que no la apaguen, y el guía la convence con calma.
    IEnumerator Convencerla()
    {
        StartCoroutine(alarmita.Sonar(1.2f, 0.8f));
        yield return alarmita.Correr(new[] { puntoAsomada.position }, 5f, puntoCamaraGeneral.position, 0.35f);
        alarmita.mirada = D.guia;
        // la cámara se acerca a ella asustada mientras grita, y después va al plano de la charla
        Vector3 ella = alarmita.transform.position + Vector3.up * 3.4f;
        Vector3 cerca = ella + acercamientoAlarma;
        StartCoroutine(D.MoverCamara(cerca, Quaternion.LookRotation(ella - cerca), 1.1f));
        yield return AlarmaDice(gritoNoSeAcerquen);
        StartCoroutine(D.MoverCamara(puntoCamaraRonda, 2f));
        yield return D.Guia(fraseNadie);
        yield return D.Guia(fraseHumo);
        yield return D.Guia(fraseUnPoquito);
        alarmita.sorprendida = false;
        yield return AlarmaDice(fraseNadaMas);
        yield return D.Guia(fraseNadaMasGuia);
        yield return new WaitForSeconds(0.6f);   // la pausa
        alarmita.mirada = null;
        yield return D.Guia(frasePonDial);
        yield return D.OcultarDialogo();
    }

    // ---------------------------------------------------------------- el Dial en el panel

    /// Sale el Dial de la Sala 1 abajo; se arrastra (o se toca) y vuela hasta el hueco, que brilla invitando.
    IEnumerator PonerDial()
    {
        yield return D.MoverCamara(puntoCamaraPanel, 2f);
        dialUI.localRotation = Quaternion.identity;
        var perillaUI = dialUI.Find("Perilla");
        if (perillaUI != null) perillaUI.localRotation = Quaternion.Euler(0f, 0f, anguloAlto);
        Vector2 inicio = dialUI.anchoredPosition;
        Vector3 escalaUI = dialUI.localScale;
        grupoDial.gameObject.SetActive(true);
        grupoDial.blocksRaycasts = false;
        SonidosCap3.Pop();
        StartCoroutine(DialogoCap2.PopSuave(dialUI, 0.7f));
        yield return DialogoCap2.Fundir(grupoDial, 0f, 1f, 0.5f);

        var lienzo = dialUI.GetComponentInParent<Canvas>().rootCanvas;
        Camera camUI = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
        var grupoManito = manito.GetComponent<CanvasGroup>();
        manito.gameObject.SetActive(true);
        grupoManito.alpha = 0f;
        hueco.gameObject.SetActive(true);
        float t = 0f;
        bool arrastrando = false, listo = false;
        Vector2 agarre = Vector2.zero;
        soltarDial = false;
        while (!listo)
        {
            t += Time.deltaTime;
            if (soltarDial) listo = true;
            // el hueco respira con una luz suave (siempre del mismo color, sin pasar de oscuro a claro)
            float aviso = 0.5f + 0.5f * Mathf.Sin(t * 2.2f);
            Pintar(hueco, new Color(colorHueco.r, colorHueco.g, colorHueco.b, colorHueco.a * Mathf.Lerp(0.75f, 1.25f, aviso)));
            if (!arrastrando) dialUI.localScale = escalaUI * (1f + 0.035f * Mathf.Sin(t * 3f));   // el Dial late suavecito
            var puntero = Pointer.current;
            if (puntero != null)
            {
                Vector2 p = puntero.position.ReadValue();
                RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)dialUI.parent, p, camUI, out Vector2 local);
                if (puntero.press.wasPressedThisFrame)
                {
                    // tocar el Dial lo agarra; tocar el hueco lo manda directo
                    if (RectTransformUtility.RectangleContainsScreenPoint(dialUI, p, camUI)) { arrastrando = true; agarre = dialUI.anchoredPosition - local; SonidosCap3.Click(); }
                    else if (toqueHueco != null && toqueHueco.Raycast(D.camara.ScreenPointToRay(p), out _, 900f)) listo = true;
                }
                if (arrastrando && puntero.press.isPressed) { dialUI.anchoredPosition = local + agarre; dialUI.localScale = escalaUI; }
                if (arrastrando && puntero.press.wasReleasedThisFrame) listo = true;   // al soltarlo (o con solo tocarlo) se va al hueco
            }
            // la manito muestra desde el principio cómo llevar el Dial al hueco
            float viaje = Mathf.Repeat(t * 0.55f, 1f);
            Vector3 desde = dialUI.position, hasta = EnPantalla(hueco.transform.position);
            manito.position = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(viaje * 1.4f - 0.2f)));
            manito.localRotation = Quaternion.identity;
            manito.localScale = Vector3.one;
            grupoManito.alpha = arrastrando || t < 0.8f ? 0f : Mathf.Clamp01(Mathf.Min(viaje, 1f - viaje) * 6f);
            yield return null;
        }
        manito.gameObject.SetActive(false);

        // vuela al hueco y se encoge hasta su tamaño; ahí cambia por el Dial del panel
        Vector3 desdeUI = dialUI.position, hastaUI = EnPantalla(hueco.transform.position);
        for (float x = 0f; x < 0.6f; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / 0.6f);
            dialUI.position = Vector3.Lerp(desdeUI, hastaUI, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 40f;
            dialUI.localScale = escalaUI * Mathf.Lerp(1f, 0.55f, k);
            yield return null;
        }
        grupoDial.alpha = 0f;
        grupoDial.gameObject.SetActive(false);
        dialUI.anchoredPosition = inicio; dialUI.localScale = escalaUI;
        hueco.gameObject.SetActive(false);
        CinematicaDescensoCap3.Sonido(sonidoEncaja, volumen);
        dialPanel.gameObject.SetActive(true);
        StartCoroutine(DialogoCap2.Rebote(dialPanel, 0.35f, 0.12f));
        if (luzPanel != null) StartCoroutine(Destello(luzPanel, luzPanel.intensity, 2.4f));
        yield return new WaitForSeconds(1.1f);
    }

    IEnumerator Destello(Light l, float normal, float pico)
    {
        for (float x = 0f; x < 1f; x += Time.deltaTime / 0.9f) { l.intensity = normal * Mathf.Lerp(pico, 1f, x); yield return null; }
        l.intensity = normal;
    }

    // ---------------------------------------------------------------- las tres rondas

    IEnumerator Rondas()
    {
        // la alarma se acerca, todavía nerviosa, para hacerlo juntos
        StartCoroutine(D.MoverCamara(puntoCamaraRonda, 1.8f));
        yield return alarmita.CorrerCurva(new[] { puntoCalma.position }, 6f, puntoCamaraRonda.position, 0.5f);
        yield return ExplicarPasos();
        PrepararHombros();
        for (int r = 0; r < 3; r++)
        {
            yield return Idea(r);
            yield return Respirar(r);
            yield return Hombros(r);   // (Hombros ya deja la cámara en su sitio)
            yield return Bajar(r);
        }
    }

    /// Los tres pasos con dibujitos (como «daño confirmado» del capítulo 2): cada uno sale justo cuando el guía lo nombra.
    IEnumerator ExplicarPasos()
    {
        yield return D.Guia(fraseBotonMagico);
        if (grupoPasos == null) { yield return D.Guia(fraseTresCosas); yield break; }
        foreach (var d in dibujosPasos) if (d != null) d.alpha = 0f;
        float ultimoDibujo = -99f;
        grupoPasos.alpha = 0f;
        grupoPasos.blocksRaycasts = false;
        grupoPasos.gameObject.SetActive(true);
        grupoPasos.alpha = 1f;
        string limpia = DialogoCap2.Completar(fraseTresCosas);
        bool dicha = false;
        StartCoroutine(Cap4Comun.Hacer(D.GuiaSinEsperar(fraseTresCosas), () => dicha = true));
        for (int i = 0; i < dibujosPasos.Length; i++)
        {
            int desde = i < palabrasPasos.Length ? Mathf.Max(0, limpia.IndexOf(palabrasPasos[i], System.StringComparison.OrdinalIgnoreCase)) : 0;
            while (!dicha && !(SinEtiquetas(D.textoDialogo.text) == limpia && D.textoDialogo.maxVisibleCharacters > desde)) yield return null;
            while (Time.time - ultimoDibujo < separacionDibujos) yield return null;   // sin afán: uno y luego el otro
            ultimoDibujo = Time.time;
            if (dibujosPasos[i] == null) continue;
            SonidosCap3.Pop();
            StartCoroutine(DialogoCap2.Fundir(dibujosPasos[i], 0f, 1f, 0.8f));
            StartCoroutine(DialogoCap2.PopSuave(dibujosPasos[i].transform, 1.1f));
            yield return new WaitForSeconds(0.9f);   // uno por uno, sin afán
        }
        while (!dicha) yield return null;
        yield return new WaitForSeconds(quedanDibujos);   // para alcanzar a mirar los dibujos
        yield return DialogoCap2.Fundir(grupoPasos, 1f, 0f, 0.7f);
        grupoPasos.gameObject.SetActive(false);
    }

    static string SinEtiquetas(string texto) => System.Text.RegularExpressions.Regex.Replace(texto, "<[^>]*>", "");

    /// Título de cada paso arriba (en las tres rondas).
    IEnumerator TituloPaso(string texto, bool mostrar)
    {
        if (mostrar)
        {
            textoPreguntaArriba.text = texto;
            preguntaArriba.gameObject.SetActive(true);
            yield return DialogoCap2.Fundir(preguntaArriba, 0f, 1f, 0.4f);
        }
        else if (preguntaArriba.gameObject.activeSelf) yield return Cap4Comun.Apagar(preguntaArriba, 0.4f);
    }

    /// Elige una idea tranquila entre tres; la elegida sale encima de la alarma un momentico.
    IEnumerator Idea(int ronda)
    {
        if (ronda == 0) yield return D.Guia(fraseElige);
        yield return D.OcultarDialogo();
        ideaElegida = -1;
        // las ideas que ya usó se quitan; las que quedan se acomodan al centro
        var quedan = new System.Collections.Generic.List<int>();
        for (int i = 0; i < botonesIdea.Length; i++) if (!ideasUsadas.Contains(i)) quedan.Add(i);
        if (quedan.Count == 0) for (int i = 0; i < botonesIdea.Length; i++) quedan.Add(i);
        for (int i = 0; i < botonesIdea.Length; i++)
        {
            int k = quedan.IndexOf(i);
            botonesIdea[i].gameObject.SetActive(k >= 0);
            if (k < 0) continue;
            textosIdea[i].text = ideas[i];
            var rt = (RectTransform)botonesIdea[i].transform;
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, altoIdeas - separacionIdeas * (k - (quedan.Count - 1) * 0.5f));
            rt.localScale = Vector3.one;
            Check(i, 0f);
            botonesIdea[i].interactable = true;
        }
        textoPreguntaArriba.text = tituloPaso1;
        preguntaArriba.gameObject.SetActive(true);
        StartCoroutine(DialogoCap2.Fundir(preguntaArriba, 0f, 1f, 0.4f));
        // aparece igual que el panel de respuestas de siempre
        grupoIdeas.alpha = 1f;
        grupoIdeas.interactable = grupoIdeas.blocksRaycasts = true;
        yield return CinematicaDescensoCap3.FundirPanel(grupoIdeas.gameObject, true, 0.6f);
        grupoIdeas.interactable = grupoIdeas.blocksRaycasts = true;
        float t = 0f;
        var grupoManito = manito.GetComponent<CanvasGroup>();
        manito.gameObject.SetActive(true);
        grupoManito.alpha = 0f;
        while (ideaElegida < 0)
        {
            t += Time.deltaTime;
            // la manito va señalando una opción y otra, apareciendo y desapareciendo suave
            const float turno = 1.8f;
            int cual = quedan[(int)(Mathf.Max(0f, t - RitmoDialogo.EsperaManito) / turno) % quedan.Count];
            float enTurno = Mathf.Max(0f, t - RitmoDialogo.EsperaManito) % turno;
            SenalarBoton((RectTransform)botonesIdea[cual].transform, t);
            grupoManito.alpha = t < RitmoDialogo.EsperaManito ? 0f : Mathf.Clamp01(Mathf.Min(enTurno, turno - enTurno) / 0.35f);
            yield return null;
        }
        manito.gameObject.SetActive(false);
        SonidosCap3.Click();
        ideasUsadas.Add(ideaElegida);
        grupoIdeas.blocksRaycasts = false;   // sin apagar «interactable»: si no, los botones se ven medio transparentes
        // como en las respuestas de siempre: sale el check verde con su rebotecito y el panel se va suave
        Check(ideaElegida, 1f);
        foreach (Transform c in botonesIdea[ideaElegida].transform)
            if (c.name.StartsWith("check")) StartCoroutine(DialogoCap2.Rebote(c, 0.22f));
        yield return DialogoCap2.Rebote(botonesIdea[ideaElegida].transform, 0.25f);
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(Cap4Comun.Apagar(preguntaArriba, 0.4f));
        yield return CinematicaDescensoCap3.FundirPanel(grupoIdeas.gameObject, false, 0.4f);
        // el jugador la dice en voz alta («TÚ», como en el vidrio del capítulo 3), y la alarma la escucha
        alarmita.mirada = D.Jugador.transform;
        if (etiquetaTu != null) yield return D.HablaVoz("TÚ", ideas[ideaElegida], etiquetaTu);
        else yield return D.HablaJugador(ideas[ideaElegida]);
        alarmita.mirada = null;
    }

    /// El check verde de una opción, con su transparencia (0 = no se ve).
    void Check(int i, float alfa)
    {
        foreach (Transform c in botonesIdea[i].transform)
        {
            if (!c.name.StartsWith("check")) continue;
            var g = c.GetComponent<CanvasGroup>();
            if (g == null) g = c.gameObject.AddComponent<CanvasGroup>();
            g.alpha = alfa;
            c.gameObject.SetActive(alfa > 0f);
        }
    }

    /// La manito a la derecha del botón, señalándolo con el dedo, con un vaivén suave.
    void SenalarBoton(RectTransform b, float t)
    {
        // a la izquierda del botón, señalando hacia él  (mano --->)
        manito.position = b.TransformPoint(new Vector3(b.rect.xMin + manitoAdentro - 8f * Mathf.Sin(t * 4f), 0f, 0f));
        manito.localRotation = Quaternion.Euler(0f, 0f, 90f);
        manito.localScale = Vector3.one;
    }

    /// El círculo crece al tomar aire y se encoge al soltarlo; la alarma respira con él.
    IEnumerator Respirar(int ronda)
    {
        if (ronda == 0) yield return D.Guia(fraseRespira);
        yield return D.OcultarDialogo();
        circuloRespira.localScale = Vector3.one * 0.7f;
        imagenRespira.sprite = spriteTomaAire;
        grupoRespira.gameObject.SetActive(true);
        StartCoroutine(TituloPaso(tituloPaso2, true));
        yield return DialogoCap2.Fundir(grupoRespira, 0f, 1f, 0.5f);
        for (int paso = 0; paso < 2; paso++)
        {
            bool tomar = paso == 0;
            imagenRespira.sprite = tomar ? spriteTomaAire : spriteSueltaAire;
            float dur = tomar ? segundosTomar : segundosSoltar;
            for (float x = 0f; x < dur; x += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, x / dur);
                circuloRespira.localScale = Vector3.one * (tomar ? Mathf.Lerp(0.7f, 1.25f, k) : Mathf.Lerp(1.25f, 0.7f, k));
                respira = tomar ? k : 1f - k;
                yield return null;
            }
        }
        respira = 0f;
        StartCoroutine(TituloPaso(null, false));
        yield return DialogoCap2.Fundir(grupoRespira, 1f, 0f, 0.4f);
        grupoRespira.gameObject.SetActive(false);
    }

    void PrepararHombros()
    {
        var lista = new System.Collections.Generic.List<Transform>();
        foreach (var quien in new[] { D.Jugador.transform, D.guia })
            foreach (var t in quien.GetComponentsInChildren<Transform>())
                if (t.name.EndsWith("LeftShoulder") || t.name.EndsWith("RightShoulder")) lista.Add(t);
        hombrosPersonajes = lista.ToArray();

    }

    /// El banner de «Sube los hombros» va abajo, justo en medio del guía y la jugadora (según dónde salen en pantalla).
    void PonerBannerEnMedio()
    {
        var banner = (RectTransform)botonHombros.transform;
        var padre = (RectTransform)banner.parent;
        var cam = Camera.main;
        var canvas = banner.GetComponentInParent<Canvas>().rootCanvas;
        Camera camUI = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (cam == null) { banner.anchoredPosition = posBannerHombros; return; }
        Vector3 medio = (D.Jugador.transform.position + D.guia.position) * 0.5f;
        Vector2 enPantalla = cam.WorldToScreenPoint(medio);
        Vector2 local;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, enPantalla, camUI, out local)) { banner.anchoredPosition = posBannerHombros; return; }
        // la altura: cerca del borde de abajo de la pantalla
        Vector2 abajo;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, new Vector2(Screen.width * 0.5f, Screen.height * altoBannerHombros), camUI, out abajo);
        banner.anchoredPosition = new Vector2(local.x, abajo.y);
    }

    /// Sube y baja los hombros, guiado (sin tocar nada): la cámara los mira de frente y los tres lo hacen juntos, suavecito.
    IEnumerator Hombros(int ronda)
    {
        if (ronda == 0) yield return D.Guia(fraseHombros);
        yield return D.OcultarDialogo();
        if (paredDetras != null) paredDetras.SetActive(true);
        // la cámara los mira de frente y el jugador se gira un poquito hacia ella
        Transform jugador = D.Jugador.transform;
        Quaternion giroAntes = jugador.rotation;
        Vector3 haciaCamara = puntoCamaraHombros != null ? puntoCamaraHombros.position - jugador.position : -jugador.forward;
        haciaCamara.y = 0f;
        StartCoroutine(Girar(jugador, Quaternion.LookRotation(haciaCamara) * Quaternion.Euler(0f, giroJugadorHombros, 0f), 1.2f));   // de frente a la cámara
        // el hombre es más alto: se corre un poquito hacia atrás para que la cámara no lo corte
        Vector3 lugarAntes = jugador.position;
        bool esHombre = jugador.GetComponentInChildren<Animator>() != null && jugador.GetComponentInChildren<Animator>().name == "HOMBRE";
        if (esHombre && atrasHombre > 0f)
            StartCoroutine(Llevar(jugador, lugarAntes - haciaCamara.normalized * atrasHombre, jugador.rotation, 1.2f, true));
        StartCoroutine(BrazosComoGuia(1f, 1.2f));   // la jugadora pone los brazos igual que el guía (más fácil de imitar)
        // la cámara da la vuelta por un lado (en arco alrededor de ellos), sin atravesarlos
        Vector3 centro = puntoPersonajes.position + Vector3.up * 3f;
        if (puntoCamaraHombros != null) yield return D.MoverCamara(puntoCamaraHombros.position, puntoCamaraHombros.rotation, 2.4f, centro);
        StartCoroutine(TituloPaso(tituloPaso3, true));
        botonHombros.interactable = false;
        PonerBannerEnMedio();
        grupoHombros.interactable = grupoHombros.blocksRaycasts = false;
        var flecha = botonHombros.transform.Find("Flecha");
        textoHombros.text = textoSube;
        var imgFlecha = flecha != null ? flecha.GetComponent<Image>() : null;
        bool conDibujo = dibujoSube != null && dibujoBaja != null && imgFlecha != null;
        if (conDibujo) { imgFlecha.sprite = dibujoSube; imgFlecha.color = Color.white; }
        if (flecha != null) flecha.localRotation = Quaternion.identity;
        // el dibujo de «bájalos» va encima, invisible, para pasar de uno a otro con un fundido
        Image imgBaja = null;
        if (conDibujo)
        {
            var copia = Instantiate(flecha.gameObject, flecha.parent);
            copia.name = "Dibujo baja (temporal)";
            imgBaja = copia.GetComponent<Image>();
            imgBaja.sprite = dibujoBaja;
            imgBaja.color = new Color(1f, 1f, 1f, 0f);
        }
        Vector3 flechaBase = flecha != null ? flecha.localPosition : Vector3.zero;
        CrearFlechasPersonajes(flecha);
        grupoHombros.gameObject.SetActive(true);
        yield return DialogoCap2.Fundir(grupoHombros, 0f, 1f, 0.4f);
        for (int paso = 0; paso < 2; paso++)
        {
            bool sube = paso == 0;
            if (!sube)
            {
                // cambio suave a «Bájalos despacio»: las flechas giran despacito y el texto se funde
                const float cambio = 0.9f;
                for (float x = 0f; x < cambio; x += Time.deltaTime)
                {
                    float k = Mathf.SmoothStep(0f, 1f, x / cambio);
                    float giro = Mathf.Lerp(0f, 180f, k);
                    if (!conDibujo && flecha != null) flecha.localRotation = Quaternion.Euler(0f, 0f, giro);
                    if (conDibujo) { imgFlecha.color = new Color(1f, 1f, 1f, 1f - k); imgBaja.color = new Color(1f, 1f, 1f, k); }   // fundido de un dibujo al otro
                    if (x >= cambio * 0.5f && textoHombros.text != textoBaja) textoHombros.text = textoBaja;
                    textoHombros.alpha = Mathf.Abs(1f - 2f * k);
                    FlechasPersonajes(true, 1f, giro);
                    yield return null;
                }
                textoHombros.text = textoBaja; textoHombros.alpha = 1f;
                if (!conDibujo && flecha != null) flecha.localRotation = Quaternion.Euler(0f, 0f, 180f);
            }
            float dur = sube ? segundosSubir : segundosBajar;
            if (sube) SonidosCap3.Whoosh(); else SonidosCap3.Soltar(0.4f);   // un sonidito que acompaña el movimiento
            for (float x = 0f; x < dur; x += Time.deltaTime)
            {
                float k = Mathf.SmoothStep(0f, 1f, x / dur);
                hombros = sube ? k : 1f - k;
                // el dibujito sube con los hombros, se queda arriba, y baja con ellos
                Vector3 alto = flechaBase + Vector3.up * subeDibujo * hombros;
                if (flecha != null) flecha.localPosition = alto;
                if (imgBaja != null) imgBaja.transform.localPosition = alto;
                Figurita(sube, x);
                FlechasPersonajes(sube, x / dur);
                yield return null;
            }
            hombros = sube ? 1f : 0f;
            if (sube) for (float x = 0f; x < segundosArriba; x += Time.deltaTime) { Figurita(true, segundosSubir + x); FlechasPersonajes(true, 1f); yield return null; }
        }
        hombros = 0f;
        StartCoroutine(TituloPaso(null, false));
        yield return DialogoCap2.Fundir(grupoHombros, 1f, 0f, 0.4f);
        grupoHombros.gameObject.SetActive(false);
        BorrarFlechasPersonajes();
        if (flecha != null) flecha.localPosition = flechaBase;
        if (imgFlecha != null) imgFlecha.color = Color.white;
        if (imgBaja != null) Destroy(imgBaja.gameObject);
        StartCoroutine(Girar(jugador, giroAntes, 1.2f));
        if (esHombre && atrasHombre > 0f) StartCoroutine(Llevar(jugador, lugarAntes, jugador.rotation, 1.2f, true));
        StartCoroutine(BrazosComoGuia(0f, 1f));
        yield return D.MoverCamara(puntoCamaraRonda.position, puntoCamaraRonda.rotation, 1.7f, centro);
        if (paredDetras != null) paredDetras.SetActive(false);
    }

    // ---- una flechita al lado de cada uno (guía y jugador), que sube y baja con sus hombros
    RectTransform[] flechasPersonajes;
    Transform[] personajesFlecha;

    void CrearFlechasPersonajes(Transform molde)
    {
        BorrarFlechasPersonajes();
        if (molde == null) return;
        personajesFlecha = new[] { D.guia, D.Jugador.transform };
        flechasPersonajes = new RectTransform[2];
        for (int i = 0; i < 2; i++)
        {
            var f = (RectTransform)Instantiate(molde.gameObject, grupoHombros.transform).transform;
            f.name = "Flechita personaje";
            f.gameObject.SetActive(true);
            f.sizeDelta = Vector2.one * tamanoFlechitas;
            var img = f.GetComponent<Image>();
            if (img != null && spriteFlechita != null) img.sprite = spriteFlechita;   // las chiquitas: la flecha redonda
            flechasPersonajes[i] = f;
        }
        FlechasPersonajes(true, 0f);   // ya en su lugar desde el primer cuadro (sin aparecer encima de la flecha grande)
    }

    void FlechasPersonajes(bool sube, float k, float giro = -1f)
    {
        if (flechasPersonajes == null) return;
        for (int i = 0; i < flechasPersonajes.Length; i++)
        {
            var f = flechasPersonajes[i];
            if (f == null) continue;
            // fijas donde las acomodaste (la cámara de frente no se mueve); suben o bajan con los hombros
            Vector2 lugar = i == 0 ? posFlechaGuia : posFlechaJugador;
            float viaje = 26f * ((sube ? Mathf.SmoothStep(0f, 1f, k) : 1f - Mathf.SmoothStep(0f, 1f, k)) - 0.5f);   // arriba al terminar de subir, y desde ahí baja (sin saltos)
            f.anchoredPosition = lugar + Vector2.up * viaje;
            f.localRotation = Quaternion.Euler(0f, 0f, giro >= 0f ? giro : (sube ? 0f : 180f));
            f.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(Time.time * 6f));
        }
    }

    void BorrarFlechasPersonajes()
    {
        if (flechasPersonajes == null) return;
        foreach (var f in flechasPersonajes) if (f != null) Destroy(f.gameObject);
        flechasPersonajes = null;
    }

    /// La figurita del letrero: el cuerpo sube con los hombros y las flechitas señalan hacia dónde.
    void Figurita(bool sube, float x)
    {
        if (cuerpoHombros != null)
        {
            if (!baseFiguraLista) { baseFigura = cuerpoHombros.anchoredPosition; baseFiguraLista = true; }
            cuerpoHombros.anchoredPosition = baseFigura + Vector2.up * subeFigura * hombros;
        }
        if (flechitasHombros == null) return;
        foreach (var f in flechitasHombros)
        {
            if (f == null) continue;
            f.localRotation = Quaternion.Euler(0f, 0f, sube ? 0f : 180f);
            f.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(x * 6f));
        }
    }
    Vector2 baseFigura; bool baseFiguraLista;

    IEnumerator Girar(Transform quien, Quaternion hacia, float dur)
    {
        Quaternion desde = quien.rotation;
        for (float x = 0f; x < dur; x += Time.deltaTime) { quien.rotation = Quaternion.Slerp(desde, hacia, Mathf.SmoothStep(0f, 1f, x / dur)); yield return null; }
        quien.rotation = hacia;
    }

    /// Después de cada ronda la perilla baja un poquito y la alarma cambia de color (rojo, naranja, menta).
    IEnumerator Bajar(int ronda)
    {
        yield return new WaitForSeconds(0.3f);
        CinematicaDescensoCap3.Sonido(sonidoBaja, volumen * (ronda == 0 ? 0.5f : 1f));
        perillaMeta = bajaRonda[Mathf.Min(ronda, bajaRonda.Length - 1)];
        if (terraza != null) terraza.meta = perillaMeta;
        if (ronda == 0)
        {
            yield return new WaitForSeconds(0.6f);
            alarmita.mirada = dialPanel;
            yield return AlarmaDice(fraseYaEsta);
            alarmita.mirada = null;
            yield return D.Guia(fraseNormal);
        }
        else if (ronda == 1)
        {
            yield return new WaitForSeconds(0.8f);
            alarmita.amarillo = naranja;                      // ya no tiembla tanto: pasa a naranja
            alarmita.Animar(AlarmitaCap4.Animo.Contenta);
            yield return new WaitForSeconds(1.2f);
            yield return D.Guia(fraseBajo);
        }
        else
        {
            yield return new WaitForSeconds(0.8f);
            alarmita.Animar(AlarmitaCap4.Animo.Tranquila);   // verde menta, ojitos cerrados: bosteza
            alarmita.sorprendida = false;
            yield return Bostezar();
            alarmita.amarillo = alarmita.menta;               // contenta, pero ya en verde menta
            alarmita.Animar(AlarmitaCap4.Animo.Contenta);
            StartCoroutine(NombreAmiga(0.8f));   // su nombre se vuelve verde, como ella
            yield return AlarmaDice(fraseTranquila);
            yield return D.Guia(fraseRepetir);
        }
        yield return D.OcultarDialogo();
    }

    /// Bosteza: se estira hacia arriba con los ojos cerrados y abre la boquita.
    IEnumerator Bostezar()
    {
        Vector3 escala = alarmita.transform.localScale;
        for (float x = 0f; x < 1.8f; x += Time.deltaTime)
        {
            float k = Mathf.Sin(Mathf.Clamp01(x / 1.8f) * Mathf.PI);
            alarmita.transform.localScale = new Vector3(escala.x * (1f - 0.05f * k), escala.y * (1f + 0.1f * k), escala.z * (1f - 0.05f * k));
            yield return null;
        }
        alarmita.transform.localScale = escala;
    }

    // ---------------------------------------------------------------- la pregunta de la visita

    /// La alarma llega al lado de los personajes y se acomoda mirando como se dejó el punto.
    IEnumerator AlarmaASentarse()
    {
        yield return alarmita.Correr(new[] { puntoSentada.position }, 4.5f, puntoCamaraPregunta.position, 0.5f);
        yield return Girar(alarmita.transform, puntoSentada.rotation, 0.8f);
    }

    IEnumerator Llevar(Transform quien, Vector3 a, Quaternion giro, float dur, bool soloLugar = false)
    {
        Vector3 desde = quien.position; Quaternion girarDesde = quien.rotation;
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / dur);
            quien.position = Vector3.Lerp(desde, a, k);
            if (!soloLugar) quien.rotation = Quaternion.Slerp(girarDesde, giro, k);
            yield return null;
        }
        quien.position = a;
        if (!soloLugar) quien.rotation = giro;
    }

    IEnumerator Decidir()
    {
        // se sienta al lado del jugador
        StartCoroutine(AlarmaASentarse());
        yield return D.Encarar(1.4f, puntoCamaraPregunta, true);
        if (puntoJugadorPregunta != null)   // el jugador queda más de frente a la cámara
            StartCoroutine(Llevar(D.Jugador.transform, puntoJugadorPregunta.position, puntoJugadorPregunta.rotation, 1.2f));
        yield return D.MoverCamara(puntoCamaraPregunta, 2f);
        yield return D.Guia(pregunta);
        yield return D.Preguntar(pregunta, opcionA, opcionB);
        Progreso.GuardarNumero(ClaveDecision, D.Respuesta + 1);
        yield return D.Guia(D.Respuesta == 0 ? respuestaA : respuestaB);
        yield return D.OcultarDialogo();
        // «Recuerda...» sale en el letrero, como en las otras salas, y el guía lo lee
        if (letrero != null) yield return Cap4Comun.MostrarLetrero(letrero, textoLetrero, fraseRecuerda);
        else yield return D.Guia(fraseRecuerda);
        RecordarPoses();
    }

    // ---- afuera quedan acomodados igual que en la pregunta (misma posición entre ellos y la cámara)
    Vector3[] posPregunta; Quaternion[] rotPregunta;

    Transform[] QuienesSeAcomodan() => new[] { D.Jugador.transform, D.guia, alarmita.transform, D.camara.transform };

    void RecordarPoses()
    {
        var quienes = QuienesSeAcomodan();
        Quaternion inv = Quaternion.Inverse(Quaternion.Euler(0f, puntoPersonajes.eulerAngles.y, 0f));
        posPregunta = new Vector3[quienes.Length]; rotPregunta = new Quaternion[quienes.Length];
        for (int i = 0; i < quienes.Length; i++)
        {
            posPregunta[i] = inv * (quienes[i].position - puntoPersonajes.position);
            rotPregunta[i] = inv * quienes[i].rotation;
        }
    }

    Vector3 PosAfuera(int i) => puntoPersonajesCierre.position + Quaternion.Euler(0f, puntoPersonajesCierre.eulerAngles.y, 0f) * posPregunta[i];
    Quaternion RotAfuera(int i) => Quaternion.Euler(0f, puntoPersonajesCierre.eulerAngles.y, 0f) * rotPregunta[i];

    // ---------------------------------------------------------------- el cierre afuera

    /// Salen: la casa ya no tiembla, está derechita y sonríe. Sale la notita del principio y la pregunta otra vez.
    IEnumerator Cierre()
    {
        var casa = llegada.casa;
        StartCoroutine(NombreAmiga(0f));   // por si se entra directo al cierre
        CinematicaDescensoCap3.Musica(llegada.musica);   // afuera vuelve la música de la llegada (con fundido)
        yield return D.CambiarEscena(() =>
        {
            if (acercamientoGuardado >= 0f) { D.acercamiento = acercamientoGuardado; acercamientoGuardado = -1f; }
            escenario.SetActive(false);
            llegada.escenario.SetActive(true);
            RenderSettings.ambientSkyColor = llegada.ambienteCielo;
            RenderSettings.ambientEquatorColor = llegada.ambienteHorizonte;
            RenderSettings.ambientGroundColor = llegada.ambienteSuelo;
            // la casa empieza todavía asustada: se va a calmar delante de nosotros
            casa.desorden = 1f; casa.temblor = 1f;
            if (caraAsustadaCasa != null) caraAsustadaCasa.SetActive(true);
            if (caraTranquilaCasa != null) caraTranquilaCasa.SetActive(false);
            if (cieloTranquilo != null) cieloTranquilo.SetActive(false);
            D.ColocarPersonajes(puntoPersonajesCierre, separacion, null, null);
            alarmita.transform.SetParent(llegada.escenario.transform, true);
            alarmita.transform.SetPositionAndRotation(puntoAlarmitaCierre.position, puntoAlarmitaCierre.rotation);
            alarmita.gameObject.SetActive(true);
            alarmita.amarillo = alarmita.menta;   // ya tranquila, en verde menta (también si se entra directo al cierre)
            alarmita.Animar(AlarmitaCap4.Animo.Contenta);
            if (posPregunta != null)   // igual que quedaron en la pregunta de la visita
            {
                var quienes = QuienesSeAcomodan();
                for (int i = 0; i < 3; i++) quienes[i].SetPositionAndRotation(PosAfuera(i), RotAfuera(i));
            }
            if (puntoJugadorAfuera != null) D.Jugador.transform.SetPositionAndRotation(puntoJugadorAfuera.position, puntoJugadorAfuera.rotation);
            if (puntoAlarmitaAfuera != null) alarmita.transform.SetPositionAndRotation(puntoAlarmitaAfuera.position, puntoAlarmitaAfuera.rotation);
            Vector3 ojos = OjosCasa();
            D.PonerCamara(ojos + camaraCasaArriba, Quaternion.LookRotation(ojos + Vector3.up * 6f - (ojos + camaraCasaArriba)));
        });
        // la cámara baja desde arriba hasta los ojitos de la casa mientras se calma; después pasa a ellos
        yield return CasaSeCalma();
        // en línea recta desde los ojitos de la casa: baja por encima de ellos sin meterse al suelo
        if (puntoCamaraAfuera != null) yield return D.MoverCamara(puntoCamaraAfuera.position, puntoCamaraAfuera.rotation, 3.2f);
        else if (posPregunta != null) yield return D.MoverCamara(PosAfuera(3), RotAfuera(3), 3.2f);
        else
        {
            yield return D.MoverCamara(puntoCamaraCierre, 3f);
            yield return D.Encarar(1.2f, puntoCamaraCierre, true);
        }

        int antes = Progreso.LeerNumero(Cap4Sala1Entrada.ClaveCreencia, 1);
        var sala1 = FindAnyObjectByType<Cap4Sala1Entrada>(FindObjectsInactive.Include);
        string dijo = sala1 != null ? (antes == 2 ? sala1.opcionB : sala1.opcionA) : "";
        textoNotita.text = "Al principio dijiste:\n" + dijo;
        notita.gameObject.SetActive(true);
        SonidosCap3.Pop();
        StartCoroutine(DialogoCap2.PopSuave(notita.transform, 0.7f));
        yield return DialogoCap2.Fundir(notita, 0f, 1f, 0.5f);
        yield return D.Guia(fraseNotita);
        yield return D.Preguntar(preguntaNotita, notitaA, notitaB);
        StartCoroutine(Cap4Comun.Apagar(notita, 0.5f));
        Progreso.GuardarNumero(ClaveCreenciaFinal, D.Respuesta + 1);
        yield return D.Guia(D.Respuesta == 0 ? respuestaNotitaA : respuestaNotitaB);
        alarmita.mirada = D.camara.transform;   // nos mira de frente, no hacia abajo
        // gira poquito: mira entre el jugador y la cámara para que se vea de frente, regordeta
        StartCoroutine(alarmita.Mirar(Vector3.Lerp(D.Jugador.transform.position, Camera.main.transform.position, 0.7f), 0.5f));
        yield return AlarmaDice(fraseGracias);
        alarmita.sorprendida = true;
        yield return AlarmaDice(fraseConmigo);
        alarmita.sorprendida = false;
        alarmita.mirada = null;
        yield return D.OcultarDialogo();
    }

    /// La alarmita habla con la boquita abierta y quieta.
    IEnumerator AlarmaDice(string frase)
    {
        alarmita.hablando = true;
        yield return D.HablaVoz("Alarma", frase, etiquetaAlarma);
        alarmita.hablando = false;
    }

    Vector3 OjosCasa()
    {
        var c = llegada.casa;
        if (c.ojos != null && c.ojos.Length >= 2) return (c.ojos[0].position + c.ojos[1].position) * 0.5f;
        return caraAsustadaCasa != null ? caraAsustadaCasa.transform.position : c.transform.position + Vector3.up * 22f;
    }

    /// La casa deja de temblar y se endereza poco a poco; a mitad de camino cambia su carita asustada por la tranquila
    /// y sale el cielo tranquilo. La cámara baja despacio desde arriba hasta sus ojitos.
    IEnumerator CasaSeCalma()
    {
        var casa = llegada.casa;
        Vector3 ojos = OjosCasa();
        Vector3 cerca = ojos + camaraCasaOjos;
        bool llego = false;
        StartCoroutine(Cap4Comun.Hacer(D.MoverCamara(cerca, Quaternion.LookRotation(ojos - cerca), segundosCasaCalma), () => llego = true));
        bool cambio = false;
        for (float x = 0f; x < segundosCasaCalma; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / segundosCasaCalma);
            casa.temblor = 1f - Mathf.SmoothStep(0f, 1f, x / (segundosCasaCalma * 0.7f));
            casa.desorden = 1f - k;
            if (!cambio && k > 0.35f)
            {
                cambio = true;
                StartCoroutine(CaraSeCalma());
                StartCoroutine(FundirCielo());
            }
            yield return null;
        }
        casa.temblor = 0f; casa.desorden = 0f;
        while (!llego) yield return null;
        yield return new WaitForSeconds(1.3f);   // se queda un momento mirándola tranquila y alegre
    }

    /// La casa cierra los ojitos despacio (como quien suspira) y los abre ya felices, sin saltos.
    IEnumerator CaraSeCalma()
    {
        var casa = llegada.casa;
        casa.sinPestanear = true;
        for (float x = 0f; x < 1.1f; x += Time.deltaTime)
        {
            casa.CerrarOjos(Mathf.SmoothStep(0f, 1f, x / 1.1f));
            yield return null;
        }
        casa.CerrarOjos(1f);
        yield return new WaitForSeconds(0.35f);
        if (caraAsustadaCasa != null) caraAsustadaCasa.SetActive(false);
        casa.CerrarOjos(0f);
        casa.sinPestanear = false;
        if (caraTranquilaCasa == null) yield break;
        var feliz = caraTranquilaCasa.transform;
        Vector3 tam = feliz.localScale;
        feliz.localScale = new Vector3(tam.x, tam.y * 0.05f, tam.z);
        caraTranquilaCasa.SetActive(true);
        SonidosCap3.Campanita();
        for (float x = 0f; x < 1f; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / 1f);
            feliz.localScale = new Vector3(tam.x, tam.y * Mathf.Lerp(0.05f, 1f, k), tam.z);
            yield return null;
        }
        feliz.localScale = tam;
    }

    /// El cielo tranquilo aparece fundiéndose sobre el de noche (con una copia transparente de su material).
    IEnumerator FundirCielo()
    {
        if (cieloTranquilo == null) yield break;
        var r = cieloTranquilo.GetComponent<Renderer>();
        if (r == null) { cieloTranquilo.SetActive(true); yield break; }
        Material original = r.sharedMaterial;
        var m = new Material(original);
        m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0f);
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.SetOverrideTag("RenderType", "Transparent");
        m.renderQueue = 2990;
        Color c = original.GetColor("_BaseColor");
        r.sharedMaterial = m;
        cieloTranquilo.SetActive(true);
        for (float x = 0f; x < segundosCielo; x += Time.deltaTime)
        {
            c.a = Mathf.SmoothStep(0f, 1f, x / segundosCielo);
            m.SetColor("_BaseColor", c);
            yield return null;
        }
        r.sharedMaterial = original;
        Destroy(m);
    }

    // ---------------------------------------------------------------- el Dial evoluciona

    /// El Dial llega en un haz de luz con chispitas (como teletransportado), brilla, gira y en un destello cambia:
    /// ya es el nuevo, sin perilla y con ventanita. La alarma brinca, se hace pequeñita y se acomoda adentro.
    IEnumerator Evolucionar()
    {
        bool cerca = false;
        StartCoroutine(Cap4Comun.Hacer(D.MoverCamara(puntoCamaraDial, 2.2f), () => cerca = true));
        var brilloViejo = MaterialesBrillo(dialViejo);
        Color dorado = new Color(1f, 0.9f, 0.7f);

        // cae el haz de luz con chispitas
        if (chispitas != null) chispitas.Play();
        SonidosCap3.Chispa();
        Vector3 hazTam = hazLuz != null ? hazLuz.transform.localScale : Vector3.one;
        for (float x = 0f; x < 0.7f; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / 0.7f);
            Tinte(hazLuz, 0.85f * k, dorado);
            if (hazLuz != null) hazLuz.transform.localScale = new Vector3(hazTam.x * Mathf.Lerp(0.3f, 1f, k), hazTam.y, hazTam.z);
            yield return null;
        }

        // el Dial se arma dentro de la luz: sale delgadito y brillante, toma su forma y se le va el brillo
        Vector3 tam = dialViejo.localScale;
        dialViejo.localScale = Vector3.zero;
        dialViejo.localRotation = Quaternion.identity;
        dialViejo.gameObject.SetActive(true);
        Brillar(brilloViejo, 1f);
        SonidosCap3.Premio();
        D.GuiaAplaude(true);
        for (float x = 0f; x < 1.4f; x += Time.deltaTime)
        {
            float k = Mathf.Clamp01(x / 1.4f);
            float ancho = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.1f, 0.85f, k));
            float alto = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.45f, k));
            dialViejo.localScale = Vector3.Scale(tam, new Vector3(Mathf.Max(0.001f, ancho * (1f + 0.12f * Mathf.Sin(ancho * Mathf.PI))),
                Mathf.Max(0.001f, alto * (1f + 0.25f * (1f - ancho))), Mathf.Max(0.001f, ancho)));
            Brillar(brilloViejo, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.4f, 1f, k)));
            Tinte(hazLuz, 0.85f * (1f - Mathf.InverseLerp(0.55f, 1f, k)), dorado);
            yield return null;
        }
        dialViejo.localScale = tam;
        Brillar(brilloViejo, 0f);
        Tinte(hazLuz, 0f, dorado);
        if (hazLuz != null) hazLuz.transform.localScale = hazTam;
        if (chispitas != null) chispitas.Stop();
        while (!cerca) yield return null;
        D.GuiaAplaude(false);
        yield return new WaitForSeconds(0.5f);

        // brilla cada vez más y gira; un destello de luz, y al apagarse ya es el nuevo
        if (luzPremio != null) luzPremio.gameObject.SetActive(true);
        if (chispitas != null) chispitas.Play();
        SonidosCap3.Chispa();
        Vector3 tamNuevo = dialNuevo.localScale;
        var brilloNuevo = MaterialesBrillo(dialNuevo);
        Vector3 tamDestello = destello != null ? destello.transform.localScale : Vector3.one;
        for (float x = 0f; x < 1.8f; x += Time.deltaTime)
        {
            float k = x / 1.8f;
            if (luzPremio != null) luzPremio.intensity = intensidadLuzPremio * k * 1.6f;
            dialViejo.localRotation = Quaternion.Euler(0f, 720f * k * k, 0f);
            dialViejo.localScale = tam * (1f + 0.12f * k);
            Brillar(brilloViejo, k * k);
            float d = Mathf.InverseLerp(0.6f, 1f, k);
            Tinte(destello, d, Color.white);
            if (destello != null) destello.transform.localScale = tamDestello * Mathf.Lerp(0.4f, 1f, d);
            yield return null;
        }
        dialViejo.gameObject.SetActive(false);
        dialNuevo.gameObject.SetActive(true);
        dialNuevo.localRotation = Quaternion.identity;
        SonidosCap3.Campanita();
        for (float x = 0f; x < 1.2f; x += Time.deltaTime)
        {
            float k = x / 1.2f;
            dialNuevo.localScale = tamNuevo * (1f + 0.2f * Mathf.Sin(k * Mathf.PI) * (1f - k));
            Brillar(brilloNuevo, 1f - k);
            Tinte(destello, 1f - Mathf.SmoothStep(0f, 1f, k), Color.white);
            if (luzPremio != null) luzPremio.intensity = intensidadLuzPremio * Mathf.Lerp(1.6f, 1f, k);
            yield return null;
        }
        dialNuevo.localScale = tamNuevo;
        Brillar(brilloNuevo, 0f);
        Tinte(destello, 0f, Color.white);
        if (destello != null) destello.transform.localScale = tamDestello;
        if (chispitas != null) chispitas.Stop();
        StartCoroutine(BajarLuzPremio(2f));   // la luz solo brilla fuerte en la animación
        yield return new WaitForSeconds(0.6f);

        // la alarma brinca hasta la ventanita, encogiéndose, y saluda desde ahí
        alarmita.Animar(AlarmitaCap4.Animo.Contenta);
        Vector3 desde = alarmita.transform.position, escala = alarmita.transform.localScale;
        Quaternion giro = alarmita.transform.rotation;
        SonidosCap3.Whoosh();
        for (float x = 0f; x < 1.1f; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / 1.1f);
            alarmita.transform.position = Vector3.Lerp(desde, ventanita.position, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 4f;
            alarmita.transform.localScale = escala * Mathf.Lerp(1f, escalaEnVentanita, k);
            alarmita.transform.rotation = Quaternion.Slerp(giro, ventanita.rotation, k);
            yield return null;
        }
        alarmita.transform.SetParent(ventanita, true);
        alarmita.transform.localPosition = Vector3.zero;
        alarmita.transform.localRotation = Quaternion.identity;
        SonidosCap3.Pop();
        yield return new WaitForSeconds(1.2f);

        // el banner con «Recibir»: el Dial sube con su lucecita y el letrero sale debajo (como en el capítulo 3)
        Transform premio = dialNuevo.parent;
        girandoDial = true;   // se mece despacito para que se vea su grosor
        Vector3 premioAbajo = premio.position, premioTam = premio.localScale;
        Vector3 premioArriba = premioAbajo + Camera.main.transform.up * subirDialLogro;
        SonidosCap3.Whoosh();
        yield return MoverPremio(premio, premioAbajo, premioArriba, premioTam, premioTam * achicarDialLogro, 0.8f);
        var rtLogro = (RectTransform)panelLogro.transform;
        rtLogro.anchorMin = rtLogro.anchorMax = new Vector2(0.5f, 0f);
        rtLogro.anchoredPosition = new Vector2(0f, altoPanelLogro);
        recibido = false;
        panelLogro.gameObject.SetActive(true);
        VozGuia.Decir(vozPanel);
        StartCoroutine(DialogoCap2.PopSuave(panelLogro.transform, 0.8f));
        yield return DialogoCap2.Fundir(panelLogro, 0f, 1f, 0.5f);
        panelLogro.interactable = panelLogro.blocksRaycasts = true;
        for (float t = 0f; !recibido; t += Time.deltaTime)
        {
            botonRecibir.transform.localScale = Vector3.one * (1f + 0.05f * Mathf.Sin(t * 4f));
            yield return null;
        }
        VozGuia.Callar();
        SonidosCap3.Click();
        botonRecibir.transform.localScale = Vector3.one;
        if (spriteRecibido != null) botonRecibir.GetComponent<Image>().sprite = spriteRecibido;
        yield return CinematicaDescensoCap3.PopBoton((RectTransform)botonRecibir.transform, 0.3f);
        yield return new WaitForSeconds(0.6f);
        panelLogro.interactable = panelLogro.blocksRaycasts = false;
        yield return DialogoCap2.Fundir(panelLogro, 1f, 0f, 0.4f);
        panelLogro.gameObject.SetActive(false);
        yield return MoverPremio(premio, premioArriba, premioAbajo, premioTam * achicarDialLogro, premioTam, 0.8f);
        StartCoroutine(MoverLocal(dialNuevo, dialEnDialogo, 0.8f));   // un poquito más arriba, para verlo bien mientras hablan
        Progreso.Marcar(ClaveDialEvolucionado);
        girandoDial = true;
    }

    IEnumerator BajarLuzPremio(float dur)
    {
        if (luzPremio == null) yield break;
        float desde = luzPremio.intensity, hasta = intensidadLuzPremio * luzPremioDespues;
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            luzPremio.intensity = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / dur));
            yield return null;
        }
        luzPremio.intensity = hasta;
    }

    /// Medida de algo en el mundo (todo lo que se ve de él).
    static Bounds Medir(Transform t)
    {
        var rs = t.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return new Bounds(t.position, Vector3.one);
        Bounds b = rs[0].bounds;
        foreach (var r in rs) if (!(r is ParticleSystemRenderer)) b.Encapsulate(r.bounds);
        return b;
    }

    /// El Dial sube y baja suavecito al ladito del explorador.
    static IEnumerator Flotar(Transform t)
    {
        Vector3 baseLocal = t.localPosition;
        Vector3 subir = t.parent != null ? t.parent.InverseTransformVector(Vector3.up) : Vector3.up;
        for (float x = 0f; t != null; x += Time.deltaTime)
        {
            t.localPosition = baseLocal + subir * (0.12f * Mathf.Sin(x * 2.2f));
            yield return null;
        }
    }

    /// El nombre «ALARMA» del diálogo cambia de rojo a verde menta (solo la letra, la casilla no).
    IEnumerator NombreAmiga(float dur)
    {
        if (etiquetaAlarma == null) yield break;
        var texto = etiquetaAlarma.GetComponentInChildren<TMP_Text>(true);
        if (texto == null) yield break;
        Color desde = texto.color;
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            texto.color = Color.Lerp(desde, colorNombreAmiga, Mathf.SmoothStep(0f, 1f, x / dur));
            yield return null;
        }
        texto.color = colorNombreAmiga;
    }

    static IEnumerator MoverLocal(Transform t, Vector3 hasta, float dur)
    {
        Vector3 desde = t.localPosition;
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            t.localPosition = Vector3.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, x / dur));
            yield return null;
        }
        t.localPosition = hasta;
    }

    static IEnumerator MoverPremio(Transform p, Vector3 desde, Vector3 hasta, Vector3 tamDesde, Vector3 tamHasta, float dur)
    {
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / dur);
            p.position = Vector3.Lerp(desde, hasta, k);
            p.localScale = Vector3.Lerp(tamDesde, tamHasta, k);
            yield return null;
        }
        p.position = hasta;
        p.localScale = tamHasta;
    }

    /// Copias de los materiales del Dial que pueden brillar (para que se vea luminoso al aparecer y al cambiar).
    static List<Material> MaterialesBrillo(Transform t)
    {
        var lista = new List<Material>();
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
            foreach (var m in r.materials)
                if (m.HasProperty("_EmissionColor"))
                {
                    m.EnableKeyword("_EMISSION");
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                    m.SetColor("_EmissionColor", Color.black);
                    lista.Add(m);
                }
        return lista;
    }

    static void Brillar(List<Material> lista, float k)
    {
        Color c = new Color(1f, 0.93f, 0.8f) * (1.4f * k);
        foreach (var m in lista) m.SetColor("_EmissionColor", c);
    }

    /// Prende o apaga suavecito una luz hecha con una imagen (el haz o el destello).
    static void Tinte(Renderer r, float alfa, Color c)
    {
        if (r == null) return;
        r.gameObject.SetActive(alfa > 0.001f);
        c.a = alfa;
        r.material.SetColor("_BaseColor", c);
    }

    IEnumerator Despedida()
    {
        yield return D.Guia(fraseVentanita);
        yield return D.Guia(fraseDescubriste);
        yield return AlarmaDice(fraseAdonde);
        yield return D.Guia(fraseApenas);
        yield return D.OcultarDialogo();

        // el Dial vuela pequeñito hasta el ladito del explorador y se queda flotando con él; la cámara los ve a todos
        Transform camFinal = puntoCamaraFinal != null ? puntoCamaraFinal : puntoCamaraCierre;
        StartCoroutine(D.MoverCamara(camFinal, 1.8f));
        Transform premio = dialNuevo.parent;
        Transform jugador = D.Jugador.transform;
        Bounds cuerpo = Medir(jugador);
        Bounds dial = Medir(dialNuevo);
        Vector3 derecha = camFinal.right; derecha.y = 0f; derecha.Normalize();
        float lado = Vector3.Dot(jugador.position - D.guia.position, derecha) >= 0f ? 1f : -1f;   // del lado contrario al guía
        Vector3 tam = premio.localScale;
        float escala = cuerpo.size.y * altoDialAlLado / Mathf.Max(0.01f, dial.size.y);
        Vector3 alLado = derecha * lado * (cuerpo.extents.x * 0.8f + dial.extents.x * escala) + Vector3.up * (cuerpo.size.y * 0.5f);
        Vector3 desde = premio.position, hasta = new Vector3(jugador.position.x, cuerpo.min.y, jugador.position.z) + alLado;
        Vector3 centroDial = dial.center - premio.position;   // el centro del Dial no está justo en su punto
        float luzAntes = luzPremio != null ? luzPremio.intensity : 0f;
        SonidosCap3.Whoosh();
        StartCoroutine(MoverLocal(dialNuevo, dialAlLado, 1.8f));
        for (float x = 0f; x < 1.8f; x += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0f, 1f, x / 1.8f);
            float e = Mathf.Lerp(1f, escala, k);
            premio.localScale = tam * e;
            premio.position = Vector3.Lerp(desde, hasta - centroDial * escala, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * 3f;
            if (luzPremio != null) luzPremio.intensity = luzAntes * (1f - k);
            yield return null;
        }
        premio.position = hasta - centroDial * escala;
        premio.SetParent(jugador, true);   // va con el explorador
        SonidosCap3.Pop();

        // baile: el jugador baila, el guía aplaude y la alarma brinca feliz en su ventanita
        yield return new WaitForSeconds(0.3f);
        StartCoroutine(CinematicaDescensoCap3.MusicaUnaVezSuave(musicaCelebracion, volumenCelebracion, subidaCelebracion));
        if (D.AnimJugador != null && D.AnimJugador.isActiveAndEnabled) D.AnimJugador.CrossFade(D.animAlegreJugador, 0.2f);
        D.GuiaAplaude(true);
        StartCoroutine(D.MoverCamara(camFinal.position + camFinal.forward * 0.8f, camFinal.rotation, 9f));
        StartCoroutine(Flotar(premio));
        alarmita.Animar(AlarmitaCap4.Animo.Tranquila);   // ojitos cerrados, feliz y tranquila en su ventanita
        yield return new WaitForSeconds(4f);
        D.GuiaAplaude(false);
        Progreso.CompletarCapitulo(4);
    }

    // ---------------------------------------------------------------- ayudas

    void Pintar(Renderer r, Color c) { bloque.SetColor("_BaseColor", c); r.SetPropertyBlock(bloque); }

    Vector3 EnPantalla(Vector3 mundo)
    {
        var lienzo = manito.GetComponentInParent<Canvas>().rootCanvas;
        Camera camUI = lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera;
        RectTransformUtility.ScreenPointToWorldPointInRectangle((RectTransform)manito.parent, D.camara.WorldToScreenPoint(mundo), camUI, out Vector3 p);
        return p;
    }
}
