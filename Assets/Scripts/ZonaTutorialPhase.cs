using UnityEngine;

// Zona invisible de la práctica de Phase del Nivel 6: avisa a TutorialPhaseNivel6 cuando el jugador la toca.
[RequireComponent(typeof(Collider2D))]
public class ZonaTutorialPhase : MonoBehaviour
{
    // LlegadaAlInicio: la plataforma donde arranca el nivel de siempre. Ahí sale el diálogo de PATCH.
    public enum Tipo { FinTramoPared, FinTramoDisparos, FinTramoRecarga, LlegadaAlInicio }

    public Tipo tipo;
    public TutorialPhaseNivel6 tutorial;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (tutorial == null) return;
        if (otro.GetComponentInParent<PlayerPhysics>() == null) return;

        tutorial.AlLlegarAZona(tipo);
    }
}
