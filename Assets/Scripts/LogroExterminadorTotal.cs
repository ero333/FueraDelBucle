using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class LogroExterminadorTotal : MonoBehaviour
{
    [System.Serializable]
    public class NivelRequerido
    {
        public string nombreEscena;

        public int totalRepeaters;

        public bool requiereLogroIndividual = true;
    }

    [Header("Niveles que deben completarse")]
    [SerializeField]
    private List<NivelRequerido> niveles =
        new List<NivelRequerido>();

    [Header("Interfaz del logro final")]
    [SerializeField] private GameObject logroUI;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animación")]
    [SerializeField] private float tiempoTotal = 7f;
    [SerializeField] private float duracionFundido = 0.5f;

    private bool logroActivado = false;


    private void Awake()
    {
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
            Debug.LogWarning(
                "No se encontró el CanvasGroup del logro final."
            );
        }
    }


    private void OnEnable()
    {
        RepeaterAchievementTracker.OnContadorActualizado
            += ComprobarLogroFinal;
    }


    private void OnDisable()
    {
        RepeaterAchievementTracker.OnContadorActualizado
            -= ComprobarLogroFinal;
    }


    private void Start()
    {
        ComprobarLogroFinal();
    }


    private void ComprobarLogroFinal()
    {
        if (logroActivado)
            return;

        if (logroUI == null || canvasGroup == null)
            return;

        // Comprobar los logros individuales requeridos.
        foreach (NivelRequerido nivel in niveles)
        {
            if (nivel.requiereLogroIndividual &&
                !RepeaterAchievementTracker.TieneLogroIndividual(
                    nivel.nombreEscena))
            {
                return;
            }
        }

        // Preparar los nombres y cantidades de los niveles.
        string[] nombres = new string[niveles.Count];
        int[] cantidades = new int[niveles.Count];

        for (int i = 0; i < niveles.Count; i++)
        {
            nombres[i] = niveles[i].nombreEscena;
            cantidades[i] = niveles[i].totalRepeaters;
        }

        // Comprobar que se eliminaron todos los Repeaters
        // de todos los niveles.
        if (RepeaterAchievementTracker.IntentarDesbloquearLogroFinal(
            nombres, cantidades))
        {
            logroActivado = true;

            Debug.Log(
                "¡EL JUGADOR EXTERMINÓ TODOS LOS REPEATERS DE TODOS LOS NIVELES!"
            );

            StartCoroutine(MostrarLogro());

            // Enviar evento a Analytics
            int nivelActual = SceneManager.GetActiveScene().buildIndex;

            CustomEvent MandaLogro = new CustomEvent("logroExterminio")
        {
            { "level", nivelActual - 3 }
        };

            print("EventoLogroExterminio parametro level: " + (nivelActual - 3));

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

            canvasGroup.alpha =
                Mathf.Clamp01(tiempo / fundido);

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

            canvasGroup.alpha =
                1f - Mathf.Clamp01(tiempo / fundido);

            yield return null;
        }

        canvasGroup.alpha = 0f;

        Debug.Log("Animación del logro final terminada.");
    }
}
