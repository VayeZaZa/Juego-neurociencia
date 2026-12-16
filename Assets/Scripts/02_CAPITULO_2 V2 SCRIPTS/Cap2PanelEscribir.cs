using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2: pregunta con respuestas listas para tocar y, debajo, un campo para escribir la propia.
/// Usa la misma UI negra de respuestas del guía, sobre un fondo oscurecido para que se lea bien.
/// Uso: yield return panel.Preguntar("¿…?", new[]{"op 1","op 2","op 3"}); string r = panel.Texto;
/// </summary>
public class Cap2PanelEscribir : MonoBehaviour
{
    public TMP_Text textoPregunta;
    [Tooltip("Botones de las respuestas sugeridas")]
    public Button[] opciones;
    public TMP_Text[] textosOpciones;
    [Tooltip("Chulito de cada respuesta (se ve al elegirla)")]
    public GameObject[] checks;
    [Tooltip("Campo donde se escribe (siempre visible, debajo de las respuestas)")]
    public TMP_InputField campo;
    public Button botonConfirmar;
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
        if (botonConfirmar != null) botonConfirmar.onClick.AddListener(Confirmar);
        if (campo != null)
        {
            campo.characterLimit = maximoLetras;
            campo.onSelect.AddListener(_ => Elegir(opciones.Length));   // al tocar el campo, su respuesta es la escrita
            campo.onValueChanged.AddListener(_ => RevisarConfirmar());
        }
    }

    /// conVoz: el guía dice la pregunta al salir el panel (cuando no la acaba de decir en el diálogo).
    public IEnumerator Preguntar(string pregunta, string[] sugeridas, bool conVoz = false)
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
        if (campo != null) { campo.text = ""; }
        if (botonConfirmar != null) botonConfirmar.gameObject.SetActive(false);
        Pintar();
        if (conVoz) Nucleo.VozGuia.Decir(pregunta);
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, true, 0.6f);
        while (!confirmado) yield return null;
        Nucleo.VozGuia.Callar();
        if (botonConfirmar != null) yield return DialogoCap2.Rebote(botonConfirmar.transform, 0.25f);
        if (campo != null) campo.DeactivateInputField();
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, false, 0.4f);
    }

    void Elegir(int i)
    {
        if (confirmado || elegida == i) return;
        elegida = i;
        SonidosCap3.Click();
        Pintar();
        if (i < opciones.Length)
        {
            if (opciones[i] != null) StartCoroutine(DialogoCap2.Rebote(opciones[i].transform, 0.22f, 0.06f));
            if (campo != null) campo.DeactivateInputField();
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
        for (int i = 0; i < opciones.Length; i++)
        {
            if (i < checks.Length && checks[i] != null) checks[i].SetActive(i == elegida);
            // las no elegidas bajan un poquito para que se note cuál es la suya
            var img = opciones[i] != null ? opciones[i].GetComponent<Image>() : null;
            if (img != null) img.color = elegida < 0 || i == elegida ? Color.white : new Color(1f, 1f, 1f, 0.85f);
        }
        if (campo != null && campo.image != null)
            campo.image.color = elegida == opciones.Length || elegida < 0 ? Color.white : new Color(1f, 1f, 1f, 0.85f);
    }
}
