using UnityEngine;

namespace Nucleo
{
    /// <summary>
    /// Datos del jugador y progreso guardado. Usa las mismas claves que el menú actual
    /// ("NombreJugador", "Avatar"), así que es compatible con los capítulos 1 y 2.
    /// Ejemplo: Progreso.CompletarCapitulo(3);  Progreso.Marcar("Cap3_Estacion1");
    /// </summary>
    public static class Progreso
    {
        public static string NombreJugador => PlayerPrefs.GetString("NombreJugador", "Explorador");
        public static int Avatar => PlayerPrefs.GetInt("Avatar", 1);

        public static void CompletarCapitulo(int numero) => Marcar($"Capitulo{numero}_Completado");
        public static bool CapituloCompletado(int numero) => EstaMarcado($"Capitulo{numero}_Completado");

        /// <summary>Marca algo como hecho (una estación, un minijuego...).</summary>
        public static void Marcar(string clave)
        {
            PlayerPrefs.SetInt(clave, 1);
            PlayerPrefs.Save();
        }

        public static bool EstaMarcado(string clave) => PlayerPrefs.GetInt(clave, 0) == 1;

        public static void GuardarNumero(string clave, int valor)
        {
            PlayerPrefs.SetInt(clave, valor);
            PlayerPrefs.Save();
        }

        public static int LeerNumero(string clave, int porDefecto = 0) => PlayerPrefs.GetInt(clave, porDefecto);

        /// <summary>Clave que indica que la cinemática inicial del capítulo 1 ya se vio.</summary>
        public const string ClaveIntroCap1 = "Cap1_IntroVista";

        /// <summary>True si ya hay un jugador con nombre y avatar guardados.</summary>
        public static bool HayJugadorGuardado()
        {
            return !string.IsNullOrWhiteSpace(PlayerPrefs.GetString("NombreJugador", ""))
                && PlayerPrefs.HasKey("Avatar");
        }

        /// <summary>
        /// Borra el progreso de los capítulos para un jugador nuevo.
        /// No borra el nombre ni el avatar (se guardan al elegirlos).
        /// Cuando agregues claves en capítulos nuevos, añádelas aquí.
        /// </summary>
        public static void ReiniciarProgreso()
        {
            string[] claves =
            {
                // Capítulo 1
                ClaveIntroCap1, "EstadoRetirada", "EstadoEcoCambio", "EstadoCompromiso",
                "Checkpoint", "Cap1_Retirada_PoseGuia_v1",
                // Capítulo 2
                "Cap2_EstacionSeleccionada", "Cap2_CompletadoTotal", "Cap2_LenteObtenido",
                "Cap2_RecuerdoDolor", "Cap2_ReflexionEstacion4",
                "Cap2v2_Prologo_Visto", "Cap2v2_Creencia", "Cap2v2_CatastrofismoAlto",
                "Cap2v2_Sala1_Eleccion", "Cap2v2_Sala1_Confianza", "Cap2v2_Sala1_Completada",
                "Cap2v2_Sala2_Decision", "Cap2v2_Sala2_QueCambio", "Cap2v2_Sala2_Completada",
                "Cap2v2_Sala3_Barras", "Cap2v2_Sala3_Completada",
                "Cap2v2_Sala4_Idea", "Cap2v2_Sala4_Completada", "Cap2v2_MiFrase", "Cap2v2_Amenaza",
                // Capítulo 3
                "Cap3_IntroVista", "Cap3_Prediccion", "Cap3_Tramo1_Completado", "Cap3_Tramo2_Completado", "Cap3_Tramo3_Completado",
                "Cap3_Tramo4_Completado", "Cap3_Tramo4_Prediccion", "Cap3_PerillaDesbloqueada", "Cap3_DialObtenido",
                // Capítulo 4
                "Cap4_Creencia", "Cap4_Sala1_Completada"
            };
            foreach (string clave in claves) PlayerPrefs.DeleteKey(clave);

            for (int i = 1; i <= 4; i++)
            {
                PlayerPrefs.DeleteKey("Cap2_Estacion" + i + "_Completada");
                PlayerPrefs.DeleteKey("Estacion" + i + "_Completada");
            }
            for (int i = 1; i <= 9; i++) PlayerPrefs.DeleteKey($"Capitulo{i}_Completado");

            PlayerPrefs.Save();
        }
    }
}
