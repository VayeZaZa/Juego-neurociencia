using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2 (versión 2.0): diálogo, preguntas, personajes, cámara y fundidos compartidos por todas las salas.
/// Va UNO en la escena (objeto «CONTROLADORES CAP 2/Dialogo»). Las salas lo usan así:
///   yield return D.Guia("frase");            // el guía habla (con voz) y sigue solo (RitmoDialogo: Continuar solo sale si se pide con PedirBoton)
///   yield return D.Preguntar("¿…?", "A", "B"); int r = D.Respuesta;   // 0 = A, 1 = B
/// En las frases: {nombre} = nombre del jugador, {o} = o/a según el avatar (ej: «segur{o}»).
/// </summary>
public class DialogoCap2 : MonoBehaviour
{
    public static DialogoCap2 I { get; private set; }

    [Header("Personajes")]
    public GameObject avatarHombre;
    public GameObject avatarMujer;
    public Transform guia;
    public Animator animGuia;
    public string animIdleJugador = "Happy Idle";
    public string animAlegreJugador = "Excited";
    public string animIdleGuia = "Fishing Idle";
    public string animSaludoGuia = "Greeting";
    public string animAplaudirGuia = "Clapping";
    [Tooltip("Al quedar de pie: cuánto se gira el guía hacia la cámara (0 = mira al jugador, 1 = mira a la cámara)")]
    [Range(0f, 1f)] public float aperturaGuia = 0.5f;
    [Tooltip("Cuánto se gira el jugador hacia la cámara (bajo = mira al guía)")]
    [Range(0f, 1f)] public float aperturaJugador = 0.2f;

    [Header("Cámara")]
    public Camera camara;
    [Tooltip("En Play: márcalo para mover la cámara tú misma (el script deja de moverla). Copia su Transform y luego desmárcalo")]
    public bool camaraLibre = false;
    [Tooltip("La cámara se acerca despacito en cada plano y respira un poco (para que nada se sienta quieto)")]
    public bool camaraViva = true;
    [Tooltip("Cuánto se acerca la cámara durante un plano")]
    public float acercamiento = 0.6f;
    [Tooltip("Segundos que tarda ese acercamiento")]
    public float duracionAcercamiento = 12f;
    [Tooltip("Balanceo suave (como cámara en mano muy tranquila)")]
    public float balanceo = 0.05f;

    [Header("Planos al hablar (sobre el hombro)")]
    [Tooltip("Distancia detrás de la cabeza de quien escucha")]
    public float distanciaHombro = 2.4f;
    [Tooltip("Cuánto se corre la cámara hacia el lado")]
    public float ladoHombro = 1.3f;
    [Tooltip("Altura de la cámara respecto a la cabeza de quien escucha")]
    public float alturaHombro = 0.25f;
    public float duracionCambioPlano = 1f;

    [Header("Diálogo")]
    public GameObject panelDialogo;
    public TMP_Text textoNombre;
    public TMP_Text textoDialogo;
    public Button botonContinuar;
    [Tooltip("Versión verde del botón Continuar (check)")]
    public Sprite spriteCheck;
    public float velocidadEscritura = 0.035f;

    [Header("Preguntas de 2 opciones")]
    public GameObject panelRespuestas;
    public TMP_Text textoPregunta;
    public Button[] botonesRespuesta;
    public TMP_Text[] textosRespuesta;
    public GameObject[] checksRespuesta;
    public Button botonConfirmar;

    [Tooltip("Las mismas preguntas pero a la derecha de la pantalla (para no tapar lo que hay que mirar)")]
    public PanelPreguntas preguntasAlLado;

    [System.Serializable]
    public class PanelPreguntas
    {
        public GameObject panel;
        public TMP_Text pregunta;
        public Button[] botones;
        public TMP_Text[] textos;
        public GameObject[] checks;
        public Button confirmar;
    }

    [Header("Fundido")]
    public CanvasGroup fundidoNegro;
    public float duracionFundido = 0.8f;
    [Tooltip("Mapa que sale al pasar de una sala a otra (vacío = solo el negro)")]
    public Cap2Mapa mapa;
    [Tooltip("Segundos en negro entre una escena y otra")]
    public float esperaEnNegro = 0.6f;

    /// <summary>Opción elegida en la última pregunta (0 = primera, 1 = segunda).</summary>
    public int Respuesta { get; private set; } = -1;
    public GameObject Jugador { get; private set; }
    public Animator AnimJugador { get; private set; }

    /// <summary>Temblor de la cámara (0 = quieta, 1 = la casa se sacude).</summary>
    [System.NonSerialized] public float sacudida;

    bool continuarPulsado, confirmado, sinContinuar;
    PanelPreguntas centro, actual;

    // cámara viva: el plano "base" y lo que le suma el acercamiento/balanceo
    Vector3 basePos;
    Quaternion baseRot;
    float tiempoPlano;
    bool hayBase;

    // plano general (y el giro detrás del jugador solo al preguntar)
    Transform planoGeneral;

    void Awake()
    {
        I = this;
        Jugador = Progreso.Avatar == 2 ? avatarMujer : avatarHombre;
        if (avatarHombre != null) avatarHombre.SetActive(Jugador == avatarHombre);
        if (avatarMujer != null) avatarMujer.SetActive(Jugador == avatarMujer);
        AnimJugador = Jugador != null ? Jugador.GetComponent<Animator>() : null;
        // "Excited" trae giro propio: sin esto el jugador se va girando con cada celebración
        if (AnimJugador != null) AnimJugador.applyRootMotion = false;
        if (animGuia != null) animGuia.applyRootMotion = false;

        if (botonContinuar != null) { botonContinuar.onClick.AddListener(() => continuarPulsado = true); botonContinuar.gameObject.SetActive(false); }
        centro = new PanelPreguntas
        {
            panel = panelRespuestas, pregunta = textoPregunta, botones = botonesRespuesta,
            textos = textosRespuesta, checks = checksRespuesta, confirmar = botonConfirmar
        };
        actual = centro;
        foreach (var p in new[] { centro, preguntasAlLado })
        {
            if (p == null || p.panel == null) continue;
            var este = p;
            for (int i = 0; i < p.botones.Length; i++)
            {
                int n = i;
                if (p.botones[i] != null) p.botones[i].onClick.AddListener(() => { if (actual == este) Seleccionar(n); });
            }
            if (p.confirmar != null) p.confirmar.onClick.AddListener(() => { if (actual == este) Confirmar(); });
            p.panel.SetActive(false);
        }
        if (panelDialogo != null) panelDialogo.SetActive(false);
        if (fundidoNegro != null) { fundidoNegro.gameObject.SetActive(true); fundidoNegro.alpha = 1f; fundidoNegro.blocksRaycasts = true; }
        GuiaHablando(false);
    }

