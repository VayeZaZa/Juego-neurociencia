using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Capítulo 4 · Llegada. Primero se ve la casa asustada y la cámara baja hasta los personajes, que llegan
/// caminando con la portada encima. Conversan, se abre la puerta y entran. Al terminar llama a la Sala 1.
/// </summary>
public class Cap4Llegada : MonoBehaviour
{
    [Header("Escena")]
    public GameObject escenario;
    public CasaVivaCap4 casa;
    public Transform puntoPersonajes;
    public Vector3 separacion = new Vector3(1.9f, 0f, 0f);
    public Transform inicioCaminata;
    [Tooltip("Recorrido de la cámara al comenzar (al final llega al plano general)")]
    public Transform[] recorrido;
    [Tooltip("Plano de la conversación")]
    public Transform puntoCamara;
    [Tooltip("Plano para mirar la casa completa")]
    public Transform puntoCamaraCasa;
    [Tooltip("Lo primero que se mira: la cara de la casa")]
    public Transform mirarCasa;
    public float velocidadCaminata = 2.8f;
    public float extraRecorrido = 2.5f;

    [Header("Entrar a la casa (con el color de la puerta)")]
    public Cap4Sala1Entrada sala1;
    [Tooltip("Segundos que tarda la cámara en llegar a la puerta")]
    public float tiempoHaciaPuerta = 5.5f;
    [Tooltip("A qué distancia de la puerta termina el acercamiento")]
    public float distanciaPuerta = 11f;
    [Tooltip("Segundos que tarda el color de la puerta en cubrir la pantalla (cuando la cámara ya llegó)")]
    public float duracionFundido = 1.2f;
    [Tooltip("El mismo color de la puerta")]
    public Color colorPuerta = new Color(0.98f, 0.855f, 0.675f);

    [Header("Luz ambiente de la noche (solo afuera)")]
    public Color ambienteCielo = new Color(0.50f, 0.50f, 0.80f);
    public Color ambienteHorizonte = new Color(0.64f, 0.52f, 0.72f);
    public Color ambienteSuelo = new Color(0.38f, 0.40f, 0.56f);

    [Header("Portada")]
    public CanvasGroup portada;
    public float retrasoPortada = 1.5f;
    public float tiempoPortada = 3f;

    [Header("Sonido")]
    public AudioClip musica;
    public AudioClip sonidoAlarma;
    [Range(0f, 1f)] public float volumenAlarma = 0.18f;
    public float cadaCuantoSuena = 4.5f;
    [Tooltip("Suena cuando el color de la puerta cubre la pantalla")]
    public AudioClip sonidoEntrar;
    [Range(0f, 1f)] public float volumenEntrar = 0.5f;

    [Header("Frases ({nombre} = nombre, {o} = o/a)")]
    [TextArea] public string fraseSaludo = "¡Wow, {nombre}! Mira esa casa... ¡está temblando!";
    [TextArea] public string fraseVidrio = "¿Te acuerdas del vidrio en el pie? Aquí no hay ninguno, y aun así la alarma sigue sonando.";
    [TextArea] public string fraseEntremos = "Entremos a ver qué le pasa.";

    [Header("Al terminar (Sala 1)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Salta la llegada y empieza directo en la Sala 1")]
    public bool empezarEnSala1 = false;
    [Tooltip("Empieza directo en la Sala 2 (las radiografías)")]
    public bool empezarEnSala2 = false;
    public Cap4Sala2Radiografias sala2;
    [Tooltip("Empieza directo en la Sala 3 (las cuatro habitaciones)")]
    public bool empezarEnSala3 = false;
    public Cap4Sala3Habitaciones sala3;
    public Cap4Sala4Panel sala4;

    public const string ClavePrueba = "Cap4_Prueba";

    DialogoCap2 D => DialogoCap2.I;
    bool suena;
    Color[] ambienteAdentro;

