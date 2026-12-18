using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nucleo
{
    /// <summary>
    /// Da vida a la cara del guía y del jugador en todas las escenas, sin poner nada a mano: parpadean despacito
    /// (cambia el dibujo a ojos cerrados) y al guía se le mueve el bigote mientras habla.
    /// Dibujos en Resources/Caras; el movimiento del bigote lo prepara ArregloPersonajes al importar el modelo.
    /// </summary>
    public class CaraViva : MonoBehaviour
    {
        static readonly int Base = Shader.PropertyToID("_BaseMap");
        static readonly int IdHablando = Animator.StringToHash("Hablando");

        // malla de cada personaje -> nombre de sus dibujos
        static readonly string[,] Personajes = { { "tripo_node_36feb888", "GUIA" }, { "tripo_node_42c7cadf", "HOMBRE" }, { "tripo_node_6afb0a0c", "MUJER" } };

        const float Bajar = 0.11f, Cerrados = 0.22f, Subir = 0.14f;

        SkinnedMeshRenderer cara;
        Animator animator;
        Texture media, cerrado, abiertos;
        MaterialPropertyBlock bloque;
        int bigote = -1;
        bool puedeHablar;
        float fuerza, tiempo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Empezar()
        {
            SceneManager.sceneLoaded -= AlCargar;
            SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            foreach (var raiz in escena.GetRootGameObjects())
                foreach (var r in raiz.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    for (int i = 0; i < Personajes.GetLength(0); i++)
                        if (r.sharedMesh != null && r.sharedMesh.name == Personajes[i, 0] && r.GetComponent<CaraViva>() == null)
                            r.gameObject.AddComponent<CaraViva>().Preparar(r, Personajes[i, 1]);
        }

        void Preparar(SkinnedMeshRenderer r, string nombre)
        {
            cara = r;
            animator = r.GetComponentInParent<Animator>(true);
            media = Resources.Load<Texture>("Caras/" + nombre + "_Ojos_Media");
            cerrado = Resources.Load<Texture>("Caras/" + nombre + "_Ojos_Cerrado");
            abiertos = r.sharedMaterial != null ? r.sharedMaterial.GetTexture(Base) : null;
            bigote = r.sharedMesh.GetBlendShapeIndex("Bigote");
            bloque = new MaterialPropertyBlock();
            if (isActiveAndEnabled) { StopAllCoroutines(); StartCoroutine(Parpadear()); }
        }

        void OnEnable()
        {
            if (cara != null) StartCoroutine(Parpadear());
        }

        void OnDisable()
        {
            StopAllCoroutines();
            if (cara != null && abiertos != null) Ojos(abiertos);
        }

        IEnumerator Parpadear()
        {
            if (media == null || cerrado == null || abiertos == null) yield break;
            yield return new WaitForSeconds(Random.Range(0.8f, 3f));
            while (true)
            {
                Ojos(media);
                yield return new WaitForSeconds(Bajar);
                Ojos(cerrado);
                yield return new WaitForSeconds(Cerrados);
                Ojos(media);
                yield return new WaitForSeconds(Subir);
                Ojos(abiertos);
                yield return new WaitForSeconds(Random.Range(3f, 5.5f));
            }
        }

        void Ojos(Texture dibujo)
        {
            cara.GetPropertyBlock(bloque);
            bloque.SetTexture(Base, dibujo);
            cara.SetPropertyBlock(bloque);
        }

        void Update()
        {
            if (bigote < 0 || animator == null) return;
            fuerza = Mathf.MoveTowards(fuerza, Habla() ? 1f : 0f, Time.deltaTime * 5f);
            if (fuerza > 0f) tiempo += Time.deltaTime;
            // dos ritmos mezclados: sube y baja como con sílabas, nunca igual
            float s = Mathf.Abs(Mathf.Sin(tiempo * 7.5f)) * (0.65f + 0.35f * Mathf.Sin(tiempo * 2.9f));
            cara.SetBlendShapeWeight(bigote, 100f * fuerza * s);
        }

        bool Habla()
        {
            if (!animator.isActiveAndEnabled || animator.runtimeAnimatorController == null) return false;
            if (!puedeHablar)
                foreach (var p in animator.parameters)
                    if (p.nameHash == IdHablando) puedeHablar = true;
            return puedeHablar && animator.GetBool(IdHablando);
        }
    }
}