    void OnDestroy() { if (I == this) I = null; }

    // ---------------------------------------------------------------- hablar

    /// <summary>El guía dice la frase (con su voz) y sigue solo; si se pidió botón (RitmoDialogo.PedirBoton), espera Continuar.
    /// Si la frase está vacía, no hace nada.</summary>
    public IEnumerator Guia(string frase, bool saludo = false)
    {
        if (string.IsNullOrEmpty(frase)) yield break;
        yield return GuiaSinEsperar(frase, saludo);
        yield return EsperarContinuar();
    }

    /// <summary>El guía dice la frase pero no espera Continuar (útil antes de una pregunta o un botón).</summary>
    public IEnumerator GuiaSinEsperar(string frase, bool saludo = false)
    {
        if (string.IsNullOrEmpty(frase)) yield break;
        yield return PlanoAlHablar(true);
        if (saludo && animGuia != null && animGuia.isActiveAndEnabled)
        {
            animGuia.CrossFade(animSaludoGuia, 0.3f);
            yield return new WaitForSeconds(0.8f);
        }
        GuiaHablando(true);
        yield return Escribir("GUÍA", frase);
        GuiaHablando(false);
    }

    /// <summary>El guía habla sin botón Continuar (el jugador debe tocar otra cosa, como el botón del filtro).</summary>
    public IEnumerator GuiaSinContinuar(string frase)
    {
        if (string.IsNullOrEmpty(frase)) yield break;
        yield return PlanoAlHablar(true);
        sinContinuar = true;
        GuiaHablando(true);
        yield return Escribir("GUÍA", frase);
        GuiaHablando(false);
    }

    /// <summary>Línea del jugador (sin voz) y espera Continuar.</summary>
    public IEnumerator HablaJugador(string frase)
    {
        if (string.IsNullOrEmpty(frase)) yield break;
        yield return PlanoAlHablar(false);
        yield return Escribir(Progreso.NombreJugador.ToUpper(), frase);
        yield return EsperarContinuar();
    }

    /// <summary>Habla otro personaje (por ejemplo, una voz de la Sala 3) y espera Continuar. No mueve la cámara.</summary>
    /// etiqueta: nombre ya hecho, con su color y acomodado en la casilla (si no se da, se escribe el nombre normal)
    public IEnumerator HablaVoz(string nombre, string frase, GameObject etiqueta = null)
    {
        if (string.IsNullOrEmpty(frase)) yield break;
        yield return Escribir(nombre.ToUpper(), frase, etiqueta);
        yield return EsperarContinuar();
    }

    /// <summary>Igual que HablaVoz, pero sin botón: cuando termina de hablar, sigue solo.</summary>
    public IEnumerator HablaVozYSigue(string nombre, string frase, GameObject etiqueta = null)
    {
        if (string.IsNullOrEmpty(frase)) yield break;
        sinContinuar = true;
        float inicio = Time.time;
        yield return Escribir(nombre.ToUpper(), frase, etiqueta);
        yield return TerminarDeLeer(frase, inicio);
    }

    /// <summary>El guía dice algo corto y sigue solo, sin botón Continuar (para no cortar el juego).</summary>
    public IEnumerator GuiaYSigue(string frase)
    {
        float inicio = Time.time;
        yield return GuiaSinContinuar(frase);
        yield return TerminarDeLeer(frase, inicio);
    }

    /// Espera a que acabe la voz y un respiro; si la frase no tiene voz, el tiempo de leerla con calma.
    IEnumerator TerminarDeLeer(string frase, float inicio)
    {
        if (string.IsNullOrEmpty(frase)) yield break;
        if (VozGuia.Hablando) yield return VozGuia.EsperarFin();
        else while (Time.time - inicio < 1.2f + frase.Length * 0.065f) yield return null;
        yield return new WaitForSeconds(RitmoDialogo.Pausa);
    }

    /// <summary>El guía lee en voz alta la frase de un letrero (sin cuadro de diálogo). Espera lo que dure la voz
    /// o el tiempo de leerla con calma, lo que sea más largo.</summary>
    public IEnumerator LeerBanner(string frase, float minimo = 3.5f, bool gesticula = true)
    {
        float espera = Mathf.Max(minimo, frase.Length * 0.065f);
        if (VozGuia.Decir(frase)) espera = Mathf.Max(espera, VozGuia.Duracion + 0.5f);
        if (gesticula) GuiaHablando(true);
        yield return new WaitForSeconds(espera);
        if (gesticula) GuiaHablando(false);
    }

    public void GuiaHablando(bool hablando)
    {
        guiaHabla = hablando;
        if (animGuia == null || !animGuia.isActiveAndEnabled) return;
        if (TieneParametro(animGuia, "Hablando")) animGuia.SetBool("Hablando", hablando);
    }

    public void GuiaAplaude(bool si)
    {
        bool antes = guiaAplaude;
        guiaAplaude = si;
        if (animGuia == null || !animGuia.isActiveAndEnabled) return;
        if (si) animGuia.CrossFadeInFixedTime(animAplaudirGuia, 0.3f);
        else if (antes) animGuia.CrossFadeInFixedTime(animIdleGuia, 0.4f);
    }

    bool guiaAplaude;

    /// El clip de aplaudir vuelve solo a idle al terminar: mientras deba aplaudir, se repite antes de que acabe.
    void SeguirAplaudiendo()
    {
        if (!guiaAplaude || animGuia == null || !animGuia.isActiveAndEnabled || animGuia.IsInTransition(0)) return;
        var estado = animGuia.GetCurrentAnimatorStateInfo(0);
        if (!estado.IsName(animAplaudirGuia)) animGuia.CrossFadeInFixedTime(animAplaudirGuia, 0.25f);
        else if (estado.normalizedTime > 0.8f) animGuia.CrossFadeInFixedTime(animAplaudirGuia, 0.15f, 0, 0f);
    }

