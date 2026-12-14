using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2: pregunta con respuestas sugeridas + «Escribir la mía».
/// Hay varias opciones listas para tocar; si ninguna le sirve, el jugador toca «Escribir la mía»
/// y aparece un campo grande para escribir con sus palabras.
/// Uso: yield return panel.Preguntar("¿…?", new[]{"op 1","op 2","op 3"}); string r = panel.Texto;
/// </summary>
public class Cap2PanelEscribir : MonoBehaviour
{
    public TMP_Text textoPregunta;
    [Tooltip("Botones de las respuestas sugeridas")]
    public Button[] opciones;
    public TMP_Text[] textosOpciones;
    [Tooltip("Botón «Escribir la mía»")]
    public Button botonEscribir;
    [Tooltip("Campo donde se escribe (aparece al tocar «Escribir la mía»)")]
    public TMP_InputField campo;
    public Button botonConfirmar;
    public Sprite spriteNormal;
    public Sprite spriteElegido;
    public int maximoLetras = 160;

    /// <summary>Lo que respondió el jugador (la opción elegida o lo que escribió).</summary>
    public string Texto { get; private set; } = "";
    /// <summary>true si escribió su propia respuesta.</summary>
    public bool Escribio { get; private set; }

    int elegida = -1;   // -1 nada, 0..n-1 opción, n = escribir
    bool confirmado, listo;

    void Awake() { Preparar(); }

    void Preparar()
    {
        if (listo) return;
        listo = true;
        for (int i = 0; i < opciones.Length; i++)
        {
            int n = i;
            if (opciones[i] != null) opciones[i].onClick.AddListener(() => Elegir(n));
        }
        if (botonEscribir != null) botonEscribir.onClick.AddListener(() => Elegir(opciones.Length));
        if (botonConfirmar != null) botonConfirmar.onClick.AddListener(Confirmar);
        if (campo != null)
        {
            campo.characterLimit = maximoLetras;
            campo.onValueChanged.AddListener(_ => RevisarConfirmar());
        }
    }

    public IEnumerator Preguntar(string pregunta, string[] sugeridas)
    {
        Preparar();
        Texto = ""; Escribio = false; elegida = -1; confirmado = false;
        if (textoPregunta != null) textoPregunta.text = DialogoCap2.Completar(pregunta);
        for (int i = 0; i < opciones.Length; i++)
        {
            bool usada = sugeridas != null && i < sugeridas.Length && !string.IsNullOrEmpty(sugeridas[i]);
            if (opciones[i] != null) opciones[i].gameObject.SetActive(usada);
            if (usada && i < textosOpciones.Length && textosOpciones[i] != null) textosOpciones[i].text = DialogoCap2.Completar(sugeridas[i]);
        }
        if (campo != null) { campo.text = ""; campo.gameObject.SetActive(false); }
        if (botonConfirmar != null) botonConfirmar.gameObject.SetActive(false);
        Pintar();
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, true, 0.6f);
        while (!confirmado) yield return null;
        if (botonConfirmar != null) yield return DialogoCap2.Rebote(botonConfirmar.transform, 0.25f);
        if (campo != null) campo.DeactivateInputField();
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, false, 0.4f);
    }

    void Elegir(int i)
    {
        if (confirmado) return;
        elegida = i;
        SonidosCap3.Click();
        Pintar();
        Button b = i < opciones.Length ? opciones[i] : botonEscribir;
        if (b != null) StartCoroutine(DialogoCap2.Rebote(b.transform, 0.22f, 0.06f));
        bool escribir = i == opciones.Length;
        if (campo != null)
        {
            if (escribir && !campo.gameObject.activeSelf)
            {
                campo.gameObject.SetActive(true);
                StartCoroutine(CinematicaDescensoCap3.FundirBoton(campo.gameObject, 0.4f));
            }
            else if (!escribir) campo.gameObject.SetActive(false);
            if (escribir) { campo.Select(); campo.ActivateInputField(); }   // en el celular abre el teclado
        }
        RevisarConfirmar();
    }

    void RevisarConfirmar()
    {
        if (botonConfirmar == null) return;
        bool puede = elegida >= 0 && (elegida < opciones.Length || (campo != null && campo.text.Trim().Length > 0));
        if (puede && !botonConfirmar.gameObject.activeSelf)
        {
            botonConfirmar.gameObject.SetActive(true);
            StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonConfirmar.gameObject, 0.4f));
        }
        else if (!puede) botonConfirmar.gameObject.SetActive(false);
    }

    void Confirmar()
    {
        if (confirmado || elegida < 0) return;
        if (elegida < opciones.Length)
        {
            Texto = elegida < textosOpciones.Length && textosOpciones[elegida] != null ? textosOpciones[elegida].text : "";
            Escribio = false;
        }
        else
        {
            if (campo == null || campo.text.Trim().Length == 0) return;
            Texto = campo.text.Trim();
            Escribio = true;
        }
        confirmado = true;
        SonidosCap3.Click();
    }

    void Pintar()
    {
        for (int i = 0; i <= opciones.Length; i++)
        {
            Button b = i < opciones.Length ? opciones[i] : botonEscribir;
            var img = b != null ? b.GetComponent<Image>() : null;
            if (img != null) img.sprite = i == elegida && spriteElegido != null ? spriteElegido : spriteNormal;
        }
    }
}
