using System.Collections;
using UnityEngine;

// Hace disparar a un Repeater de la práctica de Phase del Nivel 6.
// Va en el mismo objeto que el Repeater, con su DisparoEnemigo apagado: así estos Repeaters no se anotan
// para pushRpt / killRpt. Usa el mismo proyectil, el mismo punto de disparo y la misma luz roja que
// DisparoEnemigo, y además puede disparar en ráfagas (el tramo de recarga tira dos seguidos).
public class RepeaterTutorialPhase : MonoBehaviour
{
    [Tooltip("El DisparoEnemigo del Repeater (apagado). De ahí se toman el proyectil y el punto de disparo.")]
    public DisparoEnemigo repeater;
    public float distanciaLinea = 12f;
    public LayerMask capaJugador = 1 << 6;

    [Header("Ráfagas")]
    public int disparosPorRafaga = 1;
    [Tooltip("Segundos entre los disparos de una misma ráfaga.")]
    public float separacionRafaga = 1.2f;
    [Tooltip("Segundos entre una ráfaga y la siguiente, contados desde el primer disparo.")]
    public float tiempoEntreRafagas = 6f;

    [Tooltip("Apagado no dispara. La práctica lo apaga cuando termina el tramo.")]
    public bool activo = true;

    [Tooltip("Dispara con ritmo fijo mientras el jugador esté adelante y a menos de distanciaLinea, aunque no esté justo en la línea del disparo (si salta o se agacha no se corta el ritmo). Desde lejos no dispara.")]
    public bool dispararSinVerAlJugador = false;
    [Tooltip("Con dispararSinVerAlJugador: cuánto puede estar el jugador por arriba o por abajo del disparo.")]
    public float alturaZona = 3f;

    [Tooltip("Con dispararSinVerAlJugador: segundos entre el primer disparo de una ráfaga y el de la siguiente (reemplaza a tiempoEntreRafagas). Si el jugador mantiene PHASE apretada hasta que se corta, no llega a recargarse para la ráfaga siguiente: eso es lo que enseña el tramo de recarga.")]
    public float tiempoEntreRafagasEnZona = 3.5f;

    private Transform jugador;

    // proyectil, número de ráfaga (desde 1), índice dentro de la ráfaga (desde 0)
    public event System.Action<Proyectil, int, int> AlDisparar;

    private const float DuracionDestello = 0.15f;

    private float carga;
    private bool disparandoRafaga;
    private int rafagas;
    private float tiempoDeDestello;
    private LuzRoja luzAviso;

    private void Start()
    {
        if (repeater == null) repeater = GetComponent<DisparoEnemigo>();
        luzAviso = GetComponentInChildren<LuzRoja>(true);
        carga = tiempoEntreRafagas; // listo para disparar apenas vea al jugador
    }

    private void Update()
    {
        if (tiempoDeDestello > 0f) tiempoDeDestello -= Time.deltaTime;
        PrenderAviso(tiempoDeDestello > 0f);

        if (!activo || repeater == null || repeater.controladorDisparo == null) return;
        if (Time.timeScale == 0f) return;

        bool jugadorEnRango = dispararSinVerAlJugador ? JugadorEnZona() : VeAlJugador();

        float espera = dispararSinVerAlJugador ? tiempoEntreRafagasEnZona : tiempoEntreRafagas;

        // Igual que DisparoEnemigo: la carga sigue subiendo (más rápido) aunque el jugador salga de la línea.
        carga = Mathf.Min(espera, carga + Time.deltaTime * (jugadorEnRango ? 1f : 4f));

        // La carga sigue corriendo durante la ráfaga: el tiempo entre ráfagas se cuenta desde el primer disparo.
        if (jugadorEnRango && carga >= espera && !disparandoRafaga)
        {
            carga = 0f;
            StartCoroutine(Rafaga());
        }
    }

    // El jugador está adelante del Repeater, a menos de distanciaLinea y cerca de la altura del disparo.
    private bool JugadorEnZona()
    {
        if (jugador == null)
        {
            PlayerPhysics p = FindAnyObjectByType<PlayerPhysics>();
            if (p == null) return false;
            jugador = p.transform;
        }

        Vector3 origen = repeater.controladorDisparo.position;
        float adelante = (jugador.position.x - origen.x) * Mathf.Sign(transform.right.x);
        float altura = Mathf.Abs(jugador.position.y - origen.y);

        return adelante > 0f && adelante <= distanciaLinea && altura <= alturaZona;
    }

    private bool VeAlJugador()
    {
        bool original = Physics2D.queriesStartInColliders;
        Physics2D.queriesStartInColliders = false;

        RaycastHit2D hit = Physics2D.Raycast(repeater.controladorDisparo.position, transform.right, distanciaLinea, capaJugador);

        Physics2D.queriesStartInColliders = original;
        return hit.collider != null;
    }

    // Lo prende la práctica al empezar su tramo: dispara apenas el jugador entra en su zona y después sigue con su ritmo.
    public void Empezar()
    {
        activo = true;
        dispararSinVerAlJugador = true;
        carga = tiempoEntreRafagasEnZona;
    }

    private IEnumerator Rafaga()
    {
        disparandoRafaga = true;
        rafagas++;

        for (int i = 0; i < disparosPorRafaga; i++)
        {
            if (i > 0) yield return new WaitForSeconds(separacionRafaga);
            if (!activo) break;

            Disparar(rafagas, i);
        }

        disparandoRafaga = false;
    }

    private void Disparar(int rafaga, int indice)
    {
        if (repeater.proyectil == null) return;

        Transform punto = repeater.controladorDisparo;
        GameObject copia = Instantiate(repeater.proyectil, punto.position, punto.rotation);
        copia.SetActive(true);
        tiempoDeDestello = DuracionDestello;

        Proyectil proyectil = copia.GetComponent<Proyectil>();
        if (proyectil != null) AlDisparar?.Invoke(proyectil, rafaga, indice);
    }

    private void PrenderAviso(bool encendida)
    {
        if (luzAviso == null || luzAviso.luzRoja == null) return;

        if (luzAviso.luzRoja.activeSelf != encendida)
            luzAviso.luzRoja.SetActive(encendida);
    }

    private void OnDrawGizmos()
    {
        if (repeater == null || repeater.controladorDisparo == null) return;

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(repeater.controladorDisparo.position, repeater.controladorDisparo.position + transform.right * distanciaLinea);
    }
}