    public static string Completar(string frase) =>
        frase.Replace("{nombre}", Progreso.NombreJugador).Replace("{o}", Progreso.Avatar == 2 ? "a" : "o");

    IEnumerator Escribir(string nombre, string frase, GameObject etiqueta = null)
    {
        if (panelDialogo == null || textoDialogo == null) yield break;
        panelDialogo.SetActive(true);
        continuarPulsado = false;
        MostrarContinuar(!sinContinuar && !RitmoDialogo.Automatico);
        sinContinuar = false;
        bool conVoz = false;
        if (nombre == "GUÍA" || etiqueta != null) conVoz = VozGuia.Decir(frase); else VozGuia.Callar();
        RitmoDialogo.Empezar(frase, conVoz, textoDialogo);
        PonerNombre(nombre, etiqueta);
        textoDialogo.text = PalabrasResaltadas.Aplicar(Completar(frase));
        textoDialogo.maxVisibleCharacters = 0;
        AjustarLetra();
        int total = textoDialogo.textInfo.characterCount;   // sin contar las etiquetas de color
        if (conVoz)
        {
            // el texto aparece al ritmo de la voz
            float[] cuando = TiemposDeLetras(textoDialogo.textInfo, VozGuia.Marcas, VozGuia.Duracion);
            int van = 0;
            while (van < total && !continuarPulsado && !RitmoDialogo.Saltado)
            {
                float t = VozGuia.Hablando ? VozGuia.Tiempo : float.MaxValue;
                while (van < total && cuando[van] <= t) van++;
                textoDialogo.maxVisibleCharacters = van;
                yield return null;
            }
        }
        else for (int i = 1; i <= total && !continuarPulsado && !RitmoDialogo.Saltado; i++)
        {
            textoDialogo.maxVisibleCharacters = i;
            yield return new WaitForSeconds(velocidadEscritura);
        }
        textoDialogo.maxVisibleCharacters = total;
    }

    /// Segundo en que debe aparecer cada letra. Con marcas, cada palabra empieza cuando la voz la dice;
    /// sin marcas, se reparte la duración del audio dejando pausas en comas y puntos.
    public static float[] TiemposDeLetras(TMP_TextInfo info, float[] marcas, float duracion)
    {
        int n = info.characterCount;
        var r = new float[n];
        var letra = new char[n];
        int palabras = 0;
        for (int i = 0; i < n; i++)
        {
            letra[i] = info.characterInfo[i].character;
            if (!char.IsWhiteSpace(letra[i]) && (i == 0 || char.IsWhiteSpace(letra[i - 1]))) palabras++;
        }
        if (marcas != null && marcas.Length == palabras)
        {
            int i = 0, p = 0;
            while (i < n)
            {
                if (char.IsWhiteSpace(letra[i])) { r[i] = i > 0 ? r[i - 1] : 0f; i++; continue; }
                int j = i;
                while (j < n && !char.IsWhiteSpace(letra[j])) j++;
                float fin = p + 1 < marcas.Length ? marcas[p + 1] : duracion;
                float paso = Mathf.Min((fin - marcas[p]) / (j - i), 0.075f);
                for (int k = i; k < j; k++) r[k] = marcas[p] + paso * (k - i);
                i = j; p++;
            }
            return r;
        }
        float suma = 0f;
        for (int i = 0; i < n; i++)
        {
            r[i] = suma;
            suma += ".!?…:".IndexOf(letra[i]) >= 0 ? 8f : letra[i] == ',' || letra[i] == ';' ? 5f : 1f;
        }
        float escala = suma > 0f ? duracion * 0.97f / suma : 0f;
        for (int i = 0; i < n; i++) r[i] *= escala;
        return r;
    }

    float letraNormal, letraNombre, anchoNombre;
    GameObject etiquetaActual;

    /// Los nombres largos (SENSIBILIDAD…) bajan un poco la letra para no salirse de su etiqueta.
    public void PonerNombre(string nombre, GameObject etiqueta = null)
    {
        if (textoNombre == null) return;
        if (etiquetaActual != null) etiquetaActual.SetActive(false);
        etiquetaActual = etiqueta;
        textoNombre.gameObject.SetActive(etiqueta == null);
        if (etiqueta != null) { etiqueta.SetActive(true); return; }
        if (letraNombre <= 0f) { letraNombre = textoNombre.fontSize; anchoNombre = textoNombre.GetPreferredValues("GUÍA", 9999f, 9999f).x * 1.7f; }
        textoNombre.enableAutoSizing = false;
        textoNombre.fontSize = letraNombre;
        float ancho = textoNombre.GetPreferredValues(nombre, 9999f, 9999f).x;
        if (ancho > anchoNombre) textoNombre.fontSize = letraNombre * anchoNombre / ancho;
        textoNombre.text = nombre;
    }

    /// Si la frase no cabe en 3 líneas (se cortaría abajo de la pantalla), baja un poco la letra hasta que quepa.
    void AjustarLetra()
    {
        if (letraNormal <= 0f) letraNormal = textoDialogo.fontSize;
        for (float t = letraNormal; t >= letraNormal * 0.7f; t -= 1f)
        {
            textoDialogo.fontSize = t;
            textoDialogo.ForceMeshUpdate();
            if (textoDialogo.textInfo.lineCount <= 3) return;
        }
    }

    public IEnumerator EsperarContinuar()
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

    /// <summary>Oculta el diálogo con un fundido corto (antes de mover la cámara o mostrar otra cosa).</summary>
    public IEnumerator OcultarDialogo(float duracion = 0.3f)
    {
        if (panelDialogo == null || !panelDialogo.activeSelf) yield break;
        VozGuia.Callar();
        if (botonContinuar != null) botonContinuar.gameObject.SetActive(false);
        yield return CinematicaDescensoCap3.FundirPanel(panelDialogo, false, duracion);
    }

    // ---------------------------------------------------------------- preguntas de 2 opciones

