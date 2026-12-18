using UnityEditor;

/// <summary>
/// Menú «Prueba Cap 4»: elige desde dónde empieza el capítulo 4 al darle Play. Queda marcado con un chulito y solo
/// funciona en el editor: el juego final siempre empieza desde el principio.
/// </summary>
public static class PruebaCap4
{
    const string M = "Prueba Cap 4/";
    const string Normal = M + "Todo desde el principio", S1 = M + "Sala 1", S2 = M + "Sala 2", S3 = M + "Sala 3 (llegada a las puertas)";
    const string P12 = M + "Sala 3 - de la puerta 1 a la 2", P23 = M + "Sala 3 - de la puerta 2 a la 3", P34 = M + "Sala 3 - de la puerta 3 a la 4", P4F = M + "Sala 3 - el final (se acaban las puertas)";

    static void Poner(int n) => EditorPrefs.SetInt(Cap4Llegada.ClavePrueba, n);
    static bool Marca(string menu, int n) { Menu.SetChecked(menu, EditorPrefs.GetInt(Cap4Llegada.ClavePrueba, 0) == n); return true; }

    [MenuItem(Normal, false, 0)] static void A() => Poner(0);
    [MenuItem(Normal, true)] static bool A2() => Marca(Normal, 0);
    [MenuItem(S1, false, 20)] static void B() => Poner(1);
    [MenuItem(S1, true)] static bool B2() => Marca(S1, 1);
    [MenuItem(S2, false, 21)] static void C() => Poner(2);
    [MenuItem(S2, true)] static bool C2() => Marca(S2, 2);
    [MenuItem(S3, false, 22)] static void D() => Poner(3);
    [MenuItem(S3, true)] static bool D2() => Marca(S3, 3);
    [MenuItem(P12, false, 40)] static void E() => Poner(11);
    [MenuItem(P12, true)] static bool E2() => Marca(P12, 11);
    [MenuItem(P23, false, 41)] static void F() => Poner(12);
    [MenuItem(P23, true)] static bool F2() => Marca(P23, 12);
    [MenuItem(P34, false, 42)] static void G() => Poner(13);
    [MenuItem(P34, true)] static bool G2() => Marca(P34, 13);
    [MenuItem(P4F, false, 43)] static void H() => Poner(14);
    [MenuItem(P4F, true)] static bool H2() => Marca(P4F, 14);
}