    IEnumerator Start()
    {
        if (portada != null) { portada.alpha = 0f; portada.gameObject.SetActive(false); }
        yield return null;   // que DialogoCap2 termine su Awake
        ambienteAdentro = new[] { RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor };
#if UNITY_EDITOR
        // menú «Prueba Cap 4» de arriba: 1–3 = salas; 11 y 12 = cambio de puerta en la Sala 3
        int prueba = UnityEditor.EditorPrefs.GetInt(ClavePrueba, 0);
        if ((prueba == 4 || prueba == 5) && sala4 != null) { escenario.SetActive(false); sala4.Empezar(prueba == 5); yield break; }
        if (prueba == 6 && sala4 != null) { escenario.SetActive(false); sala4.EmpezarEnRondas(); yield break; }
        if (prueba > 0) { empezarEnSala1 = prueba == 1; empezarEnSala2 = prueba == 2; empezarEnSala3 = prueba == 3 || prueba > 10; }
        if (empezarEnSala3 && sala3 != null) { escenario.SetActive(false); sala3.Empezar(); yield break; }
        if (empezarEnSala2 && sala2 != null) { escenario.SetActive(false); sala2.Empezar(); yield break; }
        if (empezarEnSala1)
        {
            var tapa = D.fundidoNegro.GetComponent<UnityEngine.UI.Image>();
            Color antes = tapa.color;
            tapa.color = colorPuerta;
            D.fundidoNegro.gameObject.SetActive(true);
            D.fundidoNegro.alpha = 1f;
            yield return Adentro(antes);
            yield break;
        }
#endif
        yield return Secuencia();
    }

    IEnumerator Secuencia()
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        RenderSettings.ambientSkyColor = ambienteCielo;
        RenderSettings.ambientEquatorColor = ambienteHorizonte;
        RenderSettings.ambientGroundColor = ambienteSuelo;
        Vector3 lado = puntoPersonajes.rotation * separacion;
        Vector3 j = puntoPersonajes.position - lado, g = puntoPersonajes.position + lado;
        Vector3 atras = inicioCaminata.position - puntoPersonajes.position;
        bool llegaron = false, camaraLista = false, tituloListo = false;

        yield return D.CambiarEscena(() =>
        {
            escenario.SetActive(true);
            D.ColocarPersonajes(puntoPersonajes, separacion, null, null);
            float dur = atras.magnitude / Mathf.Max(0.1f, velocidadCaminata);
            StartCoroutine(Hacer(D.CaminarJuntos(j + atras, j, g + atras, g, velocidadCaminata), () => llegaron = true));
            StartCoroutine(Hacer(D.RecorridoCamara(Recorrido(), dur + extraRecorrido, MitadPersonajes, mirarCasa), () => camaraLista = true));
        });
        suena = true;
        StartCoroutine(SonarCasa());
        StartCoroutine(Hacer(MostrarPortada(), () => tituloListo = true));
        while (!llegaron) yield return null;
        yield return D.Encarar(1.1f, puntoCamara);
        while (!camaraLista || !tituloListo) yield return null;

        // la cámara muestra la casa completa mientras el guía habla de ella, y después vuelve con ellos
        yield return D.MoverCamara(puntoCamaraCasa, 2.2f);
        yield return D.Guia(fraseSaludo);
        yield return D.OcultarDialogo();
        yield return D.MoverCamara(puntoCamara, 2.2f);
        yield return D.Guia(fraseVidrio);
        yield return D.Guia(fraseEntremos);
        yield return D.OcultarDialogo();

