using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Capítulo 2 (versión 2.0), Sala 4 «El puente de cristal».
/// Al puente le faltan sus tres tramos: cada historia que se guarda en su caja hace aparecer uno.
/// Después el jugador elige con qué idea se queda, cruzan el puente y, al otro lado,
/// dice en una frase cómo le explicaría su dolor a alguien de su casa (la frase se guarda para el resto del juego).
/// </summary>
public class Cap2Sala4Puente : MonoBehaviour
{
    [System.Serializable]
    public class Historia
    {
        public Sprite dibujo;
        [TextArea] public string texto;
        [Tooltip("Marcado = daño confirmado. Sin marcar = protección interpretativa")]
        public bool esDano;
        [TextArea] public string pista;
        [TextArea] public string acierto;
    }

    /// Un concepto explicado con dibujos: cada uno aparece justo cuando el guía dice su palabra.
    [System.Serializable]
    public class Explicacion
    {
        [TextArea] public string frase;
        [Tooltip("Todo el grupo (fondo, dibujos y título)")]
        public CanvasGroup grupo;
        [Tooltip("Los dibujos y al final el título del concepto")]
        public CanvasGroup[] dibujos = new CanvasGroup[0];
        [Tooltip("La palabra de la frase que hace aparecer cada dibujo, en el mismo orden")]
        public string[] palabras = new string[0];
    }

    [Header("Sonido")]
    public AudioClip musica;

    [Header("Escena")]
    public GameObject escenario;
    [Tooltip("Donde conversan, antes del puente (jugador a la izquierda, guía a la derecha)")]
    public Transform puntoPersonajes;
    [Tooltip("Donde terminan después de cruzar")]
    public Transform puntoFinal;
    public Vector3 separacionPersonajes = new Vector3(1.6f, 0f, 0f);
    public Transform puntoCamaraInicio;
    public Transform puntoCamaraGeneral;
    [Tooltip("Plano del puente mientras aparecen sus tramos")]
    public Transform puntoCamaraPuente;
    public Transform puntoCamaraFinal;
    public float duracionCamara = 2.5f;

    [Header("El cruce")]
    public float velocidadCaminata = 3.4f;
    [Tooltip("Velocidad de los pasos (1 = normal)")]
    public float ritmoPasos = 1.3f;
    [Tooltip("Distancia de la cámara a ellos al empezar a cruzar (derecha, arriba, atrás)")]
    public Vector3 camaraAbierta = new Vector3(13f, 7.5f, -7f);
    [Tooltip("Distancia cuando ya salió la frase: más cerca")]
    public Vector3 camaraCerca = new Vector3(8f, 5.6f, -5f);
    public float alturaMirada = 3f;

    [Header("El puente")]
    [Tooltip("Los tres tramos, en orden: salen del agua uno por historia")]
    public Transform[] tramos = new Transform[3];
    [Tooltip("Luz que acompaña al tramo que aparece")]
    public Light luzTramo;
    public float intensidadLuz = 40f;
    public float hundido = 9f;

    [Header("Interfaz")]
    public Cap2PanelTarjetas panelTarjetas;
    public Cap2PanelEscribir panelEscribir;
    public CanvasGroup bannerFrase;
    public TMP_Text textoBanner;
    public Vector2 posBanner = new Vector2(0f, 70f);

