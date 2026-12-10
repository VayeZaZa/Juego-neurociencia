using UnityEngine;

/// <summary>
/// Hace flotar un objeto suavemente: sube y baja un poco y gira despacio.
/// Para decoraciones (células, cristales...). Cada objeto arranca en un momento distinto.
/// </summary>
public class FlotarSuave : MonoBehaviour
{
    public float altura = 0.6f;
    public float velocidad = 0.6f;
    public float giroPorSegundo = 12f;

    Vector3 inicio;
    float desfase;

    void Start()
    {
        inicio = transform.localPosition;
        desfase = Random.Range(0f, 10f);
    }

    void Update()
    {
        float y = Mathf.Sin((Time.time + desfase) * velocidad) * altura;
        transform.localPosition = inicio + Vector3.up * y;
        transform.Rotate(0f, giroPorSegundo * Time.deltaTime, 0f, Space.World);
    }
}
