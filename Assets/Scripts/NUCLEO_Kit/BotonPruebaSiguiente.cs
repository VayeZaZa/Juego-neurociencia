#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// TEMPORAL, SOLO PARA PROBAR (no existe en el juego final): en la pantalla de fin de los capítulos 2 y 3
/// sale arriba un botón para pasar directo al siguiente capítulo. Para quitarlo, borrar este archivo.
/// </summary>
public class BotonPruebaSiguiente : MonoBehaviour
{
    GameObject boton;
    string siguiente;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Crear()
    {
        var go = new GameObject("PRUEBA · Siguiente capítulo");
        DontDestroyOnLoad(go);
        go.AddComponent<BotonPruebaSiguiente>();
    }

    void Start()
    {
        var lienzo = gameObject.AddComponent<Canvas>();
        lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
        lienzo.sortingOrder = 30000;
        var escala = gameObject.AddComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(800f, 600f);
        gameObject.AddComponent<GraphicRaycaster>();

        boton = new GameObject("Boton", typeof(RectTransform), typeof(Image), typeof(Button));
        var rt = (RectTransform)boton.transform;
        rt.SetParent(transform, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 1f);
        rt.anchoredPosition = new Vector2(-12f, -12f);
        rt.sizeDelta = new Vector2(170f, 36f);
        boton.GetComponent<Image>().color = new Color(0.16f, 0.34f, 0.7f);
        boton.GetComponent<Button>().onClick.AddListener(Pasar);

        var texto = new GameObject("Texto", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
        var rtt = texto.rectTransform;
        rtt.SetParent(rt, false);
        rtt.anchorMin = Vector2.zero; rtt.anchorMax = Vector2.one; rtt.offsetMin = rtt.offsetMax = Vector2.zero;
        texto.alignment = TMPro.TextAlignmentOptions.Center;
        texto.fontSize = 15f;
        texto.raycastTarget = false;
        texto.text = "Siguiente capítulo >";
        boton.SetActive(false);
    }

    void Update()
    {
        string escena = SceneManager.GetActiveScene().name;
        siguiente = escena == "07_Capitulo_2_v2" ? "08_Capitulo_3" : escena == "08_Capitulo_3" ? "09_Capitulo_4" : null;
        bool mostrar = false;
        if (siguiente != null)
        {
            var fin = FindFirstObjectByType<FinCapitulo3>();
            mostrar = fin != null && fin.pantalla != null && fin.pantalla.gameObject.activeInHierarchy && fin.pantalla.alpha > 0.5f;
        }
        if (boton.activeSelf != mostrar) boton.SetActive(mostrar);
    }

    void Pasar()
    {
        if (siguiente == null) return;
        Nucleo.VozGuia.Callar();
        // por ruta: el capítulo 4 todavía no está en la lista de escenas del juego
        UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/" + siguiente + ".unity", new LoadSceneParameters(LoadSceneMode.Single));
    }
}
#endif
