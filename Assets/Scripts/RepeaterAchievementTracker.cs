
using UnityEngine;
using System;

public static class RepeaterAchievementTracker
{
    // Total de Repeaters eliminados.
    public static int RepeatersEliminados { get; private set; }

    // Indica si el logro ya fue mostrado.
    public static bool LogroYaMostrado { get; private set; }

    // Evento para actualizar los sistemas que escuchan el contador.
    public static event Action OnContadorActualizado;

    // Reiniciar al iniciar una nueva sesión del juego.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarContador()
    {
        RepeatersEliminados = 0;
        LogroYaMostrado = false;
        OnContadorActualizado = null;
    }

    // Reiniciar el progreso de los Repeaters.
    public static void ReiniciarProgreso()
    {
        RepeatersEliminados = 0;
        LogroYaMostrado = false;

        Debug.Log("PROGRESO DE REPEATERS REINICIADO: 0");

        OnContadorActualizado?.Invoke();
    }

    // Registrar una eliminación.
    public static void RegistrarMuerte()
    {
        RepeatersEliminados++;

        Debug.Log(
            "REPEATERS ELIMINADOS: " + RepeatersEliminados
        );

        OnContadorActualizado?.Invoke();
    }

    // Comprobar si corresponde desbloquear el logro.
    public static bool IntentarDesbloquearLogro(int totalRepeaters)
    {
        if (LogroYaMostrado)
            return false;

        if (totalRepeaters <= 0)
            return false;

        if (RepeatersEliminados < totalRepeaters)
            return false;

        LogroYaMostrado = true;

        Debug.Log("¡LOGRO DESBLOQUEADO: EXTERMINADOR DE REPEATERS!");

        return true;
    }
}

