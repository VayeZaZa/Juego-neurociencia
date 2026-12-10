using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nucleo
{
    /// <summary>
    /// Fundidos a negro y cambio de escena para todo el juego.
    /// Pon UNO por escena, en un Canvas con un panel negro que tenga CanvasGroup.
    /// </summary>
    public class Fundido : MonoBehaviour
    {
        public static Fundido Instancia { get; private set; }

        [SerializeField] private CanvasGroup panelNegro;
        [SerializeField] private float duracion = 0.7f;
        [Tooltip("Si está activo, la escena empieza en negro y aparece suavemente.")]
        [SerializeField] private bool aparecerAlIniciar = true;

        public bool EnCurso { get; private set; }

        private void Awake()
        {
            if (Instancia != null && Instancia != this) { Destroy(gameObject); return; }
            Instancia = this;

            if (panelNegro != null)
            {
                panelNegro.alpha = aparecerAlIniciar ? 1f : 0f;
                panelNegro.blocksRaycasts = aparecerAlIniciar;
                panelNegro.gameObject.SetActive(aparecerAlIniciar);
            }
        }

        private void Start()
        {
            if (aparecerAlIniciar) StartCoroutine(FundirDesdeNegro());
        }

        public IEnumerator FundirANegro() => Animar(0f, 1f);
        public IEnumerator FundirDesdeNegro() => Animar(1f, 0f);

        /// <summary>Negro → ejecuta la acción (cambiar cámara, mover jugador...) → vuelve la imagen.</summary>
        public IEnumerator Transicion(Action enMedio, float pausa = 0.1f)
        {
            yield return FundirANegro();
            enMedio?.Invoke();
            yield return new WaitForSecondsRealtime(pausa);
            yield return FundirDesdeNegro();
        }

        /// <summary>Fundido a negro y carga la escena. Se puede llamar desde un botón (OnClick).</summary>
        public void CargarEscena(string nombreEscena)
        {
            if (!EnCurso) StartCoroutine(CargarEscenaCo(nombreEscena));
        }

        private IEnumerator CargarEscenaCo(string nombreEscena)
        {
            yield return FundirANegro();
            SceneManager.LoadScene(nombreEscena);
        }

        private IEnumerator Animar(float desde, float hasta)
        {
            if (panelNegro == null) yield break;

            EnCurso = true;
            panelNegro.gameObject.SetActive(true);
            panelNegro.blocksRaycasts = true;

            float t = 0f;
            while (t < duracion)
            {
                t += Time.unscaledDeltaTime;
                panelNegro.alpha = Mathf.Lerp(desde, hasta, t / duracion);
                yield return null;
            }
            panelNegro.alpha = hasta;

            if (hasta <= 0f)
            {
                panelNegro.blocksRaycasts = false;
                panelNegro.gameObject.SetActive(false);
            }
            EnCurso = false;
        }
    }
}
