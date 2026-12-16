using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2, Sala 4: una tarjeta con una historia y dos cajas, «daño confirmado» y «protección interpretativa».
/// Se arrastra la tarjeta a su caja (o se toca la caja). Si no es la correcta, la tarjeta vuelve y sale una pista.
/// Uso: yield return panel.Clasificar(dibujo, "historia", esDano, "pista");
/// El arrastre llega aquí desde la tarjeta, que es la única imagen que se puede agarrar.
/// </summary>
public class Cap2PanelTarjetas : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public TMP_Text titulo;
    public RectTransform tarjeta;
    public Image dibujo;
    public TMP_Text historia;
    public RectTransform cajaDano;
    public RectTransform cajaProteccion;
    [Tooltip("Letrero con la pista cuando la caja no es: sale sobre el título y se quita al volver a arrastrar")]
    public CanvasGroup pista;
    public TMP_Text textoPista;
    [Tooltip("Manito que invita a arrastrar (solo en la primera tarjeta)")]
    public RectTransform manito;
    public float recorridoManito = 185f;
    [Tooltip("Brillo rojo suave en los bordes cuando la caja no es")]
    public CanvasGroup destelloError;
    [Range(0f, 1f)] public float fuerzaDestello = 0.42f;

    /// <summary>Cuántas veces falló en la última tarjeta.</summary>
    public int Fallos { get; private set; }

    Vector2 casa, casaManito, agarre;
    bool listo, esperando, arrastrando, yaArrastro;
    int soltada;               // 0 = nada, 1 = daño, 2 = protección
    float tiempoManito;
    RectTransform area;
    Coroutine aparecePista;
    Image imagenManito;

    void Preparar()
    {
        if (listo) return;
        listo = true;
        area = (RectTransform)transform;
        casa = tarjeta.anchoredPosition;
        if (manito != null) casaManito = manito.anchoredPosition;
        cajaDano.GetComponent<Button>().onClick.AddListener(() => Tocar(1));
        cajaProteccion.GetComponent<Button>().onClick.AddListener(() => Tocar(2));
    }

    public IEnumerator Clasificar(Sprite imagen, string texto, bool esDano, string textoDePista)
    {
        Preparar();
        Fallos = 0; soltada = 0; esperando = false; arrastrando = false;
        if (imagen != null) dibujo.sprite = imagen;
        historia.text = texto;
        tarjeta.anchoredPosition = casa;
        tarjeta.localScale = Vector3.one;
        tarjeta.localRotation = Quaternion.identity;
        cajaDano.localScale = cajaProteccion.localScale = Vector3.one;
        pista.gameObject.SetActive(false);
        pista.alpha = 0f;
        if (destelloError != null) destelloError.gameObject.SetActive(false);
        if (manito != null) manito.gameObject.SetActive(false);
        Nucleo.VozGuia.Decir(texto);   // el guía lee la historia de la tarjeta
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, true, 0.6f);
        tiempoManito = 0f;
        if (manito != null) manito.gameObject.SetActive(!yaArrastro);
        esperando = true;

        while (true)
        {
            while (soltada == 0) yield return null;
            esperando = false;
            QuitarManito();
            var caja = soltada == 1 ? cajaDano : cajaProteccion;
            bool bien = (soltada == 1) == esDano;
            soltada = 0;
            if (bien) { Nucleo.VozGuia.Callar(); yield return Guardar(caja); break; }

            // sin castigo: la tarjeta vuelve a su lugar y sale una pista (hasta que vuelva a intentarlo)
            Fallos++;
            SonidosCap3.Soltar(0.3f);
            textoPista.text = DialogoCap2.Completar(textoDePista);
            Nucleo.VozGuia.Decir(textoDePista);
            StartCoroutine(AvisoRojo(caja.GetComponent<Image>()));
            aparecePista = StartCoroutine(DialogoCap2.Fundir(pista, pista.alpha, 1f, 0.35f));
            yield return Volver();
            esperando = true;
        }
        yield return new WaitForSeconds(0.45f);
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, false, 0.4f);
    }

    void Update()
    {
        if (manito == null || !manito.gameObject.activeSelf) return;
        // agarra la tarjeta y la lleva hacia una caja; luego vuelve y la lleva hacia la otra (sin decir cuál es)
        tiempoManito += Time.deltaTime;
        const float ida = 1.3f, fin = 1.75f, vuelta = 2.3f;
        float t = tiempoManito % vuelta;
        float lado = Mathf.FloorToInt(tiempoManito / vuelta) % 2 == 0 ? -1f : 1f;
        float va = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, ida, t));
        float tarjetaVa = va * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(fin, vuelta, t)));
        manito.anchoredPosition = casaManito + Vector2.right * lado * va * recorridoManito;
        manito.localRotation = Quaternion.Euler(0f, 0f, lado * 65f);   // el dedo apunta hacia el lado al que va
        if (imagenManito == null) imagenManito = manito.GetComponent<Image>();
        float alfa = Mathf.Min(Mathf.InverseLerp(0f, 0.25f, t), 1f - Mathf.InverseLerp(ida + 0.15f, fin, t));
        imagenManito.color = new Color(1f, 1f, 1f, alfa);
        tarjeta.anchoredPosition = casa + Vector2.right * lado * tarjetaVa * 48f;
        tarjeta.localRotation = Quaternion.Euler(0f, 0f, -lado * tarjetaVa * 4f);
        cajaDano.localScale = Vector3.one * (1f + (lado < 0f ? 0.06f * tarjetaVa : 0f));
        cajaProteccion.localScale = Vector3.one * (1f + (lado > 0f ? 0.06f * tarjetaVa : 0f));
    }

    void QuitarManito()
    {
        if (manito == null || !manito.gameObject.activeSelf) return;
        manito.gameObject.SetActive(false);
        tarjeta.localRotation = Quaternion.identity;
        cajaDano.localScale = cajaProteccion.localScale = Vector3.one;
    }

    // ---------------------------------------------------------------- arrastrar

    bool Punto(PointerEventData e, out Vector2 p) =>
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out p);

    public void OnBeginDrag(PointerEventData e)
    {
        var tocado = e.pointerPressRaycast.gameObject;
        Vector2 p;
        if (!esperando || tocado == null || !tocado.transform.IsChildOf(tarjeta) || !Punto(e, out p)) return;
        arrastrando = yaArrastro = true;
        agarre = tarjeta.anchoredPosition - p;
        QuitarManito();
        QuitarPista();
        SonidosCap3.Pop();
    }

    void QuitarPista()
    {
        if (aparecePista != null) StopCoroutine(aparecePista);
        aparecePista = null;
        if (pista.alpha > 0f) StartCoroutine(DialogoCap2.Fundir(pista, pista.alpha, 0f, 0.25f));
    }

    public void OnDrag(PointerEventData e)
    {
        Vector2 p;
        if (!arrastrando || !Punto(e, out p)) return;
        p += agarre;
        // no se sale de la pantalla
        float x = area.rect.width * 0.5f - 60f, y = area.rect.height * 0.5f - 60f;
        tarjeta.anchoredPosition = new Vector2(Mathf.Clamp(p.x, -x, x), Mathf.Clamp(p.y, -y, y));
        tarjeta.localScale = Vector3.one * 0.82f;
        int cerca = CajaCerca();
        cajaDano.localScale = Vector3.one * (cerca == 1 ? 1.08f : 1f);
        cajaProteccion.localScale = Vector3.one * (cerca == 2 ? 1.08f : 1f);
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!arrastrando) return;
        arrastrando = false;
        int cerca = CajaCerca();
        cajaDano.localScale = cajaProteccion.localScale = Vector3.one;
        if (cerca > 0) soltada = cerca;
        else StartCoroutine(Volver());
    }

    void Tocar(int caja)
    {
        if (!esperando || arrastrando || soltada != 0) return;
        yaArrastro = true;
        SonidosCap3.Click();
        soltada = caja;
    }

    int CajaCerca()
    {
        float x = tarjeta.anchoredPosition.x;
        if (x < cajaDano.anchoredPosition.x + cajaDano.rect.width * 0.62f) return 1;
        if (x > cajaProteccion.anchoredPosition.x - cajaProteccion.rect.width * 0.62f) return 2;
        return 0;
    }

    // ---------------------------------------------------------------- animaciones

    /// No era esa caja: brillo rojo suave en los bordes, y la caja y la tarjeta se tiñen un momento.
    IEnumerator AvisoRojo(Image caja)
    {
        Color rojo = new Color(1f, 0.79f, 0.77f);
        if (destelloError != null) destelloError.gameObject.SetActive(true);
        float x = 0f;
        const float dur = 1f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur);
            float f = k < 0.2f ? Mathf.SmoothStep(0f, 1f, k / 0.2f) : 1f - Mathf.SmoothStep(0f, 1f, (k - 0.2f) / 0.8f);
            if (destelloError != null) destelloError.alpha = f * fuerzaDestello;
            if (caja != null) caja.color = Color.Lerp(Color.white, rojo, f);
            dibujo.color = Color.Lerp(Color.white, rojo, f);
            yield return null;
        }
        if (destelloError != null) destelloError.gameObject.SetActive(false);
    }

    IEnumerator Volver()
    {
        Vector2 p0 = tarjeta.anchoredPosition;
        float e0 = tarjeta.localScale.x, x = 0f;
        while (x < 0.35f && !arrastrando && soltada == 0)
        {
            x += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, x / 0.35f);
            tarjeta.anchoredPosition = Vector2.Lerp(p0, casa, k);
            tarjeta.localScale = Vector3.one * Mathf.Lerp(e0, 1f, k);
            yield return null;
        }
    }

    /// La tarjeta sube un poquito y cae dentro de la caja.
    IEnumerator Guardar(RectTransform caja)
    {
        QuitarPista();
        Vector2 p0 = tarjeta.anchoredPosition, boca = caja.anchoredPosition + Vector2.up * caja.rect.height * 0.3f;
        float e0 = tarjeta.localScale.x, x = 0f;
        const float dur = 0.6f;
        while (x < dur)
        {
            x += Time.deltaTime;
            float k = Mathf.Clamp01(x / dur), s = Mathf.SmoothStep(0f, 1f, k);
            tarjeta.anchoredPosition = Vector2.Lerp(p0, boca, s) + Vector2.up * Mathf.Sin(k * Mathf.PI) * 45f;
            tarjeta.localScale = Vector3.one * Mathf.Lerp(e0, 0f, s * s);
            yield return null;
        }
        SonidosCap3.Campanita();
        yield return DialogoCap2.Rebote(caja, 0.35f, 0.12f);
    }
}