    /// <summary>Muestra la pregunta con sus dos opciones; deja la elegida en Respuesta.
    /// alLado = true: sale a la derecha de la pantalla, para no tapar lo que hay que mirar (ej. el tablero).
    /// conVoz = true: el guía la dice al salir el panel (cuando no la acaba de decir en el diálogo).</summary>
    public IEnumerator Preguntar(string pregunta, string opcionA, string opcionB, bool alLado = false, bool conVoz = false)
    {
        yield return OcultarDialogo();
        actual = alLado && preguntasAlLado != null && preguntasAlLado.panel != null ? preguntasAlLado : centro;
        Respuesta = -1;
        confirmado = false;
        if (actual.pregunta != null) actual.pregunta.text = Completar(pregunta);
        string[] textos = { opcionA, opcionB };
        for (int i = 0; i < actual.botones.Length; i++)
        {
            bool usada = i < textos.Length;
            if (actual.botones[i] != null) actual.botones[i].gameObject.SetActive(usada);
            if (usada && i < actual.textos.Length && actual.textos[i] != null) actual.textos[i].text = Completar(textos[i]);
            if (i < actual.checks.Length && actual.checks[i] != null) actual.checks[i].SetActive(false);
        }
        if (actual.confirmar != null) actual.confirmar.gameObject.SetActive(false);
        if (conVoz) VozGuia.Decir(pregunta);
        yield return CinematicaDescensoCap3.FundirPanel(actual.panel, true, 0.6f);
        while (!confirmado) yield return null;
        VozGuia.Callar();
        if (actual.confirmar != null) yield return Rebote(actual.confirmar.transform, 0.25f);
        yield return CinematicaDescensoCap3.FundirPanel(actual.panel, false, 0.4f);
        enPregunta = false;   // la siguiente frase vuelve al plano general
    }

    void Seleccionar(int i)
    {
        if (actual.panel == null || !actual.panel.activeSelf || confirmado) return;
        Respuesta = i;
        SonidosCap3.Click();
        for (int j = 0; j < actual.checks.Length; j++)
            if (actual.checks[j] != null) actual.checks[j].SetActive(j == i);
        if (i < actual.checks.Length && actual.checks[i] != null) StartCoroutine(Rebote(actual.checks[i].transform, 0.22f));
        if (actual.confirmar != null && !actual.confirmar.gameObject.activeSelf)
        {
            actual.confirmar.gameObject.SetActive(true);
            StartCoroutine(CinematicaDescensoCap3.FundirBoton(actual.confirmar.gameObject, 0.4f));
        }
    }

    void Confirmar()
    {
        if (actual.panel != null && actual.panel.activeSelf && Respuesta >= 0) { confirmado = true; SonidosCap3.Click(); }
    }

    // ---------------------------------------------------------------- escenas y cámara

    /// <summary>Fundido a negro, prepara la nueva escena (cámara, personajes…) y vuelve del negro.</summary>
    /// viaje: si se da, en el negro sale el mapa y las cabecitas van a esa parada (1 tablero … 5 de vuelta al palacio).
    public IEnumerator CambiarEscena(System.Action preparar, int viaje = 0)
    {
        yield return OcultarDialogo();
        if (fundidoNegro != null && fundidoNegro.alpha < 0.99f)
        {
            SonidosCap3.Whoosh();
            yield return Fundir(fundidoNegro, fundidoNegro.alpha, 1f, duracionFundido);
            yield return new WaitForSeconds(esperaEnNegro);
        }
        if (fundidoNegro != null) fundidoNegro.blocksRaycasts = true;   // en negro no se puede tocar nada
        preparar?.Invoke();
        yield return null;   // un cuadro para que todo quede en su lugar antes de mostrarlo
        if (viaje > 0 && mapa != null) yield return mapa.Viajar(viaje);
        yield return Fundir(fundidoNegro, 1f, 0f, duracionFundido);
        if (fundidoNegro != null) fundidoNegro.blocksRaycasts = false;
    }

    public void PonerCamara(Transform punto)
    {
        if (punto == null) return;
        PonerCamara(punto.position, punto.rotation);
    }

    public void PonerCamara(Vector3 pos, Quaternion rot)
    {
        if (camara == null) return;
        camara.gameObject.SetActive(true);
        basePos = pos; baseRot = rot; tiempoPlano = 0f; hayBase = true;
        camara.transform.SetPositionAndRotation(pos, rot);
    }

    /// <summary>Mueve la cámara suave hasta el punto.</summary>
    public IEnumerator MoverCamara(Transform punto, float duracion)
    {
        if (punto == null) yield break;
        yield return MoverCamara(punto.position, punto.rotation, duracion);
    }

    public IEnumerator MoverCamara(Vector3 pos, Quaternion rot, float duracion) => MoverCamara(pos, rot, duracion, null);

