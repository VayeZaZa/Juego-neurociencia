using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Capítulo 2: panel «¿Cuánta confianza tienes?» del 1 al 5.
/// Cinco botones grandes con su número y una etiqueta debajo; el elegido se pone azul marino.
/// Uso: yield return panel.Preguntar("¿…?"); int valor = panel.Valor;   // 1 a 5
/// </summary>
public class Cap2PanelConfianza : MonoBehaviour
{
    public TMP_Text textoPregunta;
    public Button[] botones = new Button[5];
    public TMP_Text[] numeros = new TMP_Text[5];
    public Button botonConfirmar;
    public Sprite spriteNormal;
    public Sprite spriteElegido;
    public Color colorNumero = new Color(0.12f, 0.2f, 0.42f);
    public Color colorNumeroElegido = Color.white;

    public int Valor { get; private set; }

    bool confirmado;

    void Awake()
    {
        for (int i = 0; i < botones.Length; i++)
        {
            int n = i;
            if (botones[i] != null) botones[i].onClick.AddListener(() => Elegir(n + 1));
        }
        if (botonConfirmar != null) botonConfirmar.onClick.AddListener(() => { if (Valor > 0 && !confirmado) { confirmado = true; SonidosCap3.Click(); } });
        // OJO: no apagarse aquí. El panel empieza apagado en la escena, así que este Awake corre
        // justo cuando se muestra por primera vez; si se apagara, nunca se vería (era el bug).
    }

    /// conVoz: el guía dice la pregunta al salir el panel (cuando no la acaba de decir en el diálogo).
    public IEnumerator Preguntar(string pregunta, bool conVoz = false)
    {
        Valor = 0;
        confirmado = false;
        if (textoPregunta != null) textoPregunta.text = DialogoCap2.Completar(pregunta);
        Pintar();
        if (botonConfirmar != null) botonConfirmar.gameObject.SetActive(false);
        if (conVoz) Nucleo.VozGuia.Decir(pregunta);
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, true, 0.6f);
        while (!confirmado) yield return null;
        Nucleo.VozGuia.Callar();
        if (botonConfirmar != null) yield return DialogoCap2.Rebote(botonConfirmar.transform, 0.25f);
        yield return CinematicaDescensoCap3.FundirPanel(gameObject, false, 0.4f);
    }

    void Elegir(int valor)
    {
        if (confirmado) return;
        Valor = valor;
        SonidosCap3.Click();
        Pintar();
        StartCoroutine(DialogoCap2.Rebote(botones[valor - 1].transform, 0.22f, 0.1f));
        if (botonConfirmar != null && !botonConfirmar.gameObject.activeSelf)
        {
            botonConfirmar.gameObject.SetActive(true);
            StartCoroutine(CinematicaDescensoCap3.FundirBoton(botonConfirmar.gameObject, 0.4f));
        }
    }

    void Pintar()
    {
        for (int i = 0; i < botones.Length; i++)
        {
            bool elegido = i + 1 == Valor;
            var img = botones[i] != null ? botones[i].GetComponent<Image>() : null;
            if (img != null) img.sprite = elegido && spriteElegido != null ? spriteElegido : spriteNormal;
            if (i < numeros.Length && numeros[i] != null) numeros[i].color = elegido ? colorNumeroElegido : colorNumero;
        }
    }
}
