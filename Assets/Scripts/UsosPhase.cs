using UnityEngine;

// Cuenta cuántas veces el jugador usó Phase en todo el juego. PhaseUI lo usa para que el ícono
// titile cuando Phase está cargado solo durante los primeros usos.
// - En la build se guarda en PlayerPrefs: sobrevive a cerrar y abrir el juego.
// - En el Editor vive solo en memoria y arranca en 0 en cada Play (igual que ProgresoNiveles),
//   así se puede probar el titileo sin borrar nada.
public static class UsosPhase
{
    private const string Clave = "UsosPhase";

#if UNITY_EDITOR
    private static int usosEnMemoria;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarAlEntrarEnPlay()
    {
        usosEnMemoria = 0;
    }
#endif

    public static int Cantidad
    {
        get
        {
#if UNITY_EDITOR
            return usosEnMemoria;
#else
            return PlayerPrefs.GetInt(Clave, 0);
#endif
        }
    }

    public static void Contar()
    {
#if UNITY_EDITOR
        usosEnMemoria++;
#else
        PlayerPrefs.SetInt(Clave, PlayerPrefs.GetInt(Clave, 0) + 1);
        PlayerPrefs.Save();
#endif
    }
}