    /// pivote: si se da, la cámara viaja en arco alrededor de ese punto (no atraviesa a los personajes).
    public IEnumerator MoverCamara(Vector3 pos, Quaternion rot, float duracion, Vector3? pivote)
    {
        if (camara == null) yield break;
        if (!hayBase) { basePos = camara.transform.position; baseRot = camara.transform.rotation; hayBase = true; }
        // parte desde donde está ahora con su acercamiento (sin el balanceo, que sigue aparte), para que no salte
        Vector3 p0 = basePos + empujeActual;   // el acercamiento que se ve ahora (aunque cambien su fuerza)
        Quaternion r0 = baseRot;
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Suave(x / duracion);
            basePos = pivote.HasValue
                ? pivote.Value + Vector3.Slerp(p0 - pivote.Value, pos - pivote.Value, k)
                : Vector3.Lerp(p0, pos, k);
            baseRot = Quaternion.Slerp(r0, rot, k);
            tiempoPlano = 0f;
            yield return null;
        }
        PonerCamara(pos, rot);
    }

    /// <summary>Recorrido de cámara en curva suave por varios puntos (para cinemáticas).
    /// Mientras avanza mira a "seguir" (p. ej. los personajes caminando) y al final se acomoda
    /// en la rotación del último punto.</summary>
    /// mirarPrimero: lo que se muestra al comienzo (p. ej. el palacio); la mirada pasa despacito de ahí a "seguir".
    public IEnumerator RecorridoCamara(Transform[] puntos, float duracion, System.Func<Vector3> seguir, Transform mirarPrimero = null)
    {
        if (camara == null || puntos == null || puntos.Length == 0) yield break;
        int n = puntos.Length;
        if (n == 1) { yield return MoverCamara(puntos[0], duracion); yield break; }
        hayBase = true;
        // largo de cada tramo, para avanzar a velocidad pareja (sin acelerones entre puntos)
        var largos = new float[n - 1];
        float total = 0f;
        for (int i = 0; i < n - 1; i++) { largos[i] = Vector3.Distance(puntos[i].position, puntos[i + 1].position); total += largos[i]; }
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float t = Mathf.Clamp01(x / duracion);
            // posición: avance suave (arranca y frena despacio) repartido por distancia
            float d = Suave(t) * total;
            int i = 0;
            while (i < n - 2 && d > largos[i]) { d -= largos[i]; i++; }
            float f = largos[i] > 0.001f ? Mathf.Clamp01(d / largos[i]) : 1f;
            Vector3 pos = CatmullRom(puntos[Mathf.Max(i - 1, 0)].position, puntos[i].position, puntos[i + 1].position, puntos[Mathf.Min(i + 2, n - 1)].position, f);
            // mirada: punto que se desliza suave palacio → personajes → plano final (sin giros bruscos)
            Vector3 aPersonajes = seguir != null ? seguir() : puntos[n - 1].position + puntos[n - 1].forward * 10f;
            Vector3 aPalacio = mirarPrimero != null ? mirarPrimero.position : aPersonajes;
            Vector3 objetivo = Vector3.Lerp(aPalacio, aPersonajes, Suave(Mathf.InverseLerp(0.1f, 0.65f, t)));
            basePos = pos;
            // al final se acomoda justo en la rotación del último punto (sin saltico al terminar)
            baseRot = Quaternion.Slerp(Quaternion.LookRotation(objetivo - pos), puntos[n - 1].rotation, Suave(Mathf.InverseLerp(0.72f, 1f, t)));
            tiempoPlano = 0f;
            yield return null;
        }
        PonerCamara(puntos[n - 1]);
    }

    /// <summary>Curva suave (arranca y frena sin tirones).</summary>
    static float Suave(float t) { t = Mathf.Clamp01(t); return t * t * t * (t * (6f * t - 15f) + 10f); }

    static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * (2f * p1 + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
    }

    void Update() { SeguirAplaudiendo(); }

    void LateUpdate()
    {
        MoverCamaraViva();
        MiradaGuia();
        CabezasEntreEllos();
    }

    void MoverCamaraViva()
    {
        if (camara == null || !hayBase || camaraLibre) return;
        tiempoPlano += Time.deltaTime;
        Vector3 pos = basePos;
        Quaternion rot = baseRot;
        empujeActual = Vector3.zero;
        if (camaraViva)
        {
            // acercamiento lento que se va frenando + respiración muy suave
            empujeActual = baseRot * Vector3.forward * (acercamiento * AcercamientoActual());
            pos += empujeActual;
            float t = Time.time;
            pos += baseRot * new Vector3(Mathf.Sin(t * 0.37f), Mathf.Sin(t * 0.53f + 1f) * 0.6f, 0f) * balanceo;
            rot = baseRot * Quaternion.Euler(Mathf.Sin(t * 0.41f + 2f) * balanceo * 6f, Mathf.Sin(t * 0.29f) * balanceo * 8f, 0f);
        }
        if (sacudida > 0.001f)
        {
            float t = Time.time;
            pos += baseRot * new Vector3(Mathf.Sin(t * 19f), Mathf.Sin(t * 23f + 1f), 0f) * 0.1f * sacudida;
            rot *= Quaternion.Euler(Mathf.Sin(t * 21f) * 0.3f * sacudida, 0f, Mathf.Sin(t * 17f + 2f) * 0.5f * sacudida);
        }
        camara.transform.SetPositionAndRotation(pos, rot);
    }

    Vector3 empujeActual;

    float AcercamientoActual() => camaraViva ? 1f - Mathf.Exp(-3f * tiempoPlano / Mathf.Max(0.1f, duracionAcercamiento)) : 0f;

    // ---------------------------------------------------------------- mirada del guía

    [Header("Mirada del guía")]
    [Tooltip("Mientras habla, el guía gira la cabeza suavecito hacia la cámara (nos mira) y luego vuelve")]
    public bool guiaNosMira = true;
    [Range(0f, 1f)] public float fuerzaMirada = 0.75f;
    [Tooltip("Máximo que gira la cabeza (grados)")]
    public float anguloMaxMirada = 50f;
    [Tooltip("Segundos que tarda en girar / volver")]
    public float suavidadMirada = 0.8f;
    float pesoMirada, velMirada;
    bool guiaHabla;
    Transform cabezaGuia;

    void MiradaGuia()
    {
        if (!guiaNosMira || animGuia == null || guia == null || camara == null) return;
        if (cabezaGuia == null && animGuia.isHuman) cabezaGuia = animGuia.GetBoneTransform(HumanBodyBones.Head);
        if (cabezaGuia == null) return;
        // durante una pregunta nos mira de frente todo el rato (mientras respondemos); si no, solo mientras habla
        float meta = cabezasEntreEllos ? 0f : (enPregunta ? 1f : (guiaHabla ? fuerzaMirada : 0f));
        pesoMirada = Mathf.SmoothDamp(pesoMirada, meta, ref velMirada, suavidadMirada);
        if (pesoMirada < 0.001f) return;
        Vector3 frente = guia.forward; frente.y = 0f;
        Vector3 aCam = camara.transform.position - cabezaGuia.position;
        if (frente.sqrMagnitude < 0.001f || aCam.sqrMagnitude < 0.001f) return;
        Quaternion giro = Quaternion.FromToRotation(frente.normalized, aCam.normalized);
        float ang = Quaternion.Angle(Quaternion.identity, giro);
        if (ang > anguloMaxMirada) giro = Quaternion.Slerp(Quaternion.identity, giro, anguloMaxMirada / ang);
        cabezaGuia.rotation = Quaternion.Slerp(Quaternion.identity, giro, pesoMirada) * cabezaGuia.rotation;
    }

    // ---------------------------------------------------------------- cabezas mirándose entre ellos

    [Header("Cabezas mirándose entre ellos")]
    [Tooltip("Los cuerpos quedan de frente a la cámara y solo las cabezas giran para mirarse (lo activa cada sala)")]
    public bool cabezasEntreEllos = false;
    [Tooltip("Máximo que gira cada cabeza (grados)")]
    public float anguloMaxCabezas = 65f;
    float pesoCabezas, velCabezas;
    Transform cabezaJugador;

    void CabezasEntreEllos()
    {
        if (guia == null || Jugador == null || animGuia == null || AnimJugador == null) return;
        bool activos = guia.gameObject.activeInHierarchy && Jugador.activeInHierarchy;
        pesoCabezas = Mathf.SmoothDamp(pesoCabezas, cabezasEntreEllos && activos ? 1f : 0f, ref velCabezas, 0.6f);
        if (pesoCabezas < 0.001f || !activos) return;
        if (cabezaGuia == null && animGuia.isHuman) cabezaGuia = animGuia.GetBoneTransform(HumanBodyBones.Head);
        if (cabezaJugador == null && AnimJugador.isHuman) cabezaJugador = AnimJugador.GetBoneTransform(HumanBodyBones.Head);
        if (cabezaGuia == null || cabezaJugador == null) return;
        Vector3 pGuia = cabezaGuia.position, pJugador = cabezaJugador.position;
        GirarCabeza(cabezaGuia, guia, pJugador);
        GirarCabeza(cabezaJugador, Jugador.transform, pGuia);
    }

    void GirarCabeza(Transform cabeza, Transform cuerpo, Vector3 objetivo)
    {
        Vector3 frente = cuerpo.forward; frente.y = 0f;
        Vector3 a = objetivo - cabeza.position; a.y *= 0.3f;   // casi sin subir/bajar la cabeza
        if (frente.sqrMagnitude < 0.001f || a.sqrMagnitude < 0.001f) return;
        Quaternion giro = Quaternion.FromToRotation(frente.normalized, a.normalized);
        float ang = Quaternion.Angle(Quaternion.identity, giro);
        if (ang > anguloMaxCabezas) giro = Quaternion.Slerp(Quaternion.identity, giro, anguloMaxCabezas / ang);
        cabeza.rotation = Quaternion.Slerp(Quaternion.identity, giro, pesoCabezas) * cabeza.rotation;
    }

    // ---------------------------------------------------------------- planos al hablar

    /// <summary>Plano general de la escena: la cámara se queda ahí mientras hablan.
    /// Solo cuando el guía va a preguntar algo (PlanoPregunta) gira detrás del jugador, y después vuelve.
    /// null = la cámara queda donde la ponga la sala.</summary>
    public void UsarPlanos(Transform general)
    {
        planoGeneral = general;
        enPregunta = false;
        fueraDeGeneral = false;
    }

    bool enPregunta, fueraDeGeneral;

    /// <summary>Antes de una pregunta: la cámara gira detrás del jugador mirando al guía.
    /// Se queda así hasta que el jugador responde; en la siguiente frase vuelve al plano general.</summary>
    /// fijo: si se da, la cámara va a ese punto (puesto a mano); si no, se calcula detrás del hombro.
    public IEnumerator PlanoPregunta(Transform fijo = null)
    {
        if (planoGeneral == null || guia == null || Jugador == null) yield break;
        enPregunta = true;
        fueraDeGeneral = true;
        var p = fijo != null ? new Pose(fijo.position, fijo.rotation) : PlanoSobreHombro(guia, Jugador.transform);
        yield return MoverCamara(p.position, p.rotation, duracionCambioPlano, PivoteEntreAmbos());
    }

    IEnumerator PlanoAlHablar(bool hablaGuia)
    {
        if (planoGeneral == null || enPregunta || !fueraDeGeneral) yield break;
        fueraDeGeneral = false;
        yield return MoverCamara(planoGeneral.position, planoGeneral.rotation, duracionCambioPlano, PivoteEntreAmbos());
    }

    /// Punto entre las cabezas de los dos: la cámara gira alrededor de él al cambiar de plano.
    Vector3? PivoteEntreAmbos()
    {
        if (guia == null || Jugador == null) return null;
        return (Cabeza(guia) + Cabeza(Jugador.transform)) * 0.5f + Vector3.down * 0.4f;
    }

    IEnumerator MoverCamara(Pose p, float duracion) => MoverCamara(p.position, p.rotation, duracion);

    /// <summary>Cámara detrás del hombro de quien escucha, mirando la cara de quien habla.
    /// Se queda del mismo lado que el plano general (para no cruzar el eje y marear).</summary>
    public Pose PlanoSobreHombro(Transform habla, Transform escucha)
    {
        Vector3 h = Cabeza(habla), e = Cabeza(escucha);
        Vector3 dir = h - e; dir.y = 0f;
        float dist = dir.magnitude;
        dir = dist > 0.01f ? dir / dist : Vector3.forward;
        Vector3 der = Vector3.Cross(Vector3.up, dir);
        Vector3 refCam = planoGeneral != null ? planoGeneral.position : camara.transform.position;
        float lado = Vector3.Dot(refCam - (h + e) * 0.5f, der) >= 0f ? 1f : -1f;
        Vector3 pos = e - dir * distanciaHombro + der * (ladoHombro * lado) + Vector3.up * alturaHombro;
        Vector3 mirar = h + Vector3.down * 0.35f - der * (ladoHombro * lado * 0.35f);
        return new Pose(pos, Quaternion.LookRotation(mirar - pos));
    }

    public static Vector3 Cabeza(Transform t)
    {
        var a = t.GetComponentInChildren<Animator>();
        Transform c = a != null && a.isHuman ? a.GetBoneTransform(HumanBodyBones.Head) : null;
        return c != null ? c.position : t.position + Vector3.up * 4.6f;
    }

    // ---------------------------------------------------------------- personajes

    /// <summary>Pone al jugador y al guía en su lugar (jugador a la izquierda del punto, guía a la derecha) en idle.
    /// Si no hay a quién mirar, se miran entre ellos abiertos hacia la cámara (como en el cine, 3/4).</summary>
    public void ColocarPersonajes(Transform punto, Vector3 separacion, Transform mirarGuia, Transform mirarJugador)
    {
        if (punto == null) return;
        Levantar(Jugador); Levantar(guia != null ? guia.gameObject : null);
        Vector3 lado = punto.rotation * separacion;
        if (Jugador != null) Jugador.transform.position = punto.position - lado;
        if (guia != null) guia.position = punto.position + lado;
        if (Jugador != null) MirarA(Jugador.transform, mirarJugador, guia, aperturaJugador);
        if (guia != null) MirarA(guia, mirarGuia, Jugador != null ? Jugador.transform : null, aperturaGuia);
        ReproducirYa(AnimJugador, animIdleJugador);
        ReproducirYa(animGuia, animIdleGuia);
    }

    /// <summary>Mira al objetivo; sin objetivo, mira a su compañero girado un poco hacia la cámara.</summary>
    void MirarA(Transform t, Transform objetivo, Transform companero, float apertura = 0.35f, Transform refCamara = null)
    {
        Vector3 dir;
        if (objetivo != null) dir = objetivo.position - t.position;
        else if (companero != null)
        {
            Vector3 aOtro = companero.position - t.position; aOtro.y = 0f;
            Vector3 posCam = refCamara != null ? refCamara.position : (camara != null ? camara.transform.position : t.position - aOtro);
            Vector3 aCam = posCam - t.position;
            aCam.y = 0f;
            dir = Vector3.Slerp(aOtro.normalized, aCam.normalized, apertura);
        }
        else return;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f) t.rotation = Quaternion.LookRotation(dir);
    }

    /// <summary>Jugador y guía caminan juntos de un punto a otro (con la animación de caminar) y quedan en idle.</summary>
    /// arranque: segundos que tardan en girar y tomar velocidad (0 = ya vienen caminando, como al entrar desde el negro).
    /// ritmo: velocidad de los pasos (sube junto con la velocidad, para que no patinen).
    public IEnumerator CaminarJuntos(Vector3 jugadorDesde, Vector3 jugadorHasta, Vector3 guiaDesde, Vector3 guiaHasta, float velocidad, float arranque = 0f, float ritmo = 1f)
    {
        Levantar(Jugador); Levantar(guia != null ? guia.gameObject : null);
        float dist = Mathf.Max(Vector3.Distance(jugadorDesde, jugadorHasta), Vector3.Distance(guiaDesde, guiaHasta));
        float dur = dist / Mathf.Max(0.1f, velocidad);
        bool suave = arranque > 0.01f;
        Quaternion jGiro = Plano(jugadorHasta - jugadorDesde), gGiro = Plano(guiaHasta - guiaDesde);
        Quaternion jGiro0 = suave && Jugador != null ? Jugador.transform.rotation : jGiro, gGiro0 = suave && guia != null ? guia.rotation : gGiro;
        if (Jugador != null) { Jugador.transform.position = jugadorDesde; Jugador.transform.rotation = jGiro0; }
        if (guia != null) { guia.position = guiaDesde; guia.rotation = gGiro0; }
        if (AnimJugador != null && AnimJugador.isActiveAndEnabled && TieneParametro(AnimJugador, "Walking")) AnimJugador.SetBool("Walking", true);
        if (suave)
        {
            // del idle a caminar mezclando las dos animaciones
            if (AnimJugador != null && AnimJugador.isActiveAndEnabled) AnimJugador.CrossFadeInFixedTime("Walking", arranque * 0.6f);
            if (animGuia != null && animGuia.isActiveAndEnabled) animGuia.CrossFadeInFixedTime("Walking", arranque * 0.6f);
        }
        else
        {
            ReproducirYa(AnimJugador, "Walking");
            ReproducirYa(animGuia, "Walking");
        }
        // camina parejo y en el último tramo va frenando despacito (no para en seco)
        float frenado = Mathf.Min(1.4f, dur);
        float tParejo = Mathf.Max(0f, dur - frenado * 0.5f);   // tiempo a velocidad normal
        float total = tParejo + frenado;
        float vNorm = 1f / Mathf.Max(0.001f, tParejo + frenado * 0.5f); // avance (0..1) por segundo
        bool aIdle = false;
        Animator animJ = AnimJugador;
        float x = 0f, reloj = 0f;
        while (x < total)
        {
            reloj += Time.deltaTime;
            // al arrancar toman velocidad de a poco, mientras giran hacia donde van
            x = !suave ? reloj : reloj < arranque ? reloj * reloj / (2f * arranque) : reloj - arranque * 0.5f;
            if (suave && reloj < arranque * 1.2f)
            {
                float giro = Mathf.SmoothStep(0f, 1f, reloj / arranque);
                if (Jugador != null) Jugador.transform.rotation = Quaternion.Slerp(jGiro0, jGiro, giro);
                if (guia != null) guia.rotation = Quaternion.Slerp(gGiro0, gGiro, giro);
            }
            if (x <= tParejo)
            {
                float paso = suave ? Mathf.Lerp(0.7f, ritmo, reloj / arranque) : ritmo;
                if (animJ != null) animJ.speed = paso;
                if (animGuia != null) animGuia.speed = paso;
            }
            float k;
            if (x <= tParejo) k = x * vNorm;
            else
            {
                float u = Mathf.Clamp01((x - tParejo) / frenado);
                k = (tParejo + frenado * (u - 0.5f * u * u)) * vNorm;
                // los pasos se hacen más lentos al frenar y luego pasa suave a quieto
                float vel = Mathf.Lerp(ritmo, 0.75f, u);
                if (animJ != null) animJ.speed = vel;
                if (animGuia != null) animGuia.speed = vel;
                // pasa a quieto solo cuando ya casi no avanza (si no, se ven patinando)
                if (!aIdle && u > 0.9f)
                {
                    aIdle = true;
                    if (animJ != null && animJ.isActiveAndEnabled && TieneParametro(animJ, "Walking")) animJ.SetBool("Walking", false);
                    if (animJ != null && animJ.isActiveAndEnabled) animJ.CrossFade(animIdleJugador, 0.45f);
                    if (animGuia != null && animGuia.isActiveAndEnabled) animGuia.CrossFade(animIdleGuia, 0.45f);
                }
            }
            k = Mathf.Clamp01(k);
            if (Jugador != null) Jugador.transform.position = Vector3.Lerp(jugadorDesde, jugadorHasta, k);
            if (guia != null) guia.position = Vector3.Lerp(guiaDesde, guiaHasta, k);
            yield return null;
        }
        if (animJ != null) animJ.speed = 1f;
        if (animGuia != null) animGuia.speed = 1f;
        if (!aIdle)
        {
            if (animJ != null && animJ.isActiveAndEnabled && TieneParametro(animJ, "Walking")) animJ.SetBool("Walking", false);
            if (animJ != null && animJ.isActiveAndEnabled) animJ.CrossFade(animIdleJugador, 0.5f);
            if (animGuia != null && animGuia.isActiveAndEnabled) animGuia.CrossFade(animIdleGuia, 0.5f);
        }
    }

    /// <summary>Gira suave a los dos para que se miren (abiertos hacia la cámara).</summary>
    /// refCamara: dónde va a quedar la cámara (si aún se está moviendo). El guía se abre más hacia
    /// la cámara (aperturaGuia) y el jugador menos, para que se note que lo mira a él.
    /// guiaPorDerecha: se voltean dando pasitos y por su lado derecho (la duración la pone la animación).
    public IEnumerator Encarar(float duracion = 0.6f, Transform refCamara = null, bool guiaPorDerecha = false)
    {
        if (Jugador == null || guia == null) yield break;
        Quaternion j0 = Jugador.transform.rotation, g0 = guia.rotation;
        MirarA(Jugador.transform, null, guia, aperturaJugador, refCamara); MirarA(guia, null, Jugador.transform, aperturaGuia, refCamara);
        Quaternion j1 = Jugador.transform.rotation, g1 = guia.rotation;
        if (guiaPorDerecha)
        {
            Jugador.transform.rotation = j0; guia.rotation = g0;
            int faltan = 2;
            StartCoroutine(GirarConPasos(guia, animGuia, animIdleGuia, g1, 0f, () => faltan--));
            StartCoroutine(GirarConPasos(Jugador.transform, AnimJugador, animIdleJugador, j1, 0.3f, () => faltan--));
            while (faltan > 0) yield return null;
            yield break;
        }
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / duracion);
            Jugador.transform.rotation = Quaternion.Slerp(j0, j1, k);
            guia.rotation = Quaternion.Slerp(g0, g1, k);
            yield return null;
        }
    }

    // cuánto ha girado el cuerpo en la animación «Right Turn» (grados, en 20 partes iguales): así los pies no patinan
    static readonly float[] vueltaDerecha = { 0, 6, 12, 17, 24, 31, 40, 50, 62, 73, 85, 96, 107, 118, 128, 137, 146, 153, 160, 167, 175 };
    static float Vuelta(float u) { float p = Mathf.Clamp01(u) * 20f; int i = Mathf.Min(19, (int)p); return Mathf.Lerp(vueltaDerecha[i], vueltaDerecha[i + 1], p - i); }

    /// Se voltea dando pasitos, por su derecha. Arranca y termina suave.
    IEnumerator GirarConPasos(Transform t, Animator a, string idle, Quaternion fin, float espera, System.Action alFinal)
    {
        if (espera > 0f) yield return new WaitForSeconds(espera);
        Quaternion ini = t.rotation;
        float grados = Mathf.Repeat(fin.eulerAngles.y - ini.eulerAngles.y, 360f);
        bool pasos = grados > 25f && grados < 290f && a != null && a.isActiveAndEnabled && a.HasState(0, Animator.StringToHash("Right Turn"));
        const float ritmo = 1.25f, largoClip = 2.533f;
        float parte = Mathf.Clamp(grados / 175f, 0.6f, 1f), dur = pasos ? largoClip * parte / ritmo : 0.9f;
        if (pasos) { a.speed = ritmo; a.CrossFadeInFixedTime("Right Turn", 0.25f, 0, 0f); }
        bool quieto = false;
        for (float x = 0f; x < dur; x += Time.deltaTime)
        {
            float u = x / dur, suave = Mathf.SmoothStep(0f, 1f, u);
            t.rotation = pasos ? Quaternion.Euler(0f, ini.eulerAngles.y + grados * Mathf.Lerp(suave, Vuelta(u * parte) / Vuelta(parte), 0.35f), 0f) : Quaternion.Slerp(ini, fin, suave);
            if (pasos && !quieto && u > 0.86f) { quieto = true; a.speed = 1f; a.CrossFadeInFixedTime(idle, 0.5f); }
            yield return null;
        }
        t.rotation = fin;
        alFinal();
    }

    static Quaternion Plano(Vector3 dir) { dir.y = 0f; return dir.sqrMagnitude > 0.001f ? Quaternion.LookRotation(dir) : Quaternion.identity; }

    /// <summary>Sienta al personaje: su cadera va al punto «asiento» y mira hacia el frente del punto.</summary>
    public static void Sentar(GameObject personaje, Transform asiento)
    {
        if (personaje == null || asiento == null) return;
        var s = personaje.GetComponent<SentarPersonaje>();
        if (s == null) s = personaje.AddComponent<SentarPersonaje>();
        s.asiento = asiento;
        s.enabled = true;
        personaje.transform.rotation = Plano(asiento.forward);
    }

    public static void Levantar(GameObject personaje)
    {
        if (personaje == null) return;
        var s = personaje.GetComponent<SentarPersonaje>();
        if (s != null) s.enabled = false;
    }

    /// <summary>El jugador se alegra un momento y vuelve a su idle.</summary>
    public IEnumerator Alegria(float segundos = 2.2f)
    {
        if (AnimJugador == null || !AnimJugador.isActiveAndEnabled) yield break;
        AnimJugador.CrossFade(animAlegreJugador, 0.3f);
        yield return new WaitForSeconds(segundos);
        AnimJugador.CrossFade(animIdleJugador, 0.4f);
    }

    // ---------------------------------------------------------------- ayudas

    public static IEnumerator Fundir(CanvasGroup grupo, float desde, float hasta, float duracion)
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
    }

    /// <summary>Saltito suave (crece un poco y vuelve).</summary>
    public static IEnumerator Rebote(Transform t, float duracion, float cuanto = 0.08f)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            t.localScale = Vector3.one * (1f + cuanto * Mathf.Sin(Mathf.Clamp01(x / duracion) * Mathf.PI));
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    /// <summary>Aparece creciendo despacito desde un poco más pequeño, con un leve pasarse y asentarse.</summary>
    public static IEnumerator PopSuave(Transform t, float duracion)
    {
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / duracion);
            const float c = 1.2f;
            float e = 1f + (c + 1f) * Mathf.Pow(k - 1f, 3f) + c * Mathf.Pow(k - 1f, 2f);
            t.localScale = Vector3.one * Mathf.LerpUnclamped(0.85f, 1f, e);
            yield return null;
        }
        t.localScale = Vector3.one;
    }

    public static void ReproducirYa(Animator anim, string estado)
    {
        if (anim != null && anim.isActiveAndEnabled) anim.Play(estado, 0, 0f);
    }

    public static bool TieneParametro(Animator anim, string nombre)
    {
        foreach (var p in anim.parameters) if (p.name == nombre) return true;
        return false;
    }
}

