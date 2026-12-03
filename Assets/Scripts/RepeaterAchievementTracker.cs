using UnityEngine;
using System;
using System.Collections.Generic;


public static class RepeaterAchievementTracker
{
    // Cantidad de Repeaters eliminados en cada nivel.
    private static Dictionary<string, int> repeatersPorNivel =
        new Dictionary<string, int>();

    // Logros individuales conseguidos durante la partida.
    private static HashSet<string> logrosIndividuales =
        new HashSet<string>();

    // Indica si se consiguió el logro final.
    public static bool LogroFinalMostrado { get; private set; }

    // Evento para actualizar los sistemas que escuchan el progreso.
    public static event Action OnContadorActualizado;


    // Se ejecuta al comenzar una nueva sesión del juego.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarContador()
    {
        repeatersPorNivel.Clear();
        logrosIndividuales.Clear();

        LogroFinalMostrado = false;

        OnContadorActualizado = null;
    }


    // Se llama cuando el jugador muere.
    // IMPORTANTE: solamente reinicia los contadores.
    // Los logros conseguidos NO se borran.
    public static void ReiniciarProgreso()
    {
        repeatersPorNivel.Clear();

        Debug.Log(
            "CONTADORES DE REPEATERS REINICIADOS. " +
            "LOS LOGROS CONSEGUIDOS SE CONSERVAN."
        );

        OnContadorActualizado?.Invoke();
    }


    // Registrar la eliminación de un Repeater.
    public static void RegistrarMuerte(string nombreNivel)
    {
        if (!repeatersPorNivel.ContainsKey(nombreNivel))
            repeatersPorNivel[nombreNivel] = 0;

        repeatersPorNivel[nombreNivel]++;

        Debug.Log(
            "REPEATERS ELIMINADOS EN " + nombreNivel +
            ": " + repeatersPorNivel[nombreNivel]
        );

        OnContadorActualizado?.Invoke();
    }


    // Consultar cuántos Repeaters se eliminaron en un nivel.
    public static int ObtenerEliminados(string nombreNivel)
    {
        if (repeatersPorNivel.TryGetValue(
            nombreNivel, out int cantidad))
        {
            return cantidad;
        }

        return 0;
    }


    // Comprobar si se consiguió el logro individual de un nivel.
    public static bool IntentarDesbloquearLogro(
        string nombreNivel, int totalRepeaters)
    {
        if (logrosIndividuales.Contains(nombreNivel))
            return false;

        if (totalRepeaters <= 0)
            return false;

        if (ObtenerEliminados(nombreNivel) < totalRepeaters)
            return false;

        logrosIndividuales.Add(nombreNivel);

        Debug.Log(
            "¡LOGRO INDIVIDUAL CONSEGUIDO EN " +
            nombreNivel + "!"
        );

        return true;
    }


    // Consultar si el jugador ya consiguió el logro individual.
    public static bool TieneLogroIndividual(string nombreNivel)
    {
        return logrosIndividuales.Contains(nombreNivel);
    }


    // Comprobar el logro final de los diez niveles.
    public static bool IntentarDesbloquearLogroFinal(
        string[] nombresNiveles,
        int[] cantidadesRequeridas)
    {
        if (LogroFinalMostrado)
            return false;

        if (nombresNiveles == null ||
            cantidadesRequeridas == null ||
            nombresNiveles.Length != cantidadesRequeridas.Length)
            return false;

        for (int i = 0; i < nombresNiveles.Length; i++)
        {
            if (cantidadesRequeridas[i] <= 0)
                return false;

            // Comprobar que eliminó todos los Repeaters del nivel.
            if (ObtenerEliminados(nombresNiveles[i]) <
                cantidadesRequeridas[i])
                return false;
        }

        LogroFinalMostrado = true;

        Debug.Log(
            "¡LOGRO FINAL CONSEGUIDO: EXTERMINADOR TOTAL!"
        );

        return true;
    }
}

