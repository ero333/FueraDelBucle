

using UnityEngine;
using System;

public static class RepeaterAchievementTracker
{
    // Total de Repeaters eliminados en todos los niveles.
    public static int RepeatersEliminados { get; private set; }

    // Indica si el logro ya fue mostrado durante esta partida.
    public static bool LogroYaMostrado { get; private set; }

    // Aviso para actualizar los sistemas que escuchan el contador.
    public static event Action OnContadorActualizado;

    // Reiniciar al iniciar una nueva partida del juego.
    // NO se reinicia al cambiar de escena.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarContador()
    {
        RepeatersEliminados = 0;
        LogroYaMostrado = false;
        OnContadorActualizado = null;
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
    // Devuelve true solamente la primera vez.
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


