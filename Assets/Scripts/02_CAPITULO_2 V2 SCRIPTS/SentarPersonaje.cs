using UnityEngine;

/// <summary>
/// Sienta a un personaje humanoide en una silla sin necesitar animación de "sentado":
/// después de su animación (idle, hablar…) dobla muslos hacia adelante y canillas hacia abajo,
/// y acomoda el cuerpo para que la cadera quede sobre el asiento. El torso y los brazos siguen animados.
/// Se agrega solo con DialogoCap2.Sentar(personaje, asiento) y se quita con DialogoCap2.Levantar.
/// </summary>
[DefaultExecutionOrder(1000)]
public class SentarPersonaje : MonoBehaviour
{
    [Tooltip("Punto sobre el asiento: su posición es donde va la cadera y su frente hacia dónde mira el personaje")]
    public Transform asiento;
    [Tooltip("Qué tan abiertas quedan las rodillas (grados)")]
    public float aperturaRodillas = 8f;
    [Tooltip("Inclinación de las canillas hacia adelante (grados)")]
    public float inclinacionCanillas = 8f;
    [Range(0f, 1f)] public float peso = 1f;

    Animator anim;

    void Awake() { anim = GetComponent<Animator>(); }

    void LateUpdate()
    {
        if (asiento == null || peso <= 0f) return;
        if (anim == null) anim = GetComponent<Animator>();
        if (anim == null || !anim.isHuman) return;

        Vector3 frente = asiento.forward; frente.y = 0f; frente.Normalize();
        Vector3 derecha = Vector3.Cross(Vector3.up, frente);
        transform.rotation = Quaternion.LookRotation(frente);

        Doblar(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, -1f, frente, derecha);
        Doblar(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, 1f, frente, derecha);

        // la cadera sobre el asiento (corrige también el desfase propio del modelo)
        Transform cadera = anim.GetBoneTransform(HumanBodyBones.Hips);
        if (cadera != null) transform.position += (asiento.position - cadera.position) * peso;
    }

    void Doblar(HumanBodyBones muslo, HumanBodyBones canilla, HumanBodyBones pie, float lado, Vector3 frente, Vector3 derecha)
    {
        Transform m = anim.GetBoneTransform(muslo), c = anim.GetBoneTransform(canilla), p = anim.GetBoneTransform(pie);
        if (m == null || c == null || p == null) return;
        // muslo hacia adelante (un poco abierto)
        Vector3 haciaMuslo = Quaternion.AngleAxis(aperturaRodillas * lado, Vector3.up) * frente;
        Apuntar(m, c.position - m.position, haciaMuslo);
        // canilla hacia abajo (un poco adelantada)
        Vector3 haciaCanilla = Quaternion.AngleAxis(-inclinacionCanillas, derecha) * Vector3.down;
        Apuntar(c, p.position - c.position, haciaCanilla);
    }

    void Apuntar(Transform hueso, Vector3 direccionActual, Vector3 direccionDeseada)
    {
        if (direccionActual.sqrMagnitude < 1e-6f) return;
        Quaternion giro = Quaternion.FromToRotation(direccionActual, direccionDeseada);
        hueso.rotation = Quaternion.Slerp(Quaternion.identity, giro, peso) * hueso.rotation;
    }
}
