using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Capítulo 4 · Lo que repiten todas las salas: el letrero final y la subida por el camino de luz.
/// </summary>
public static class Cap4Comun
{
    static DialogoCap2 D => DialogoCap2.I;

    /// <summary>Sale el letrero, el guía lo lee y sigue solo después de una pausa.</summary>
    public static IEnumerator MostrarLetrero(CanvasGroup letrero, TMP_Text texto, string frase)
    {
        texto.text = frase;
        letrero.gameObject.SetActive(true);
        letrero.blocksRaycasts = false;
        SonidosCap3.Premio();   // la misma melodía de los letreros del capítulo 2
        D.StartCoroutine(DialogoCap2.PopSuave(letrero.transform, 0.9f));
        yield return DialogoCap2.Fundir(letrero, 0f, 1f, 0.6f);
        yield return D.LeerBanner(frase);
        yield return Nucleo.RitmoDialogo.PausaLetrero();
        yield return Apagar(letrero, 0.6f);
    }

    public static IEnumerator Apagar(CanvasGroup g, float duracion)
    {
        yield return DialogoCap2.Fundir(g, g.alpha, 0f, duracion);
        g.gameObject.SetActive(false);
    }

    /// <summary>Se encienden las losas, la alarmita sube saltando y ellos la siguen. Termina en negro.</summary>
    public static IEnumerator Subir(AlarmitaCap4 alarmita, Transform[] losas, Transform camara, Transform finCaminata, Vector3 separacion, float velocidad)
    {
        bool camaraQuieta = false, caminaron = false, subio = false;
        D.StartCoroutine(Hacer(D.MoverCamara(camara, 4f), () => camaraQuieta = true));
        foreach (var l in losas)
        {
            D.StartCoroutine(Crecer(l));
            yield return new WaitForSeconds(0.14f);
        }
        SonidosCap3.Campanita();
        var puntos = new Vector3[losas.Length];
        for (int i = 0; i < losas.Length; i++) puntos[i] = losas[i].position + Vector3.up * 0.15f;
        D.StartCoroutine(Hacer(alarmita.Correr(puntos, 8.5f, null, 1.3f), () => subio = true));
        yield return new WaitForSeconds(0.8f);
        Vector3 lado = finCaminata.rotation * separacion;
        D.StartCoroutine(Hacer(D.CaminarJuntos(D.Jugador.transform.position, finCaminata.position - lado, D.guia.position, finCaminata.position + lado, velocidad, 0.6f), () => caminaron = true));
        while (!subio) yield return null;
        SonidosCap3.Whoosh();
        yield return DialogoCap2.Fundir(D.fundidoNegro, 0f, 1f, 1.2f);
        while (!caminaron || !camaraQuieta) yield return null;
    }

    /// <summary>Los escalones salen de la pared uno por uno, con un rebotico. «adentro»: hacia dónde se esconden.</summary>
    public static IEnumerator SacarEscalones(Transform[] escalones, Vector3 adentro)
    {
        foreach (var e in escalones) { D.StartCoroutine(Sacar(e, adentro)); SonidosCap3.Pop(); yield return new WaitForSeconds(0.22f); }
    }

    static IEnumerator Sacar(Transform e, Vector3 adentro)
    {
        Vector3 fin = e.localPosition, ini = fin + adentro;
        e.localPosition = ini;
        e.gameObject.SetActive(true);
        for (float x = 0f; x < 0.55f; x += Time.deltaTime)
        {
            float u = x / 0.55f - 1f;
            e.localPosition = Vector3.LerpUnclamped(ini, fin, 1f + 2.2f * u * u * u + 1.2f * u * u);
            yield return null;
        }
        e.localPosition = fin;
    }

