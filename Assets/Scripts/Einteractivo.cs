using System.Collections;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Einteractivo : MonoBehaviour
{
    [Header("Icono de interacción")]
    public GameObject objectToToggle;

    [Header("Dialogo de Log")]
    public GameObject dialogoLog;
    public float duracionDialogo = 6f;
    [Header("ControlOpciones de interacción")]
    public bool recuperarVida = true;

    private bool jugadorCerca = false;
    private Coroutine rutinaDialogo;
    private VidaJugador vidaJugador;

    private void Start()
    {
        // Buscar automaticamente el dialogo
        if (dialogoLog == null && transform.parent != null)
        {
            Transform encontrado = transform.parent.Find("Canvas/DialogoLog");

            if (encontrado != null)
                dialogoLog = encontrado.gameObject;
        }

        if (objectToToggle != null)
            objectToToggle.SetActive(false);

        if (dialogoLog != null)
        {
            dialogoLog.SetActive(false);
        }
        else
        {
            Debug.LogWarning("No se encontro DialogoLog en " + gameObject.name);
        }
    }

    private void Update()
    {
        if (jugadorCerca && Input.GetKeyDown(KeyCode.E))
        {
            if (recuperarVida && vidaJugador != null)
            {
                vidaJugador.RecuperarVidaCompleta();

                int nivelActual = SceneManager.GetActiveScene().buildIndex;
                CustomEvent MandaVida = new CustomEvent("helpLog")
            {
                { "level", nivelActual -3 }
                 
            };print("EventoHelpLog parametro level" + (nivelActual -3) ); AnalyticsService.Instance.RecordEvent(MandaVida);

            }


            if (dialogoLog == null)
                return;

            if (rutinaDialogo != null)
                StopCoroutine(rutinaDialogo);

            rutinaDialogo = StartCoroutine(MostrarDialogo());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;

            vidaJugador = collision.GetComponent<VidaJugador>();

            if (objectToToggle != null)
                objectToToggle.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
            vidaJugador = null;

            if (objectToToggle != null)
                objectToToggle.SetActive(false);
        }
    }

    private IEnumerator MostrarDialogo()
    {
        dialogoLog.SetActive(true);

        yield return new WaitForSeconds(duracionDialogo);

        dialogoLog.SetActive(false);
        rutinaDialogo = null;
    }
}