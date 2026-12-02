
using UnityEngine;
using System.Collections;

public class LogroTodosRepeaters : MonoBehaviour
{
    [Header("Cantidad total de Repeaters 1.0")]

    [SerializeField] private int totalRepeaters = 48;

    [Header("Interfaz del logro")]

    [SerializeField] private GameObject logroUI;

    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animacion")]

    [SerializeField] private float tiempoTotal = 7f;

    [SerializeField] private float duracionFundido = 0.5f;

    private bool logroActivado = false;

    private void Awake()
    {
        if (canvasGroup == null && logroUI != null)
            canvasGroup = logroUI.GetComponent<CanvasGroup>();

        if (canvasGroup != null)
        {
            // Ocultar visualmente sin desactivar el GameObject.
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
        // Comprobar si el jugador ya eliminó todos
        // antes de llegar a esta escena.
        ComprobarLogro();
    }

    private void ComprobarLogro()
    {
        if (logroActivado)
            return;

        if (logroUI == null || canvasGroup == null)
        {
            Debug.LogWarning(
                "Falta asignar el PNG o Canvas Group del logro."
            );
            return;
        }

        if (RepeaterAchievementTracker.IntentarDesbloquearLogro(
            totalRepeaters))
        {
            logroActivado = true;

            Debug.Log("Activando interfaz del logro.");

            StartCoroutine(MostrarLogro());
        }
    }

    private IEnumerator MostrarLogro()
    {
        canvasGroup.alpha = 0f;

        float fundido = Mathf.Max(0f, duracionFundido);

        fundido = Mathf.Min(fundido, tiempoTotal / 2f);

        // FUNDIDO DE ENTRADA
        float tiempo = 0f;

        while (tiempo < fundido)
        {
            tiempo += Time.unscaledDeltaTime;

            canvasGroup.alpha =
                Mathf.Clamp01(tiempo / fundido);

            yield return null;
        }

        canvasGroup.alpha = 1f;

        // PERMANENCIA EN PANTALLA
        float tiempoVisible = tiempoTotal - (fundido * 2f);

        yield return new WaitForSecondsRealtime(tiempoVisible);

        // FUNDIDO DE SALIDA
        tiempo = 0f;

        while (tiempo < fundido)
        {
            tiempo += Time.unscaledDeltaTime;

            canvasGroup.alpha =
                1f - Mathf.Clamp01(tiempo / fundido);

            yield return null;
        }

        canvasGroup.alpha = 0f;

        Debug.Log("Animación del logro finalizada.");
    }
}