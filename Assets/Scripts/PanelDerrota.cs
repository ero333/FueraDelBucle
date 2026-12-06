using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PanelDerrota : MonoBehaviour
{
    [Header("Panel")]
    [Tooltip("Arrastra aquí el panel de derrota desde la jerarquía.")]
    public GameObject panelDerrota;

    [Tooltip("Boton de reintentar. Se conecta solo al iniciar.")]
    public Button botonReintentar;

    [Header("Resultados")]
    [Tooltip("Texto donde se muestra el tiempo que sobreviviste.")]
    public Text textoTiempo;

    [Tooltip("Texto donde se muestran las estrellas obtenidas.")]
    public Text textoEstrellas;

    [Tooltip("Estrellas obtenidas al perder.")]
    public int cantidadEstrellas = 0;

    [Header("Jugador")]
    [Tooltip("Arrastra aquí el jugador para leer sus vidas.")]
    public VidaJugador vidaJugador;

    [Tooltip("Si se deja vacío, se busca por el tag Player al iniciar.")]
    public string tagJugador = "Player";

    [Header("Diálogos del Nivel (Opcionales)")]
    [Tooltip("Diálogo principal de burla al perder (dejar vacío si el nivel no tiene).")]
    public DialogoLog dialogoPrincipal;

    [Tooltip("Diálogo secundario si cumple cierta condición (dejar vacío si no se usa).")]
    public DialogoLog dialogoAlternativo;

    [Header("Condición para Diálogo Alternativo")]
    public bool usarCondicionEstrellas = false;
    public int estrellasRequeridas = 1;

    [Header("Gameplay")]
    [Tooltip("Congela el juego mientras el panel está en pantalla.")]
    public bool pausarAlPerder = true;

    [Header("Consejo de Phase")]
    [Tooltip("Cartel «Con P los disparos te atraviesan». Se muestra si te mató un enemigo (no el vacío) y en este intento no esquivaste nada con Phase.")]
    public GameObject consejoPhase;
    public int primerNivelConConsejo = 7;
    public int ultimoNivelConConsejo = 10;

    // Esquives con Phase en este intento. Se cuentan acá (y no con Eventos.PhaseAvoid) porque este
    // panel nace con cada carga del nivel, así que el número es siempre el del intento actual.
    private int esquivesConPhase;

    // Casillas que se arman por código en el panel (ver OpcionesReinicio).
    private Toggle casillaReinicioDirecto;
    private Toggle casillaRepetirPractica;

    private bool activado;
    private bool esperando;
    private Coroutine rutinaEsperando;
    private DialogoLog dialogoEnUso;

    private void Start()
    {
        if (panelDerrota != null)
        {
            panelDerrota.SetActive(false);
        }
        else
        {
            Debug.LogWarning("No se ha asignado el panel de derrota en el Inspector de PanelDerrota.");
        }

        if (botonReintentar != null)
        {
            botonReintentar.onClick.AddListener(Reintentar);
        }

        if (consejoPhase != null) consejoPhase.SetActive(false);

        CrearCasillas();

        if (vidaJugador == null)
        {
            GameObject j = GameObject.FindGameObjectWithTag(tagJugador);
            if (j != null) vidaJugador = j.GetComponent<VidaJugador>();
        }
    }

    /// <summary>
    /// Llamado desde VidaJugador cuando finaliza la animación de muerte
    /// </summary>
    public void IniciarSecuenciaDerrota()
    {
        if (activado || esperando) return;

        // Reinicio directo: el nivel vuelve a empezar sin diálogo ni pantalla de derrota.
        if (OpcionesReinicio.ReinicioDirecto)
        {
            activado = true;
            Reintentar();
            return;
        }

        esperando = true;
        rutinaEsperando = StartCoroutine(EsperarYMostrarDerrota());
    }

    private IEnumerator EsperarYMostrarDerrota()
    {
        // 1. Determina si en este nivel hay un diálogo configurado
        ElegirDialogo();

        // 2. Si HAY diálogo en el nivel, lo ejecuta y espera a que termine
        if (dialogoEnUso != null)
        {
            bool dialogoTerminado = false;
            System.Action alTerminar = () => dialogoTerminado = true;

            dialogoEnUso.AlTerminarDialogo += alTerminar;
            dialogoEnUso.Interactuar();

            yield return new WaitUntil(() => dialogoTerminado);

            dialogoEnUso.AlTerminarDialogo -= alTerminar;
        }

        // 3. Si NO hay diálogo (o ya terminó), muestra la UI de derrota
        esperando = false;
        MostrarDerrota();
    }

    private void ElegirDialogo()
    {
        if (usarCondicionEstrellas && cantidadEstrellas >= estrellasRequeridas && dialogoAlternativo != null)
        {
            dialogoEnUso = dialogoAlternativo;
        }
        else
        {
            dialogoEnUso = dialogoPrincipal;
        }
    }

    public void SaltarDialogoYMostrarDerrota()
    {
        if (rutinaEsperando != null)
        {
            StopCoroutine(rutinaEsperando);
            rutinaEsperando = null;
        }

        if (dialogoEnUso != null)
        {
            dialogoEnUso.TerminarDialog();
        }

        esperando = false;
        MostrarDerrota();
    }

    public void MostrarDerrota()
    {
        if (activado) return;

        activado = true;

        MostrarResultados();
        MostrarConsejoPhase();

        if (panelDerrota != null)
        {
            panelDerrota.SetActive(true);

            // La caja de dialogo esta despues en la jerarquia y le tapaba los botones.
            panelDerrota.transform.SetAsLastSibling();

            AcomodarCasillas();
        }

        if (botonReintentar != null)
            NavegacionMenus.Seleccionar(botonReintentar);
        else
            NavegacionMenus.SeleccionarDentroDe(panelDerrota);

        if (pausarAlPerder)
        {
            Time.timeScale = 0f;
        }
    }

    public void Reintentar()
    {
        // Solo vale para este reintento: TutorialPhaseNivel6 la lee al cargar y la destilda.
        OpcionesReinicio.RepetirPracticaPhase = casillaRepetirPractica != null && casillaRepetirPractica.isOn;

        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IrAEscena(string nombreEscena)
    {
        OpcionesReinicio.RepetirPracticaPhase = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscena);
    }

    public bool YaSeActivo()
    {
        return activado;
    }

    // Arma, arriba del botón Reintentar, la casilla de reinicio directo y, si el nivel tiene la
    // práctica de PHASE (Nivel 6), la de repetir la práctica.
    private void CrearCasillas()
    {
        if (panelDerrota == null) return;

        bool hayPractica = FindAnyObjectByType<TutorialPhaseNivel6>(FindObjectsInactive.Include) != null;

        Vector2 centro = new Vector2(0f, -64f);
        if (botonReintentar != null)
        {
            RectTransform rtBoton = botonReintentar.GetComponent<RectTransform>();
            centro = new Vector2(0f, rtBoton.anchoredPosition.y + rtBoton.sizeDelta.y * 0.5f + 15f);
        }

        TMPro.TMP_FontAsset fuente = OpcionesReinicio.FuenteDe(panelDerrota.transform);
        float tamano = hayPractica ? 9f : 11f;
        const float separacion = 16f;

        // Ancho 0: cada casilla toma el ancho de su texto; después se centran juntas en el panel.
        casillaReinicioDirecto = OpcionesReinicio.CrearCasilla(panelDerrota.transform, "CasillaReinicioDirecto",
            OpcionesReinicio.TextoReinicioDirecto, centro, OpcionesReinicio.ReinicioDirecto, fuente, tamano, 0f);
        casillaReinicioDirecto.onValueChanged.AddListener(valor => OpcionesReinicio.ReinicioDirecto = valor);

        if (hayPractica)
        {
            casillaRepetirPractica = OpcionesReinicio.CrearCasilla(panelDerrota.transform, "CasillaRepetirPractica",
                OpcionesReinicio.TextoRepetirPractica, centro, false, fuente, tamano, 0f);
        }

        yCasillas = centro.y;
        separacionCasillas = separacion;
    }

    private float yCasillas;
    private float separacionCasillas;

    // Se llama con el panel ya prendido: mide los textos y centra las casillas juntas en el panel.
    private void AcomodarCasillas()
    {
        if (casillaReinicioDirecto == null) return;

        // Por si se cambió desde el menú de pausa en este mismo intento.
        casillaReinicioDirecto.SetIsOnWithoutNotify(OpcionesReinicio.ReinicioDirecto);

        RectTransform a = (RectTransform)casillaReinicioDirecto.transform;
        float anchoA = OpcionesReinicio.AjustarAlTexto(casillaReinicioDirecto);

        if (casillaRepetirPractica == null)
        {
            a.anchoredPosition = new Vector2(0f, yCasillas);
            return;
        }

        RectTransform b = (RectTransform)casillaRepetirPractica.transform;
        float anchoB = OpcionesReinicio.AjustarAlTexto(casillaRepetirPractica);
        float total = anchoA + separacionCasillas + anchoB;

        a.anchoredPosition = new Vector2(-total * 0.5f + anchoA * 0.5f, yCasillas);
        b.anchoredPosition = new Vector2(total * 0.5f - anchoB * 0.5f, yCasillas);
    }

    private void MostrarResultados()
    {
        if (textoTiempo != null)
        {
            float total = Time.timeSinceLevelLoad;
            int minutos = Mathf.FloorToInt(total / 60f);
            int segundos = Mathf.FloorToInt(total % 60f);

            textoTiempo.text = string.Format("Tiempo: {0:00}:{1:00}", minutos, segundos);
        }

        if (textoEstrellas != null)
        {
            textoEstrellas.text = "Estrellas restantes: " + cantidadEstrellas;
        }
    }

    private void OnEnable()
    {
        Eventos.PhaseEvito += ContarEsquiveConPhase;
    }

    private void OnDisable()
    {
        Eventos.PhaseEvito -= ContarEsquiveConPhase;
    }

    private void ContarEsquiveConPhase(Object fuente)
    {
        esquivesConPhase++;
    }

    private void MostrarConsejoPhase()
    {
        if (consejoPhase == null) return;

        int nivel = Eventos.NivelActual();
        string killer = vidaJugador != null ? vidaJugador.QuienMeMato : null;
        bool loMatoUnEnemigo = !string.IsNullOrEmpty(killer)
            && !string.Equals(killer, Eventos.KillerVacio, System.StringComparison.OrdinalIgnoreCase);

        bool mostrar = nivel >= primerNivelConConsejo && nivel <= ultimoNivelConConsejo
            && loMatoUnEnemigo && esquivesConPhase == 0;

        consejoPhase.SetActive(mostrar);
        Debug.Log($"Consejo de Phase en la derrota: {(mostrar ? "se muestra" : "no se muestra")} | nivel={nivel} | killer={killer} | esquives con Phase en este intento={esquivesConPhase}");
    }

    private void OnDestroy()
    {
        if (pausarAlPerder && activado)
        {
            Time.timeScale = 1f;
        }
    }
}