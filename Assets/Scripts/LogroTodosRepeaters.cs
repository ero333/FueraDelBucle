using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LogroTodosRepeaters : MonoBehaviour
{
    [Header("Cantidad total de Repeaters del nivel")]
    [SerializeField] private int totalRepeaters = 48;

    [Header("Interfaz del logro")]
    [SerializeField] private GameObject logroUI;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animación")]
    [SerializeField] private float tiempoTotal = 7f;
    [SerializeField] private float duracionFundido = 0.5f;

    private bool logroActivado = false; 
    private string nombreNivel;

    private void Awake()

    {
        nombreNivel = gameObject.scene.name;

        if (canvasGroup == null && logroUI != null)
            canvasGroup = logroUI.GetComponent<CanvasGroup>();

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        else
        {
            Debug.LogWarning("No se encontró el CanvasGroup del logro.");
        }
    }

    private void OnEnable()
    {
        RepeaterAchievementTracker.OnContadorActualizado
            += ComprobarLogro;
    }

    private void OnDisable()
    {
        RepeaterAchievementTracker.OnContadorActualizado
            -= ComprobarLogro;
    }

    private void Start()
    {
        ComprobarLogro();
    }

    private void ComprobarLogro()
    {
        if (logroActivado)
            return;

        if (logroUI == null || canvasGroup == null)
            return;

        if (RepeaterAchievementTracker.IntentarDesbloquearLogro(
            nombreNivel, totalRepeaters))
        {
            logroActivado = true;

            Debug.Log("Logro individual activado en " + nombreNivel);

            StartCoroutine(MostrarLogro());

            // Enviar evento a Analytics
            int nivelActual = SceneManager.GetActiveScene().buildIndex;

            CustomEvent MandaLogro = new CustomEvent("logroRepeater")
        {
            { "level", nivelActual - 3 }
        };

            print("EventoLogroRepeater parametro level: " + (nivelActual - 3));

            AnalyticsService.Instance.RecordEvent(MandaLogro);
        }
    }

    private IEnumerator MostrarLogro()
    {
        canvasGroup.alpha = 0f;

        float fundido = Mathf.Max(0f, duracionFundido);
        fundido = Mathf.Min(fundido, tiempoTotal / 2f);

        float tiempo = 0f;

        // Fundido de entrada.
        while (tiempo < fundido)
        {
            tiempo += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(tiempo / fundido);
            yield return null;
        }

        canvasGroup.alpha = 1f;

        // Tiempo visible.
        float tiempoVisible = tiempoTotal - (fundido * 2f);

        yield return new WaitForSecondsRealtime(tiempoVisible);

        // Fundido de salida.
        tiempo = 0f;

        while (tiempo < fundido)
        {
            tiempo += Time.unscaledDeltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(tiempo / fundido);
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}
