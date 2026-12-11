using UnityEngine;

/// <summary>
/// Mantiene el mismo ancho de visión en cualquier pantalla.
/// Los encuadres se diseñaron para celular (pantalla muy ancha, ~20:9). En pantallas más angostas
/// (PC 16:9) la cámara abre un poco el ángulo vertical para que no se corten los costados.
/// En pantallas iguales o más anchas que la de referencia no cambia nada.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CamaraAnchoFijo : MonoBehaviour
{
    [Tooltip("Ángulo vertical con el que se diseñaron los encuadres")]
    public float fovBase = 60f;
    [Tooltip("Proporción de pantalla de referencia (ancho / alto). 20:9 ≈ 2.2")]
    public float proporcionReferencia = 2.2f;

    Camera cam;

    void Awake() => cam = GetComponent<Camera>();

    void LateUpdate()
    {
        float proporcion = cam.aspect;
        if (proporcion >= proporcionReferencia) { cam.fieldOfView = fovBase; return; }
        // mismo ángulo horizontal que la referencia
        float mitadHorizontal = Mathf.Atan(Mathf.Tan(fovBase * 0.5f * Mathf.Deg2Rad) * proporcionReferencia);
        cam.fieldOfView = 2f * Mathf.Atan(Mathf.Tan(mitadHorizontal) / proporcion) * Mathf.Rad2Deg;
    }
}
