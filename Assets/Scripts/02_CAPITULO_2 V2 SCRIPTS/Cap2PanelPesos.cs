using System.Collections;
using Nucleo;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2, Sala 3: tres barras, cada una entre dos voces. El jugador desliza su carita hacia la que más pesa en él.
/// Barra 1: Motivación - Estrés.  Barra 2: Sensibilidad - Miedo.  Barra 3: Atención - Memoria.
/// Uso: yield return panel.Preguntar();  // luego leer panel.Valor(0..2): 0 = izquierda, 1 = derecha
/// </summary>
public class Cap2PanelPesos : MonoBehaviour
{
    public Slider[] barras = new Slider[3];
    [Tooltip("Las voces de cada extremo (la que va ganando crece)")]
    public RectTransform[] izquierda = new RectTransform[3];
    public RectTransform[] derecha = new RectTransform[3];
    [Tooltip("La carita del jugador que se arrastra")]
    public Image[] caritas = new Image[3];
    public Sprite caraHombre;
    public Sprite caraMujer;
    public Button botonListo;
    [Tooltip("Manito que enseña a deslizar la primera barra")]
    public RectTransform manito;

    public float Valor(int barra) => barras[barra].value / 100f;

    bool listo, movio, abierto;
    float tManito;

    void Awake()
    {
        foreach (var b in barras) b.onValueChanged.AddListener(v => Movio());
        if (botonListo != null) botonListo.onClick.AddListener(() => { if (abierto && movio && !listo) { listo = true; SonidosCap3.Click(); } });
    }

    public IEnumerator Preguntar()
    {
        foreach (var b in barras) b.SetValueWithoutNotify(50f);
        foreach (var c in caritas) c.sprite = Progreso.Avatar == 2 ? caraMujer : caraHombre;
        listo = movio = false;
        tManito = 0f;
        botonListo.gameObject.SetActive(false);
        if (manito != null) manito.gameObject.SetActive(false);
        Pintar(1f);
        abierto = true;
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, true, 0.6f);
        while (!listo) yield return null;
        abierto = false;
        yield return DialogoCap2.Rebote(botonListo.transform, 0.25f);
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, false, 0.5f);
    }

    void Movio()
    {
        if (!abierto || movio) return;
        movio = true;
        botonListo.gameObject.SetActive(true);
        StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonListo.gameObject, 0.4f));
    }

    /// La voz hacia la que va la carita crece; la otra se hace más pequeña y tenue.
    public void Pintar(float k)
    {
        for (int i = 0; i < barras.Length; i++)
        {
            float v = Valor(i);
            PintarVoz(izquierda[i], 1f - v, k);
            PintarVoz(derecha[i], v, k);
        }
    }

    static void PintarVoz(RectTransform voz, float peso, float k)
    {
        if (voz == null) return;
        voz.localScale = Vector3.Lerp(voz.localScale, Vector3.one * Mathf.Lerp(0.72f, 1.22f, peso), k);
        var img = voz.GetComponent<Image>();
        if (img != null) { var c = img.color; c.a = Mathf.Lerp(c.a, Mathf.Lerp(0.45f, 1f, peso * 2f), k); img.color = c; }
    }

    void Update()
    {
        Pintar(1f - Mathf.Exp(-10f * Time.deltaTime));
        if (manito == null) return;
        bool hay = abierto && !movio;
        if (manito.gameObject.activeSelf != hay) manito.gameObject.SetActive(hay);
        if (!hay) return;
        // la manito va de un lado al otro de la primera carita
        tManito += Time.deltaTime;
        var h = barras[0].handleRect;
        Vector2 p = manito.parent.InverseTransformPoint(h.TransformPoint(h.rect.center));
        manito.anchoredPosition = p + new Vector2(8f + 60f * Mathf.Sin(tManito * 2.2f), -34f);
    }
}
