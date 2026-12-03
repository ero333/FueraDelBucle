using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LogroPorColision : MonoBehaviour
{
    [Header("Configuracion del logro")]

    [SerializeField] private GameObject logroUI;

    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Tiempos")]

    [SerializeField] private float tiempoTotal = 7f;

    [SerializeField] private float duracionFundido = 0.5f;

    private bool logroActivado = false;

    private void Awake()
    {
        if (logroUI != null)
        {
            if (canvasGroup == null)
                canvasGroup = logroUI.GetComponent<CanvasGroup>();

            logroUI.SetActive(false);

            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Comprobar que sea el jugador
        PlayerPhysics jugador = collision.GetComponentInParent<PlayerPhysics>();

        if (jugador == null || !jugador.CompareTag("Player"))
            return;

        // Evitar que el logro se active varias veces
        if (logroActivado)
            return;

        logroActivado = true;

        StartCoroutine(MostrarLogro());

        // Enviar evento a Analytics
        int nivelActual = SceneManager.GetActiveScene().buildIndex;

        CustomEvent MandaLogro = new CustomEvent("nuevoLogro")
    {
        { "level", nivelActual - 3 }
    };

        print("EventoNuevoLogro parametro level: " + (nivelActual - 3));

        AnalyticsService.Instance.RecordEvent(MandaLogro);
    }
    private IEnumerator MostrarLogro()
    {
        if (logroUI == null || canvasGroup == null)
        {
            Debug.LogWarning("Falta asignar el objeto del logro o CanvasGroup.");
            yield break;
        }

        logroUI.SetActive(true);

        canvasGroup.alpha = 0f;

        float fundido = Mathf.Max(0f, duracionFundido);
        fundido = Mathf.Min(fundido, tiempoTotal / 2f);

        // FUNDIDO DE ENTRADA
        float tiempo = 0f;

        while (tiempo < fundido)
        {
            tiempo += Time.unscaledDeltaTime;

            canvasGroup.alpha = Mathf.Clamp01(tiempo / fundido);

            yield return null;
        }

        canvasGroup.alpha = 1f;

        // TIEMPO VISIBLE
        float tiempoVisible = tiempoTotal - (fundido * 2f);

        yield return new WaitForSecondsRealtime(tiempoVisible);

        // FUNDIDO DE SALIDA
        tiempo = 0f;

        while (tiempo < fundido)
        {
            tiempo += Time.unscaledDeltaTime;

            canvasGroup.alpha = 1f - Mathf.Clamp01(tiempo / fundido);

            yield return null;
        }

        canvasGroup.alpha = 0f;

        logroUI.SetActive(false);
    }
}

