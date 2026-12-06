using UnityEngine;

// Etiqueta «NUEVO: PHASE» del nivel 6 en el mapa de niveles.
// Se ve hasta que el nivel se completa (ProgresoNiveles) y late suave para llamar la atención.
public class EtiquetaNuevoPhase : MonoBehaviour
{
    [Tooltip("Escena del nivel que estrena Phase. Cuando se completa, la etiqueta deja de mostrarse.")]
    public string nivel = "Nivel6";
    public float pulsosPorSegundo = 0.8f;
    public float escalaMaxima = 1.08f;

    private void Start()
    {
        if (ProgresoNiveles.EstaCompletado(nivel)) gameObject.SetActive(false);
    }

    private void Update()
    {
        float pulso = 0.5f - 0.5f * Mathf.Cos(Time.unscaledTime * pulsosPorSegundo * 2f * Mathf.PI);
        transform.localScale = Vector3.one * Mathf.Lerp(1f, escalaMaxima, pulso);
    }
}