        // se abre la puerta, la música se va apagando y caminan hacia ella
        if (MusicManager.Instance != null) MusicManager.Instance.DetenerMusica();
        SonidosCap3.Puerta();
        StartCoroutine(casa.AbrirPuerta(2.4f));
        yield return new WaitForSeconds(1.4f);
        yield return Entrar(j, g);
    }

    /// Caminan hacia la puerta, la cámara se adelanta hasta un primer plano de ella y ahí su color cubre la pantalla,
    /// y al aclararse ya vienen caminando adentro.
    IEnumerator Entrar(Vector3 j, Vector3 g)
    {
        Vector3 avance = puntoPersonajes.forward * 45f;
        var caminata = StartCoroutine(D.CaminarJuntos(j, j + avance, g, g + avance, velocidadCaminata, 0.6f));
        var cerca = new GameObject("Camara hacia la puerta").transform;
        cerca.SetPositionAndRotation(casa.transform.position - puntoPersonajes.forward * distanciaPuerta + Vector3.up * 6.6f, puntoPersonajes.rotation);
        // viaja en un arco suave por encima de ellos, para no atravesarlos
        Vector3 pivote = (puntoCamara.position + cerca.position) * 0.5f + Vector3.down * 120f;
        bool camaraQuieta = false;
        StartCoroutine(Hacer(D.MoverCamara(cerca.position, cerca.rotation, tiempoHaciaPuerta, pivote), () => camaraQuieta = true));
        yield return new WaitForSeconds(Mathf.Max(0f, tiempoHaciaPuerta - 0.7f));

        suena = false;
        var tapa = D.fundidoNegro.GetComponent<UnityEngine.UI.Image>();
        Color colorAntes = tapa.color;
        tapa.color = colorPuerta;
        CinematicaDescensoCap3.Sonido(sonidoEntrar, volumenEntrar);
        yield return DialogoCap2.Fundir(D.fundidoNegro, 0f, 1f, duracionFundido);
        while (!camaraQuieta) yield return null;

        StopCoroutine(caminata);
        Destroy(cerca.gameObject);
        yield return Adentro(colorAntes);
    }

    /// Con la pantalla cubierta se cambia de lugar; al aclararse ya vienen caminando adentro.
    IEnumerator Adentro(Color colorAntes)
    {
        var tapa = D.fundidoNegro.GetComponent<UnityEngine.UI.Image>();
        sala1.PrepararAdentro();
        Terminar();
        Transform general = sala1.puntoCamaraGeneral;
        D.PonerCamara(sala1.puntoCamaraInicio);   // detrás de los dos, para verlos entrar juntos
        yield return new WaitForSeconds(0.2f);
        StartCoroutine(D.MoverCamara(general, 4.6f));
        yield return DialogoCap2.Fundir(D.fundidoNegro, 1f, 0f, 1.3f);
        D.fundidoNegro.blocksRaycasts = false;
        tapa.color = colorAntes;
    }

    void Terminar()
    {
        suena = false;
        RenderSettings.ambientSkyColor = ambienteAdentro[0];
        RenderSettings.ambientEquatorColor = ambienteAdentro[1];
        RenderSettings.ambientGroundColor = ambienteAdentro[2];
        escenario.SetActive(false);
        alTerminar?.Invoke();
    }

    IEnumerator SonarCasa()
    {
        while (suena)
        {
            if (D.panelDialogo == null || !D.panelDialogo.activeSelf) CinematicaDescensoCap3.Sonido(sonidoAlarma, volumenAlarma);
            yield return new WaitForSeconds(cadaCuantoSuena);
        }
    }

    Transform[] Recorrido()
    {
        var r = new Transform[recorrido.Length + 1];
        recorrido.CopyTo(r, 0);
        r[recorrido.Length] = puntoCamara;
        return r;
    }

    Vector3 MitadPersonajes() => (D.Jugador.transform.position + D.guia.position) * 0.5f + Vector3.up * 4f;

    IEnumerator MostrarPortada()
    {
        if (portada == null) yield break;
        yield return new WaitForSeconds(retrasoPortada);
        yield return DialogoCap2.Fundir(portada, 0f, 1f, 1.5f);
        yield return new WaitForSeconds(tiempoPortada);
        yield return DialogoCap2.Fundir(portada, 1f, 0f, 1f);
        portada.gameObject.SetActive(false);
    }

    static IEnumerator Hacer(IEnumerator rutina, System.Action alFinal)
    {
        yield return rutina;
        alFinal?.Invoke();
    }
}