    /// <summary>La alarmita corre por las losas y se mete por la puertita; la cámara la persigue, el guía y el jugador la miran,
    /// y el color de la puerta cubre la pantalla (termina cubierta). La puertita mira hacia su «forward».</summary>
    public static IEnumerator HuirPorPuerta(AlarmitaCap4 alarmita, Transform[] losas, Transform puerta, Vector3 camaraDetras, Vector3 camaraPuerta, Color colorPuerta)
    {
        bool escapo = false;
        D.StartCoroutine(Hacer(Huir(alarmita, losas, puerta), () => escapo = true));
        D.camaraLibre = true;      // desde aquí la cámara va detrás de ella
        Transform camara = D.camara.transform;
        Vector3 vel = Vector3.zero, mira = alarmita.transform.position + Vector3.up * 4.5f, velMira = Vector3.zero;
        float arranque = 0f, salida = 0f, altoPiso = alarmita.transform.position.y, altoPuerta = puerta.position.y;
        var tapa = D.fundidoNegro.GetComponent<UnityEngine.UI.Image>();
        Color antes = tapa.color;
        Quaternion rot0 = camara.rotation;
        while (salida < 2.6f)
        {
            float dt = Time.deltaTime;
            arranque += dt;
            if (arranque < 2.5f) { GirarHacia(D.Jugador.transform, alarmita.transform.position); GirarHacia(D.guia, alarmita.transform.position); }
            float sube = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(altoPiso, altoPuerta, alarmita.transform.position.y));
            Vector3 ella = alarmita.transform.position;
            if (escapo)
            {
                // ya se fue: acercamiento lento a la puertita y su color cubre la pantalla
                if (salida == 0f) { tapa.color = colorPuerta; D.StartCoroutine(Cubrir()); }
                salida += dt;
                ella = puerta.position + puerta.forward * 3.5f;
            }
            Vector3 detras = Vector3.Lerp(camaraDetras, camaraPuerta, sube);
            if (escapo) detras *= 0.72f;
            camara.position = Vector3.SmoothDamp(camara.position, ella + detras, ref vel, escapo ? 1.1f : 0.75f);
            mira = Vector3.SmoothDamp(mira, ella + Vector3.up * Mathf.Lerp(4.2f, 5.6f, sube), ref velMira, 0.35f);
            camara.rotation = Quaternion.Slerp(rot0, Quaternion.LookRotation(mira - camara.position), Mathf.SmoothStep(0f, 1f, arranque / 1.2f));
            yield return null;
        }
        D.camaraLibre = false;
        D.StartCoroutine(DevolverColor(tapa, antes));
    }

    static IEnumerator Huir(AlarmitaCap4 alarmita, Transform[] losas, Transform puerta)
    {
        var camino = new Vector3[losas.Length];
        for (int i = 0; i < losas.Length; i++) camino[i] = losas[i].position + Vector3.up * 0.15f;
        D.StartCoroutine(Encender(losas));
        yield return alarmita.Correr(camino, 11.5f, null, 1.2f);
        // arriba se voltea un momentico, da un brinco y se va
        yield return alarmita.Mirar(D.camara.transform.position, 0.3f);
        yield return alarmita.Sonar(0.7f, 0.6f);
        yield return alarmita.Correr(new[] { puerta.position }, 9f);
        SonidosCap3.Pop();
        alarmita.gameObject.SetActive(false);
    }

    static IEnumerator Encender(Transform[] losas)
    {
        foreach (var l in losas) { D.StartCoroutine(Crecer(l)); yield return new WaitForSeconds(0.2f); }
    }

    static IEnumerator Cubrir()
    {
        yield return new WaitForSeconds(1f);
        SonidosCap3.Whoosh();
        yield return DialogoCap2.Fundir(D.fundidoNegro, 0f, 1f, 1.2f);
    }

    static IEnumerator DevolverColor(UnityEngine.UI.Image tapa, Color color)
    {
        while (D.fundidoNegro.alpha > 0.02f) yield return null;
        tapa.color = color;
    }

    static void GirarHacia(Transform quien, Vector3 punto)
    {
        Vector3 dir = punto - quien.position; dir.y = 0f;
        if (dir.sqrMagnitude > 0.01f) quien.rotation = Quaternion.Slerp(quien.rotation, Quaternion.LookRotation(dir), 1f - Mathf.Exp(-5f * Time.deltaTime));
    }

    /// <summary>Aparece creciendo desde nada hasta su tamaño.</summary>
    public static IEnumerator Crecer(Transform t)
    {
        Vector3 escala = t.localScale;
        t.localScale = Vector3.zero;
        t.gameObject.SetActive(true);
        float x = 0f;
        while (x < 0.4f)
        {
            x += Time.deltaTime;
            t.localScale = escala * Mathf.SmoothStep(0f, 1f, x / 0.4f);
            yield return null;
        }
        t.localScale = escala;
    }

    /// <summary>Gira suave a alguien hacia un punto.</summary>
    public static IEnumerator Mirar(Transform quien, Vector3 objetivo, float duracion = 0.8f)
    {
        Vector3 dir = objetivo - quien.position; dir.y = 0f;
        Quaternion a = quien.rotation, b = Quaternion.LookRotation(dir);
        float x = 0f;
        while (x < duracion)
        {
            x += Time.deltaTime;
            quien.rotation = Quaternion.Slerp(a, b, Mathf.SmoothStep(0f, 1f, x / duracion));
            yield return null;
        }
    }

    public static IEnumerator Hacer(IEnumerator rutina, System.Action alFinal)
    {
        yield return rutina;
        alFinal?.Invoke();
    }
}
