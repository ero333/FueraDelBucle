using UnityEngine;

public class ZonaCamara : MonoBehaviour
{
    [Header("Valores de la camara mientras el jugador esta en la zona")]
    [Tooltip("Orthographic size. El valor normal del juego es 5.")]
    public float tamano = 7f;

    [Tooltip("Desplazamiento de la camara respecto del jugador. El valor normal es (0, 1).")]
    public Vector2 desplazamiento = new Vector2(0f, -1f);

    [Header("Transicion")]
    [Tooltip("Que tan rapido pasa de los valores normales a los de la zona y vuelve.")]
    public float velocidad = 3f;

    private Camera componenteCamara;
    private CamaraSeguir seguimiento;

    private float tamanoNormal;
    private Vector2 desplazamientoNormal;

    private float tamanoDestino;
    private Vector2 desplazamientoDestino;

    private bool listo;

    private void Start()
    {
        componenteCamara = Camera.main;

        if (componenteCamara == null) return;

        seguimiento = componenteCamara.GetComponent<CamaraSeguir>();

        if (seguimiento == null) return;

        tamanoNormal = componenteCamara.orthographicSize;
        desplazamientoNormal = seguimiento.desplazamiento;

        tamanoDestino = tamanoNormal;
        desplazamientoDestino = desplazamientoNormal;

        listo = true;
    }

    private void Update()
    {
        if (!listo) return;

        float paso = Time.deltaTime * velocidad;

        componenteCamara.orthographicSize = Mathf.Lerp(componenteCamara.orthographicSize, tamanoDestino, paso);
        seguimiento.desplazamiento = Vector2.Lerp(seguimiento.desplazamiento, desplazamientoDestino, paso);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!listo) return;
        if (!otro.CompareTag("Player")) return;

        tamanoDestino = tamano;
        desplazamientoDestino = desplazamiento;
    }

    private void OnTriggerExit2D(Collider2D otro)
    {
        if (!listo) return;
        if (!otro.CompareTag("Player")) return;

        tamanoDestino = tamanoNormal;
        desplazamientoDestino = desplazamientoNormal;
    }

    private void OnDisable()
    {
        if (!listo) return;

        componenteCamara.orthographicSize = tamanoNormal;
        seguimiento.desplazamiento = desplazamientoNormal;
    }

    private void OnDrawGizmos()
    {
        BoxCollider2D caja = GetComponent<BoxCollider2D>();

        if (caja == null) return;

        Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.35f);
        Gizmos.DrawCube(transform.TransformPoint(caja.offset), caja.size * transform.lossyScale);
    }
}