    [Header("Frases")]
    [TextArea] public string[] frasesInicio =
    {
        "Este es el puente de cristal. Para cruzarlo, primero te voy a explicar dos conceptos.",
    };
    public Explicacion[] explicaciones =
    {
        new Explicacion
        {
            frase = "Cuando hay un corte, un hueso roto o una quemadura, el dolor te avisa de un daño. Eso es daño confirmado.",
            palabras = new[] { "corte", "hueso", "quemadura", "daño confirmado" },
        },
        new Explicacion
        {
            frase = "Pero el miedo, el estrés o dormir mal también pueden subir el dolor, sin un daño nuevo. Eso es protección interpretativa.",
            palabras = new[] { "miedo", "estrés", "dormir", "protección interpretativa" },
        },
    };
    [TextArea] public string fraseTarjetas = "Ahora te toca a ti: guarda cada historia en su caja.";
    public Historia[] historias =
    {
        new Historia
        {
            texto = "Me corté con un vidrio y la herida está sangrando.", esDano = true,
            pista = "Casi. Mira bien: hay una herida.",
            acierto = "¡Exacto! Hay una herida, y el dolor te avisa.",
        },
        new Historia
        {
            texto = "Me dijeron que tengo desgaste en la columna y ahora me da miedo moverme.", esDano = false,
            pista = "Casi. Es miedo, no una lesión.",
            acierto = "¡Muy bien! El miedo también puede subir el dolor.",
        },
        new Historia
        {
            texto = "Dormí muy mal y hoy me duele más la espalda, aunque no me lastimé.", esDano = false,
            pista = "Casi. No se lastimó, solo durmió mal.",
            acierto = "¡Así es! Dormir mal deja la alarma más sensible.",
        },
    };
    [TextArea] public string frasePuenteListo = "¡Mira, el puente está completo!";
    [TextArea] public string fraseReal = "";
    [TextArea] public string preguntaIdea = "¿Con cuál de estas ideas te quedas?";
    public string ideaA = "El dolor siempre es igual a daño.";
    public string ideaB = "El dolor puede ser una protección.";
    [TextArea] public string respuestaA = "A veces sí, pero no siempre. ¿Te acuerdas del Ferrari? La señal era la misma y el dolor cambió.";
    [TextArea] public string respuestaB = "¡Esa es la llave del capítulo! Tu dolor es real, y también puede cambiar.";
    [TextArea] public string fraseCruzar = "";
    [TextArea] public string fraseCierre = "Real no siempre significa daño.";
    [TextArea] public string fraseAntesExplicar = "¡Muy bien, cruzamos! ¿Cómo le explicarías estos conceptos a alguien de tu casa?";
    [TextArea] public string preguntaExplicar = "¿Cómo le explicarías estos conceptos a alguien de tu casa?";
    public string[] opcionesExplicar =
    {
        "Mi dolor es real, pero no siempre es un daño.",
        "Mi cuerpo me protege, como una alarma.",
        "Mi dolor cambia según cómo estoy ese día.",
    };
    [TextArea] public string fraseGuardada = "¡Qué buena manera de decirlo! Guardaré esa frase para el camino.";

    [Header("Al terminar (cierre en el palacio)")]
    public UnityEvent alTerminar;

    [Header("Pruebas (solo en el editor)")]
    [Tooltip("Empieza directo en esta sala al dar Play (se salta todo lo anterior)")]
    public bool probarDirecto = false;
    public Cap2Prologo prologo;
    public Cap2Sala1Tablero sala1;
    public Cap2Sala2Ferrari sala2;
    public Cap2Sala3Mesa sala3;

    public const string ClaveIdea = "Cap2v2_Sala4_Idea";             // 1 = siempre es daño, 2 = puede ser protección
    public const string ClaveFrase = "Cap2v2_MiFrase";                // la frase del jugador, para el resto del juego
    public const string ClaveCompletada = "Cap2v2_Sala4_Completada";

    DialogoCap2 D => DialogoCap2.I;
    bool iniciada;
    Vector3[] lugar;

    void Awake()
    {
#if UNITY_EDITOR
        if (probarDirecto) ApagarAnteriores();
#endif
        lugar = new Vector3[tramos.Length];
        for (int i = 0; i < tramos.Length; i++)
            if (tramos[i] != null) { lugar[i] = tramos[i].localPosition; tramos[i].gameObject.SetActive(false); }
        foreach (var e in explicaciones) if (e.grupo != null) e.grupo.gameObject.SetActive(false);
        if (luzTramo != null) luzTramo.gameObject.SetActive(false);
        if (panelTarjetas != null) panelTarjetas.gameObject.SetActive(false);
        if (escenario != null) escenario.SetActive(false);
    }

