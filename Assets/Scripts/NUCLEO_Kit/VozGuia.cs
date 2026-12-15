using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Nucleo
{
    /// <summary>
    /// Voz del guía. Las voces viven en Resources/Voces/&lt;Capitulo&gt;/ junto a un "indice.txt"
    /// con una línea por frase: texto (tal cual está en Unity, con {nombre} y {o}) TAB clave hombre TAB clave mujer.
    /// Uso: VozGuia.Decir(frase) al mostrarla; VozGuia.Callar() al pulsar Continuar.
    /// Mientras habla, la música baja un poquito (MusicManager.VozHablando).
    /// </summary>
    public class VozGuia : MonoBehaviour
    {
        /// <summary>Volumen de la voz (0 a 1). Se guarda para el futuro menú de ajustes.</summary>
        public static float Volumen
        {
            get => PlayerPrefs.GetFloat("VolumenVoz", 1f);
            set { PlayerPrefs.SetFloat("VolumenVoz", Mathf.Clamp01(value)); PlayerPrefs.Save(); }
        }

        /// <summary>Modo automático (para el futuro ajuste): los diálogos pasan solos al terminar la voz.</summary>
        public static bool ModoAutomatico
        {
            get => PlayerPrefs.GetInt("DialogoAutomatico", 0) == 1;
            set { PlayerPrefs.SetInt("DialogoAutomatico", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Segundos que espera el modo automático después de que el guía termina de hablar.</summary>
        public const float PausaAutomatica = 1f;

        static VozGuia instancia;
        static Dictionary<string, string[]> indice;
        static float finUltimaVoz = -1f;     // momento (tiempo real) en que termina la voz actual

        AudioSource fuente;
        Coroutine apagado;

        /// <summary>Segundos que lleva la frase actual y cuánto dura (para escribir el texto al ritmo de la voz).</summary>
        public static float Tiempo => instancia != null && instancia.fuente != null ? instancia.fuente.time : 0f;
        public static float Duracion => instancia != null && instancia.fuente != null && instancia.fuente.clip != null ? instancia.fuente.clip.length : 0f;

        /// <summary>Segundo en que empieza cada palabra de la frase actual (null si el índice no lo trae).</summary>
        public static float[] Marcas { get; private set; }

        /// <summary>True mientras suena una frase.</summary>
        public static bool Hablando => instancia != null && instancia.fuente != null && instancia.fuente.isPlaying;

        /// <summary>Para el modo automático: ya terminó de hablar y pasó la pausa.</summary>
        public static bool ListoParaAvanzar =>
            ModoAutomatico && !Hablando && finUltimaVoz >= 0f && Time.unscaledTime >= finUltimaVoz + PausaAutomatica;

        /// <summary>Busca la voz de esta frase y la reproduce. Devuelve false si la frase no tiene voz.</summary>
        public static bool Decir(string frase)
        {
            finUltimaVoz = -1f;
            Marcas = null;
            if (string.IsNullOrEmpty(frase)) { Detener(); return false; }
            CargarIndice();
            string[] claves;
            if (!indice.TryGetValue(Normalizar(frase), out claves)) { Detener(); return false; }
            string clave = Progreso.Avatar == 2 ? claves[1] : claves[0];
            var clip = Resources.Load<AudioClip>("Voces/" + clave);
            if (clip == null) { Debug.LogWarning("VozGuia: falta el audio " + clave); Detener(); return false; }

            string marcas = claves[Progreso.Avatar == 2 ? 3 : 2];
            if (marcas.Length > 0)
                Marcas = System.Array.ConvertAll(marcas.Split(','), m => float.Parse(m, System.Globalization.CultureInfo.InvariantCulture));

            var v = Asegurar();
            if (v.apagado != null) { v.StopCoroutine(v.apagado); v.apagado = null; }
            v.fuente.Stop();
            v.fuente.clip = clip;
            v.fuente.volume = Volumen;
            v.fuente.Play();
            finUltimaVoz = Time.unscaledTime + clip.length;
            return true;
        }

        /// <summary>Calla al guía con un fundido muy corto (sin golpe).</summary>
        public static void Callar(float duracion = 0.15f)
        {
            finUltimaVoz = -1f;
            if (instancia == null || !instancia.fuente.isPlaying) return;
            if (instancia.apagado != null) instancia.StopCoroutine(instancia.apagado);
            instancia.apagado = instancia.StartCoroutine(instancia.Apagar(duracion));
        }

        /// <summary>Espera a que termine la frase que está sonando (para frases sin Continuar).</summary>
        public static IEnumerator EsperarFin()
        {
            while (Hablando) yield return null;
        }

        static void Detener()
        {
            if (instancia != null && instancia.fuente != null) instancia.fuente.Stop();
        }

        void Update()
        {
            MusicManager.VozHablando = fuente != null && fuente.isPlaying;
        }

        void OnDisable()
        {
            MusicManager.VozHablando = false;
        }

        IEnumerator Apagar(float duracion)
        {
            float inicio = fuente.volume, t = 0f;
            while (t < duracion)
            {
                t += Time.unscaledDeltaTime;
                fuente.volume = Mathf.Lerp(inicio, 0f, t / duracion);
                yield return null;
            }
            fuente.Stop();
            fuente.volume = Volumen;
            apagado = null;
        }

        static VozGuia Asegurar()
        {
            if (instancia != null) return instancia;
            var go = new GameObject("Voz del guía");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<VozGuia>();
            instancia.fuente = go.AddComponent<AudioSource>();
            instancia.fuente.playOnAwake = false;
            instancia.fuente.loop = false;
            instancia.fuente.spatialBlend = 0f;   // 2D: se oye igual en toda la pantalla
            instancia.fuente.priority = 0;        // la voz nunca se corta por falta de canales
            return instancia;
        }

        static void CargarIndice()
        {
            if (indice != null) return;
            indice = new Dictionary<string, string[]>();
            // Cada capítulo tiene su carpeta (Voces/Cap3/indice.txt); las claves del índice no traen la carpeta.
            for (int n = 1; n <= 9; n++)
            {
                string carpeta = "Cap" + n + "/";
                var archivo = Resources.Load<TextAsset>("Voces/" + carpeta + "indice");
                if (archivo == null) continue;
                foreach (var linea in archivo.text.Split('\n'))
                {
                    var partes = linea.TrimEnd('\r').Split('\t');
                    if (partes.Length < 3) continue;
                    indice[Normalizar(partes[0])] = new[] { carpeta + partes[1], carpeta + partes[2], partes.Length > 3 ? partes[3].Trim() : "", partes.Length > 4 ? partes[4].Trim() : "" };
                }
            }
        }

        static string Normalizar(string s) => s.Replace("\r", "").Trim();
    }
}
