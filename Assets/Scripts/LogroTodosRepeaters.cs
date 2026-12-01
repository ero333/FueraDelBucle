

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
        if (logroUI != null)
        {
            if (canvasGroup == null)
                canvasGroup = logroUI.GetComponent<CanvasGroup>();

            logroUI.SetActive(false);

            if (canvasGroup != null)
                canvasGroup.alpha = 0f;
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

        // Intentar desbloquearlo solamente una vez.
        if (RepeaterAchievementTracker.IntentarDesbloquearLogro(
            totalRepeaters))
        {
            logroActivado = true;

            StartCoroutine(MostrarLogro());
        }
    }

    private IEnumerator MostrarLogro()
    {
        logroUI.SetActive(true);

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

        logroUI.SetActive(false);

        Debug.Log("Animación del logro finalizada.");
    }
}