    /// <summary>Para probar una sala sola: las anteriores no arrancan.</summary>
    public void ApagarAnteriores()
    {
        if (prologo != null)
        {
            prologo.enabled = false;
            if (prologo.portada != null) prologo.portada.gameObject.SetActive(false);
        }
        if (sala1 != null) { sala1.probarDirecto = false; sala1.enabled = false; }
        if (sala2 != null) sala2.probarDirecto = false;
        if (sala3 != null) sala3.probarDirecto = false;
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

    /// <summary>Empieza la sala (se conecta al «Al Terminar» de la Sala 3).</summary>
    public void Iniciar()
    {
        if (iniciada) return;
        iniciada = true;
        StartCoroutine(Secuencia());
    }

    IEnumerator Secuencia()
    {
        CinematicaDescensoCap3.Musica(musica);
        D.UsarPlanos(null);
        yield return D.CambiarEscena(() =>
        {
            if (sala3 != null) sala3.Salir();   // devuelve la luz y los personajes
            if (sala1 != null && sala1.escenario != null) sala1.escenario.SetActive(false);
            if (sala2 != null && sala2.escenario != null) sala2.escenario.SetActive(false);
            if (escenario != null) escenario.SetActive(true);
            D.PonerCamara(puntoCamaraGeneral);   // se acomodan pensando en este plano
            D.ColocarPersonajes(puntoPersonajes, separacionPersonajes, null, null);
            D.PonerCamara(puntoCamaraInicio);
        }, 4);
        D.cabezasEntreEllos = true;
        yield return D.MoverCamara(puntoCamaraGeneral, duracionCamara + 1f);
        foreach (var f in frasesInicio) yield return D.Guia(f);
        yield return D.OcultarDialogo();

        // ---------------- los dos conceptos, explicados con dibujos, y las historias:
        // cada una guardada en su caja hace aparecer un tramo
        yield return D.MoverCamara(puntoCamaraPuente, duracionCamara);
        foreach (var e in explicaciones) yield return Explicar(e);
        yield return D.Guia(fraseTarjetas);
        yield return D.OcultarDialogo();
        for (int i = 0; i < historias.Length; i++)
        {
            var h = historias[i];
            yield return panelTarjetas.Clasificar(h.dibujo, h.texto, h.esDano, h.pista);
            if (i < tramos.Length) yield return AparecerTramo(i);
            yield return D.GuiaYSigue(h.acierto);   // sin Continuar: no corta el juego de las tarjetas
            yield return D.OcultarDialogo();
        }

        // ---------------- con qué idea se queda
        yield return D.MoverCamara(puntoCamaraGeneral, duracionCamara);
        D.UsarPlanos(puntoCamaraGeneral);
        yield return D.Guia(frasePuenteListo);
        yield return D.Guia(fraseReal);
        yield return D.PlanoPregunta();
        yield return D.Guia(preguntaIdea);
        yield return D.Preguntar(preguntaIdea, ideaA, ideaB);
        int idea = D.Respuesta;
        Progreso.GuardarNumero(ClaveIdea, idea + 1);
        yield return D.Guia(idea == 0 ? respuestaA : respuestaB);
        yield return D.Guia(fraseCruzar);
        yield return D.OcultarDialogo();

        yield return Cruzar();

        // ---------------- la frase del jugador
        D.UsarPlanos(puntoCamaraFinal);
        yield return D.Guia(fraseAntesExplicar);
        yield return D.OcultarDialogo();
        yield return panelEscribir.Preguntar(preguntaExplicar, opcionesExplicar);
        PlayerPrefs.SetString(ClaveFrase, panelEscribir.Texto);
        PlayerPrefs.Save();
        yield return D.Guia(fraseGuardada);
        yield return D.OcultarDialogo();

        D.UsarPlanos(null);
        D.cabezasEntreEllos = false;
        Progreso.Marcar(ClaveCompletada);
        alTerminar?.Invoke();
    }

    /// <summary>El cierre lo llama en negro, al volver al palacio.</summary>
    public void Salir()
    {
        if (escenario != null) escenario.SetActive(false);
    }

    /// El guía explica el concepto y cada dibujo aparece cuando se escribe (o se oye) su palabra.
    IEnumerator Explicar(Explicacion e)
    {
        Nucleo.RitmoDialogo.PedirBoton(e.frase);   // concepto importante: la persona decide cuándo seguir
        if (e.grupo == null) { yield return D.Guia(e.frase); yield break; }
        foreach (var d in e.dibujos) if (d != null) d.alpha = 0f;
        StartCoroutine(DialogoCap2.Fundir(e.grupo, 0f, 1f, 0.5f));
        yield return new WaitForSeconds(0.3f);
        string limpia = DialogoCap2.Completar(e.frase);
        bool dicha = false;
        StartCoroutine(Hacer(D.GuiaSinEsperar(e.frase), () => dicha = true));
        for (int i = 0; i < e.dibujos.Length; i++)
        {
            int desde = i < e.palabras.Length ? limpia.IndexOf(e.palabras[i], System.StringComparison.OrdinalIgnoreCase) : 0;
            // la frase anterior sigue en el panel un instante: se espera a que empiece esta
            while (!dicha && !(SinColores(D.textoDialogo.text) == limpia && D.textoDialogo.maxVisibleCharacters > desde)) yield return null;
            if (e.dibujos[i] == null) continue;
            SonidosCap3.Pop();
            StartCoroutine(DialogoCap2.Fundir(e.dibujos[i], 0f, 1f, 0.3f));
            StartCoroutine(DialogoCap2.PopSuave(e.dibujos[i].transform, 0.6f));
            yield return new WaitForSeconds(0.2f);
        }
        while (!dicha) yield return null;
        yield return new WaitForSeconds(0.8f);   // si se adelantó con Continuar, igual alcanza a ver los dibujos
        yield return D.EsperarContinuar();
        yield return DialogoCap2.Fundir(e.grupo, 1f, 0f, 0.35f);
        e.grupo.gameObject.SetActive(false);
    }

    /// El texto del diálogo sin las etiquetas de las palabras resaltadas.
    static string SinColores(string texto) => System.Text.RegularExpressions.Regex.Replace(texto, "<[^>]*>", "");

    /// El tramo sube desde el agua, con una luz, y se acomoda en su lugar.
    IEnumerator AparecerTramo(int i)
    {
        var t = tramos[i];
        if (t == null) yield break;
        SonidosCap3.Whoosh();
        t.localPosition = lugar[i] + Vector3.down * hundido;
        t.gameObject.SetActive(true);
        if (luzTramo != null)
        {
            luzTramo.transform.position = t.parent.TransformPoint(new Vector3(lugar[i].x, 4f, lugar[i].z));
            luzTramo.intensity = 0f;
            luzTramo.gameObject.SetActive(true);
        }
        float x = 0f;
        const float dur = 1.5f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur);
            const float c = 0.5f;   // se pasa un poquito y se asienta
            float e = 1f + (c + 1f) * Mathf.Pow(k - 1f, 3f) + c * Mathf.Pow(k - 1f, 2f);
            t.localPosition = lugar[i] + Vector3.down * hundido * (1f - e);
            if (luzTramo != null) luzTramo.intensity = intensidadLuz * Mathf.Sin(k * Mathf.PI);
            yield return null;
        }
        t.localPosition = lugar[i];
        if (luzTramo != null) luzTramo.gameObject.SetActive(false);
        SonidosCap3.Chispa();
        yield return new WaitForSeconds(0.6f);
    }

    /// Giran, arrancan suave y cruzan. La cámara los acompaña de lado, abierta, y cuando sale la frase
    /// se va acercando más rápido hasta quedar en el plano final.
    IEnumerator Cruzar()
    {
        D.UsarPlanos(null);
        D.cabezasEntreEllos = false;
        Vector3 lado = puntoPersonajes.rotation * separacionPersonajes;
        Vector3 lado2 = puntoFinal.rotation * separacionPersonajes;
        Vector3 a = puntoPersonajes.position, b = puntoFinal.position;
        float dur = Vector3.Distance(a, b) / Mathf.Max(0.1f, velocidadCaminata);
        bool llegaron = false, bannerListo = false;
        StartCoroutine(Hacer(D.CaminarJuntos(a - lado, b - lado2, a + lado, b + lado2, velocidadCaminata, 1.1f, ritmoPasos), () => llegaron = true));
        StartCoroutine(Hacer(MostrarBanner(dur * 0.22f), () => bannerListo = true));
        yield return CamaraCruce(a, b, () => llegaron);
        yield return D.Encarar(1.1f, puntoCamaraFinal);
        while (!bannerListo) yield return null;
        D.cabezasEntreEllos = true;
    }

    /// La cámara va junto a ellos (distancias medidas desde el punto medio de los dos, según cuánto han avanzado).
    IEnumerator CamaraCruce(Vector3 a, Vector3 b, System.Func<bool> llegaron)
    {
        Quaternion sala = escenario.transform.rotation, alReves = Quaternion.Inverse(sala);
        Quaternion giro0 = D.camara.transform.rotation;
        Vector3 desde = alReves * (D.camara.transform.position - a);           // desde donde está ahora: no salta
        Vector3 hasta = alReves * (puntoCamaraFinal.position - b);
        float[] u = { 0f, 0.26f, 0.58f, 0.84f, 1f };
        Vector3[] p = { desde, camaraAbierta, camaraCerca, Vector3.Lerp(camaraCerca, hasta, 0.65f), hasta };
        var cx = new AnimationCurve(); var cy = new AnimationCurve(); var cz = new AnimationCurve();
        for (int i = 0; i < u.Length; i++) { cx.AddKey(u[i], p[i].x); cy.AddKey(u[i], p[i].y); cz.AddKey(u[i], p[i].z); }
        for (int i = 1; i < u.Length - 1; i++) { cx.SmoothTangents(i, 0f); cy.SmoothTangents(i, 0f); cz.SmoothTangents(i, 0f); }
        Vector3 camino = b - a;
        while (true)
        {
            Vector3 medio = (D.Jugador.transform.position + D.guia.position) * 0.5f;
            float k = llegaron() ? 1f : Mathf.Clamp01(Vector3.Dot(medio - a, camino) / camino.sqrMagnitude);
            Vector3 pos = medio + sala * new Vector3(cx.Evaluate(k), cy.Evaluate(k), cz.Evaluate(k));
            Quaternion mirar = Quaternion.LookRotation(medio + Vector3.up * alturaMirada - pos);
            mirar = Quaternion.Slerp(giro0, mirar, Mathf.SmoothStep(0f, 1f, k / 0.14f));
            mirar = Quaternion.Slerp(mirar, puntoCamaraFinal.rotation, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.8f, 1f, k)));
            D.PonerCamara(pos, mirar);
            if (llegaron()) break;
            yield return null;
        }
        D.PonerCamara(puntoCamaraFinal);
    }

    IEnumerator Hacer(IEnumerator rutina, System.Action alFinal)
    {
        yield return rutina;
        alFinal();
    }

    IEnumerator MostrarBanner(float espera)
    {
        if (bannerFrase == null) yield break;
        yield return new WaitForSeconds(espera);
        if (textoBanner != null) textoBanner.text = fraseCierre;
        ((RectTransform)bannerFrase.transform).anchoredPosition = posBanner;
        bannerFrase.gameObject.SetActive(true);
        bannerFrase.blocksRaycasts = false;
        SonidosCap3.Campanita();
        StartCoroutine(DialogoCap2.PopSuave(bannerFrase.transform, 0.9f));
        yield return DialogoCap2.Fundir(bannerFrase, 0f, 1f, 0.6f);
        yield return D.LeerBanner(fraseCierre, 4f, false);   // caminando no gesticula
        yield return DialogoCap2.Fundir(bannerFrase, 1f, 0f, 0.6f);
        bannerFrase.gameObject.SetActive(false);
    }
}
