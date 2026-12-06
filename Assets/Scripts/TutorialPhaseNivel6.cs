using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Práctica de Phase al principio del Nivel 6, antes del recorrido de siempre. Tres tramos:
//  1. Pared: una pared violeta corta el paso. Si el jugador se queda frente a ella sin usar Phase,
//     aparece el cartel grande con la P.
//  2. Disparos: un Repeater dispara por un pasillo sin lugar para saltar.
//  3. Recarga: un Repeater dispara de a dos. La tapa del pozo se rompe cuando el jugador esquiva
//     los dos disparos de una ráfaga (o después de varias ráfagas falladas, para que nadie se trabe).
//
// Nadie puede morir en la práctica: si un disparo está por pegarle y el jugador no está en Phase,
// el juego se detiene y aparece "Presioná P para esquivar"; la P activa Phase y el juego sigue.
// Si en ese momento Phase se está recargando, el cartel lo explica y el disparo desaparece sin hacer daño.
//
// Al terminar cada tramo se manda el evento PhaseTutorial. Al terminar la práctica aparece PATCH
// (estaba apagado) y phaseAvoid / dash / time del nivel arrancan de cero (Eventos.EmpezarNivelDespuesDelTutorial).
// El diálogo de siempre de PATCH sale recién cuando el jugador pisa la plataforma de inicio del nivel
// (zona "Llegada Al Inicio").
//
// La práctica se hace una sola vez: si ya se completó, al cargar el nivel se apaga entera y el jugador
// arranca en el lugar de siempre, con PATCH visible como antes. En la build eso se guarda en PlayerPrefs;
// en el Editor se recuerda solo mientras dura el Play (igual que ProgresoNiveles).
public class TutorialPhaseNivel6 : MonoBehaviour
{
    private const string Clave = "PracticaPhaseNivel6Completa";

    private enum Modo { Ninguno, Esquivar, Recarga, AvisoPared }

    [Header("Jugador y cámara")]
    [SerializeField] private PlayerPhysics jugador;
    [SerializeField] private Transform camara;
    [Tooltip("Dónde arranca el jugador cuando la práctica ya se hizo (el inicio de siempre del nivel).")]
    [SerializeField] private Vector3 posicionJugadorSinPractica = new Vector3(-11.83f, -3.34f, 0f);
    [SerializeField] private Vector3 posicionCamaraSinPractica = new Vector3(-11.83f, -2.34f, -10f);

    [Header("Práctica")]
    [Tooltip("Todo lo que se construyó para la práctica. Se apaga entero si la práctica ya se hizo.")]
    [SerializeField] private GameObject raizPractica;
    [SerializeField] private Collider2D paredTramo1;
    [Tooltip("Segundos frente a la pared sin usar Phase antes de mostrar el cartel grande.")]
    [SerializeField] private float esperaAvisoPared = 2.5f;
    [SerializeField] private float distanciaAvisoPared = 0.8f;
    [SerializeField] private RepeaterTutorialPhase repeaterDisparos;
    [SerializeField] private RepeaterTutorialPhase repeaterRecarga;
    [Tooltip("Plataforma que tapa el pozo del final del tramo de recarga.")]
    [SerializeField] private GameObject tapaRecarga;
    [SerializeField] private AudioClip sonidoAvisoTapa;
    [SerializeField] private AudioClip sonidoRoturaTapa;
    [Tooltip("Si el jugador falla esta cantidad de ráfagas, la tapa se rompe igual.")]
    [SerializeField] private int rafagasFalladasParaAbrir = 3;
    [Tooltip("A qué distancia del jugador (en unidades) un disparo detiene el juego.")]
    [SerializeField] private float distanciaParaPausar = 1.2f;
    [Tooltip("Segundos que queda el cartel de recarga antes de que el disparo desaparezca.")]
    [SerializeField] private float duracionCartelRecarga = 2.5f;

    [Header("PATCH")]
    [SerializeField] private GameObject patch;
    [Tooltip("DialogoAparicionPATCH: se prende cuando PATCH terminó de aparecer.")]
    [SerializeField] private GameObject dialogoAparicionPatch;
    [Tooltip("Posición de PATCH respecto de la cámara al empezar el nivel de siempre. Con esto aparece en el mismo lugar de la pantalla que antes.")]
    [SerializeField] private Vector2 patchRespectoDeLaCamara = new Vector2(8.07f, -13.46f);
    [SerializeField] private float duracionFundidoPatch = 1.2f;
    [Tooltip("Plataforma donde arranca el nivel de siempre (Plataforma V5). El diálogo de PATCH sale cuando el jugador llega a esta parte de su ancho, contada desde la izquierda.")]
    [SerializeField] private Collider2D plataformaInicio;
    [Range(0f, 1f)]
    [SerializeField] private float fraccionPlataformaDialogo = 0.75f;

    [Header("Contador de esquives (tramo de recarga)")]
    [Tooltip("Cuántos disparos hay que esquivar con Phase en el tramo de recarga para que se rompa la tapa del pozo.")]
    [SerializeField] private int esquivesParaAbrir = 2;
    [Tooltip("Cartelito «0/2» que sigue al jugador por arriba de la cabeza.")]
    [SerializeField] private RectTransform contadorEsquives;
    [SerializeField] private TMP_Text textoContador;
    [Tooltip("Unidades por encima de la cabeza del jugador.")]
    [SerializeField] private float alturaContador = 0.35f;
    [Tooltip("Color al que titila la tapa del pozo durante el tramo de recarga (avisa que se va a romper).")]
    [SerializeField] private Color colorAvisoTapa = new Color(1f, 0.4f, 0.5f, 1f);
    [Tooltip("Cuánto se acerca al color de aviso: el primer valor con el contador en 0, el segundo con el contador casi lleno.")]
    [SerializeField] private Vector2 intensidadAvisoTapa = new Vector2(0.25f, 0.55f);
    [Tooltip("Titileos por segundo: con el contador en 0 y casi lleno.")]
    [SerializeField] private Vector2 velocidadAvisoTapa = new Vector2(0.8f, 2f);

    [Header("Cartel grande")]
    [SerializeField] private GameObject cartel;
    [SerializeField] private GameObject fondoOscuro;
    [SerializeField] private RectTransform teclaP;
    [Tooltip("Lo que se muestra en el cartel de recarga: el ícono de Phase con su silueta tenue detrás.")]
    [SerializeField] private GameObject grupoIconoPhase;
    [Tooltip("Ícono de Phase que se llena con la recarga real.")]
    [SerializeField] private Image iconoPhase;
    [SerializeField] private TMP_Text titulo;
    [SerializeField] private TMP_Text detalle;
    [SerializeField] private string tituloEsquivar = "PRESIONÁ P PARA ESQUIVAR";
    [SerializeField] private string detalleEsquivar = "En PHASE los disparos te atraviesan";
    [SerializeField] private string tituloRecarga = "PHASE SE ESTÁ RECARGANDO";
    [SerializeField] private string detalleRecarga = "Mirá la barra antes de usarla";
    [SerializeField] private string tituloPared = "PRESIONÁ P";
    [SerializeField] private string detallePared = "para atravesar la pared violeta";

#if UNITY_EDITOR
    private static bool completaEnMemoria;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarAlEntrarEnPlay()
    {
        completaEnMemoria = false;
    }
#endif

    private Collider2D colliderJugador;
    private bool terminada;
    private bool llegoAlInicio;

    // Tramo en curso (1 pared, 2 disparos, 3 recarga) y lo que pasó en él.
    private int tramo = 1;
    private float tiempoTramo;
    private int esquivesSolos;
    private int ayudas;
    private int recargas;

    private Modo modo = Modo.Ninguno;
    private bool enPausa;
    private Proyectil proyectilEnPausa;
    private float finPausaRecarga;
    private float tiempoFrenteAPared;

    private readonly List<Proyectil> disparos = new List<Proyectil>();
    private readonly HashSet<Proyectil> atendidos = new HashSet<Proyectil>();
    private readonly HashSet<Proyectil> ayudados = new HashSet<Proyectil>();
    private readonly Dictionary<Proyectil, int> rafagaDe = new Dictionary<Proyectil, int>();
    private readonly Dictionary<int, int> esquivadosPorRafaga = new Dictionary<int, int>();
    private readonly HashSet<int> rafagasFalladas = new HashSet<int>();
    private bool tapaAbierta;
    private int esquivesRecarga;

    public static bool YaSeCompleto
    {
        get
        {
#if UNITY_EDITOR
            return completaEnMemoria;
#else
            return PlayerPrefs.GetInt(Clave, 0) == 1;
#endif
        }
    }

    private static void MarcarCompleta()
    {
#if UNITY_EDITOR
        completaEnMemoria = true;
#else
        PlayerPrefs.SetInt(Clave, 1);
        PlayerPrefs.Save();
#endif
    }

    private void Awake()
    {
        if (jugador != null) colliderJugador = jugador.GetComponent<BoxCollider2D>();
        OcultarCartel();
        MostrarContador(false);

        // Casilla «Repetir práctica PHASE» de la pantalla de derrota: vale solo para este intento.
        bool repetirPractica = OpcionesReinicio.ConsumirRepetirPracticaPhase();

        if (YaSeCompleto && !repetirPractica)
        {
            SaltearPractica();
            return;
        }

        if (patch != null) patch.SetActive(false);
        if (dialogoAparicionPatch != null) dialogoAparicionPatch.SetActive(false);

        // El Repeater de la recarga arranca recién cuando empieza su tramo (ver TerminarTramo).
        if (repeaterRecarga != null) repeaterRecarga.activo = false;

        if (contadorEsquives == null) CrearContador();
        MostrarContador(false);
    }

    // Arma el cartelito «0/2» con el estilo de los botones del HUD (BOTON_BASE celeste y Orbitron azul,
    // como PAUSA), en el mismo Canvas que el cartel grande y por debajo de él.
    private void CrearContador()
    {
        if (cartel == null) return;

        Sprite fondo = null;
        TMP_FontAsset fuente = null;
        Color colorTexto = new Color(0f, 0.004f, 0.522f, 1f);

        foreach (Button boton in FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            Image img = boton.GetComponent<Image>();
            if (img == null || img.sprite == null || img.sprite.name != "BOTON_BASE") continue;

            fondo = img.sprite;
            TMP_Text t = boton.GetComponentInChildren<TMP_Text>(true);
            if (t != null) { fuente = t.font; colorTexto = t.color; }
            break;
        }

        GameObject raiz = new GameObject("ContadorEsquives", typeof(RectTransform));
        contadorEsquives = raiz.GetComponent<RectTransform>();
        contadorEsquives.SetParent(cartel.transform.parent, false);
        contadorEsquives.SetSiblingIndex(cartel.transform.GetSiblingIndex()); // queda detrás del cartel grande
        contadorEsquives.anchorMin = contadorEsquives.anchorMax = new Vector2(0.5f, 0.5f);
        contadorEsquives.pivot = new Vector2(0.5f, 0f);
        contadorEsquives.sizeDelta = new Vector2(64f, 26f);

        Image imagen = raiz.AddComponent<Image>();
        imagen.sprite = fondo;
        imagen.raycastTarget = false;
        if (fondo == null) imagen.color = new Color(0.45f, 0.85f, 1f, 1f);

        GameObject texto = new GameObject("Texto", typeof(RectTransform));
        RectTransform rtTexto = texto.GetComponent<RectTransform>();
        rtTexto.SetParent(contadorEsquives, false);
        rtTexto.anchorMin = Vector2.zero;
        rtTexto.anchorMax = Vector2.one;
        rtTexto.offsetMin = rtTexto.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = texto.AddComponent<TextMeshProUGUI>();
        if (fuente != null) tmp.font = fuente;
        tmp.fontSize = 15f;
        tmp.color = colorTexto;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        textoContador = tmp;
    }

    private void OnEnable()
    {
        Eventos.PhaseEvito += AlEsquivar;
        if (repeaterDisparos != null) repeaterDisparos.AlDisparar += AlDispararDisparos;
        if (repeaterRecarga != null) repeaterRecarga.AlDisparar += AlDispararRecarga;
        Canvas.willRenderCanvases += SeguirAlJugadorConContador;
    }

    private void OnDisable()
    {
        Eventos.PhaseEvito -= AlEsquivar;
        if (repeaterDisparos != null) repeaterDisparos.AlDisparar -= AlDispararDisparos;
        if (repeaterRecarga != null) repeaterRecarga.AlDisparar -= AlDispararRecarga;
        Canvas.willRenderCanvases -= SeguirAlJugadorConContador;

        // Que nunca quede el juego detenido por la práctica.
        if (enPausa)
        {
            enPausa = false;
            Time.timeScale = 1f;
        }
    }

    // La práctica ya se hizo: todo como era antes de agregarla.
    private void SaltearPractica()
    {
        terminada = true;

        if (raizPractica != null) raizPractica.SetActive(false);

        if (jugador != null)
        {
            jugador.transform.position = posicionJugadorSinPractica;

            Rigidbody2D rb = jugador.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.position = posicionJugadorSinPractica;
                rb.linearVelocity = Vector2.zero;
            }
        }

        if (camara != null) camara.position = posicionCamaraSinPractica;
    }

    private void Update()
    {
        if (terminada || jugador == null) return;

        if (enPausa)
        {
            MantenerPausa();
            return;
        }

        if (Time.timeScale == 0f) return;

        // El tiempo del tramo no cuenta la placa de objetivo ni los diálogos.
        if (!LevelUIManager.PlacaAbierta && !DialogoLog.HayDialogoActivo) tiempoTramo += Time.deltaTime;

        if (tramo == 1) RevisarPared();
        else RevisarDisparos();

        if (tramo == 3 && !tapaAbierta) TitilarTapa();
    }

    // ---------- Aviso de la tapa ----------

    private SpriteRenderer[] spritesTapa;
    private Color[] coloresTapa;

    // La tapa titila suave hacia colorAvisoTapa; más fuerte y más rápido a medida que se llena el contador.
    private void TitilarTapa()
    {
        if (tapaRecarga == null) return;

        if (spritesTapa == null)
        {
            spritesTapa = tapaRecarga.GetComponentsInChildren<SpriteRenderer>(true);
            coloresTapa = new Color[spritesTapa.Length];
            for (int i = 0; i < spritesTapa.Length; i++) coloresTapa[i] = spritesTapa[i].color;
        }

        float progreso = esquivesParaAbrir > 1 ? Mathf.Clamp01((float)esquivesRecarga / (esquivesParaAbrir - 1)) : 1f;
        float intensidad = Mathf.Lerp(intensidadAvisoTapa.x, intensidadAvisoTapa.y, progreso);
        float velocidad = Mathf.Lerp(velocidadAvisoTapa.x, velocidadAvisoTapa.y, progreso);
        float onda = 0.5f - 0.5f * Mathf.Cos(Time.time * velocidad * 2f * Mathf.PI);

        for (int i = 0; i < spritesTapa.Length; i++)
        {
            if (spritesTapa[i] == null) continue;
            Color aviso = new Color(colorAvisoTapa.r, colorAvisoTapa.g, colorAvisoTapa.b, coloresTapa[i].a);
            spritesTapa[i].color = Color.Lerp(coloresTapa[i], aviso, onda * intensidad);
        }
    }

    private void RestaurarColorTapa()
    {
        if (spritesTapa == null) return;

        for (int i = 0; i < spritesTapa.Length; i++)
        {
            if (spritesTapa[i] != null) spritesTapa[i].color = coloresTapa[i];
        }
    }

    private void LateUpdate()
    {
        // La tecla P del cartel late suave, también con el juego detenido.
        if (teclaP != null && teclaP.gameObject.activeInHierarchy)
        {
            float escala = 1f + 0.06f * Mathf.Sin(Time.unscaledTime * 6f);
            teclaP.localScale = new Vector3(escala, escala, 1f);
        }
    }

    // ---------- Contador de esquives ----------

    private void MostrarContador(bool visible)
    {
        if (contadorEsquives != null) contadorEsquives.gameObject.SetActive(visible);
        if (visible) ActualizarContador();
    }

    private void ActualizarContador()
    {
        if (textoContador != null) textoContador.text = Mathf.Min(esquivesRecarga, esquivesParaAbrir) + "/" + esquivesParaAbrir;
    }

    // El cartelito va en un Canvas de pantalla: se lo ubica arriba de la cabeza del jugador en cada frame.
    // Se usa la posición del transform (que el Rigidbody interpola, igual que el dibujo del jugador) y no la del
    // collider (que salta de paso de física en paso de física: eso hacía temblar el cartel al correr).
    // Se ubica en Canvas.willRenderCanvases, después de que la cámara terminó de moverse en su LateUpdate.
    private Vector2 cabezaRespectoDelJugador;
    private bool cabezaMedida;

    private void SeguirAlJugadorConContador()
    {
        if (contadorEsquives == null || !contadorEsquives.gameObject.activeSelf || jugador == null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        if (!cabezaMedida && colliderJugador != null)
        {
            Bounds j = colliderJugador.bounds;
            Vector3 p = jugador.transform.position;
            cabezaRespectoDelJugador = new Vector2(j.center.x - p.x, j.max.y - p.y);
            cabezaMedida = true;
        }

        Vector3 pos = jugador.transform.position;
        Vector3 cabeza = new Vector3(pos.x + cabezaRespectoDelJugador.x, pos.y + cabezaRespectoDelJugador.y + alturaContador, 0f);
        Vector3 pantalla = cam.WorldToScreenPoint(cabeza);
        contadorEsquives.position = new Vector3(Mathf.Round(pantalla.x), Mathf.Round(pantalla.y), 0f);
    }

    // ---------- Tramo 1: pared ----------

    private void RevisarPared()
    {
        if (paredTramo1 == null || colliderJugador == null) return;

        Bounds j = colliderJugador.bounds;
        Bounds p = paredTramo1.bounds;
        bool frenteALaPared = j.max.x > p.min.x - distanciaAvisoPared && j.min.x < p.min.x && !jugador.EstaEnPhase;

        tiempoFrenteAPared = frenteALaPared ? tiempoFrenteAPared + Time.deltaTime : 0f;

        if (modo == Modo.Ninguno && frenteALaPared && tiempoFrenteAPared >= esperaAvisoPared)
        {
            ayudas++;
            MostrarCartel(Modo.AvisoPared);
        }
        else if (modo == Modo.AvisoPared && !frenteALaPared)
        {
            OcultarCartel();
        }
    }

    // ---------- Tramos 2 y 3: disparos ----------

    private void AlDispararDisparos(Proyectil proyectil, int rafaga, int indice)
    {
        disparos.Add(proyectil);
    }

    private void AlDispararRecarga(Proyectil proyectil, int rafaga, int indice)
    {
        disparos.Add(proyectil);
        rafagaDe[proyectil] = rafaga;
    }

    private void RevisarDisparos()
    {
        disparos.RemoveAll(p => p == null);

        if (jugador.EstaEnPhase || colliderJugador == null) return;

        Bounds j = colliderJugador.bounds;

        foreach (Proyectil proyectil in disparos)
        {
            if (atendidos.Contains(proyectil)) continue;

            Collider2D col = proyectil.GetComponent<Collider2D>();
            if (col == null) continue;

            Bounds d = col.bounds;
            if (d.max.y < j.min.y || d.min.y > j.max.y) continue; // pasa por arriba o por abajo

            bool vaALaIzquierda = proyectil.transform.right.x < 0f;
            float hueco = vaALaIzquierda ? d.min.x - j.max.x : j.min.x - d.max.x;

            if (hueco > distanciaParaPausar) continue;               // todavía lejos
            if (hueco < -(j.size.x + d.size.x)) continue;            // ya pasó

            Pausar(proyectil);
            return;
        }
    }

    private void Pausar(Proyectil proyectil)
    {
        atendidos.Add(proyectil);
        proyectilEnPausa = proyectil;
        enPausa = true;
        Time.timeScale = 0f;

        if (jugador.PuedeHacerPhase)
        {
            ayudas++;
            ayudados.Add(proyectil);
            MostrarCartel(Modo.Esquivar);
        }
        else
        {
            recargas++;
            finPausaRecarga = Time.unscaledTime + duracionCartelRecarga;
            MostrarCartel(Modo.Recarga);
        }
    }

    private void MantenerPausa()
    {
        // El menú de pausa maneja el tiempo mientras está abierto; al cerrarlo, se vuelve a detener acá.
        if (PauseManager.GameIsPaused) return;
        if (Time.timeScale != 0f) Time.timeScale = 0f;

        if (modo == Modo.Esquivar)
        {
            if (Input.GetKeyDown(KeyCode.P) && jugador.IntentarActivarPhase()) Reanudar();
        }
        else if (modo == Modo.Recarga)
        {
            if (iconoPhase != null) iconoPhase.fillAmount = jugador.ProgresoCooldownPhase;

            if (Time.unscaledTime >= finPausaRecarga)
            {
                DisparoFallado(proyectilEnPausa);
                if (proyectilEnPausa != null) Destroy(proyectilEnPausa.gameObject);
                Reanudar();
            }
        }
    }

    private void Reanudar()
    {
        enPausa = false;
        proyectilEnPausa = null;
        OcultarCartel();
        Time.timeScale = 1f;
    }

    // Llega desde Eventos.ContarPhaseEvito(): un disparo atravesó al jugador en Phase.
    private void AlEsquivar(Object fuente)
    {
        Proyectil proyectil = fuente as Proyectil;
        if (terminada || proyectil == null || !disparos.Contains(proyectil)) return;

        if (!ayudados.Contains(proyectil)) esquivesSolos++;

        if (!rafagaDe.TryGetValue(proyectil, out int rafaga)) return;

        esquivadosPorRafaga.TryGetValue(rafaga, out int esquivados);
        esquivadosPorRafaga[rafaga] = ++esquivados;

        // Tramo de recarga: cada disparo esquivado suma al contador «0/2» y con esquivesParaAbrir se rompe la tapa.
        if (tapaAbierta) return;

        esquivesRecarga++;
        ActualizarContador();

        if (esquivesRecarga >= esquivesParaAbrir) AbrirTapa();
    }

    private void DisparoFallado(Proyectil proyectil)
    {
        if (proyectil == null || !rafagaDe.TryGetValue(proyectil, out int rafaga)) return;

        if (rafagasFalladas.Add(rafaga) && rafagasFalladas.Count >= rafagasFalladasParaAbrir)
        {
            AbrirTapa();
        }
    }

    private void AbrirTapa()
    {
        if (tapaAbierta) return;

        tapaAbierta = true;
        RestaurarColorTapa();
        if (repeaterRecarga != null) repeaterRecarga.activo = false;
        if (tapaRecarga != null) StartCoroutine(RomperTapa());
    }

    // Igual que cuando PATCH rompe una plataforma: aviso, animación de rotura y después desaparece.
    private IEnumerator RomperTapa()
    {
        Animator anim = tapaRecarga.GetComponent<Animator>();
        Collider2D col = tapaRecarga.GetComponent<Collider2D>();

        Volumen.SonarEfecto(sonidoAvisoTapa, 1f);

        if (anim != null)
        {
            anim.SetTrigger("INDCDESTR");
            yield return new WaitForSeconds(0.3f);
            anim.SetTrigger("DESTRUIR");
        }

        Volumen.SonarEfecto(sonidoRoturaTapa, 1f);

        yield return new WaitForSeconds(0.4f);
        if (col != null) col.enabled = false;

        yield return new WaitForSeconds(0.3f);
        tapaRecarga.SetActive(false);
    }

    // ---------- Fin de tramos ----------

    public void AlLlegarAZona(ZonaTutorialPhase.Tipo tipo)
    {
        if (tipo == ZonaTutorialPhase.Tipo.LlegadaAlInicio)
        {
            llegoAlInicio = true;
            return;
        }

        if (terminada) return;

        int tramoQueTermina = (int)tipo + 1;

        // Si por algún motivo se saltea una zona, se cierran en orden los tramos que quedaron atrás.
        while (tramo <= tramoQueTermina && !terminada)
        {
            TerminarTramo();
        }
    }

    private void TerminarTramo()
    {
        Eventos.LogPhaseTutorial(tramo, Mathf.RoundToInt(tiempoTramo), esquivesSolos, ayudas, recargas);

        if (modo == Modo.AvisoPared) OcultarCartel();

        if (tramo == 2 && repeaterDisparos != null) repeaterDisparos.activo = false;
        if (tramo == 3 && repeaterRecarga != null) repeaterRecarga.activo = false;
        if (tramo == 3) { MostrarContador(false); RestaurarColorTapa(); }

        tiempoTramo = 0f;
        esquivesSolos = 0;
        ayudas = 0;
        recargas = 0;
        tramo++;

        // Empieza el tramo de recarga: el Repeater dispara con ritmo fijo y aparece el contador arriba del jugador.
        if (tramo == 3)
        {
            if (repeaterRecarga != null) repeaterRecarga.Empezar();
            esquivesRecarga = 0;
            MostrarContador(true);
        }

        if (tramo > 3) TerminarPractica();
    }

    private void TerminarPractica()
    {
        terminada = true;
        MarcarCompleta();
        Eventos.EmpezarNivelDespuesDelTutorial();

        if (patch != null) StartCoroutine(MostrarPatch());
        else if (dialogoAparicionPatch != null) dialogoAparicionPatch.SetActive(true);
    }

    private IEnumerator MostrarPatch()
    {
        // PatchFondo calcula su lugar respecto de la cámara al prenderse: se lo deja donde estaba
        // al empezar el nivel de siempre, así se ve en el mismo lugar de la pantalla.
        if (camara != null)
        {
            Vector3 c = camara.position;
            patch.transform.position = new Vector3(c.x + patchRespectoDeLaCamara.x, c.y + patchRespectoDeLaCamara.y, patch.transform.position.z);
        }

        SpriteRenderer[] sprites = patch.GetComponentsInChildren<SpriteRenderer>(true);
        Color[] originales = new Color[sprites.Length];

        for (int i = 0; i < sprites.Length; i++)
        {
            originales[i] = sprites[i].color;
            sprites[i].color = new Color(originales[i].r, originales[i].g, originales[i].b, 0f);
        }

        patch.SetActive(true);

        for (float t = 0f; t < duracionFundidoPatch; t += Time.unscaledDeltaTime)
        {
            float a = Mathf.SmoothStep(0f, 1f, t / duracionFundidoPatch);

            for (int i = 0; i < sprites.Length; i++)
            {
                if (sprites[i] != null) sprites[i].color = new Color(originales[i].r, originales[i].g, originales[i].b, originales[i].a * a);
            }

            yield return null;
        }

        for (int i = 0; i < sprites.Length; i++)
        {
            if (sprites[i] != null) sprites[i].color = originales[i];
        }

        // El diálogo de siempre sale recién cuando el jugador llega a 3/4 de la plataforma de inicio del nivel
        // y está parado en el piso: el diálogo congela el juego y, si saltaba, quedaba congelado en el aire.
        while (!ListoParaDialogoDePatch()) yield return null;

        if (dialogoAparicionPatch != null) dialogoAparicionPatch.SetActive(true);
    }

    private bool ListoParaDialogoDePatch()
    {
        if (jugador == null) return llegoAlInicio;

        PlayerPhysics fisica = jugador.GetComponent<PlayerPhysics>();
        if (fisica != null && !fisica.EstaEnElSuelo) return false;

        // EstaEnElSuelo se prende un poco antes de tocar el piso: se espera a que deje de caer.
        Rigidbody2D cuerpo = jugador.GetComponent<Rigidbody2D>();
        if (cuerpo != null && Mathf.Abs(cuerpo.linearVelocity.y) > 0.1f) return false;

        if (plataformaInicio == null) return llegoAlInicio;

        Bounds b = plataformaInicio.bounds;
        float xDialogo = b.min.x + b.size.x * fraccionPlataformaDialogo;

        return jugador.transform.position.x >= xDialogo;
    }

    // ---------- Cartel grande ----------

    private void MostrarCartel(Modo nuevo)
    {
        modo = nuevo;
        if (cartel == null) return;

        cartel.SetActive(true);
        if (fondoOscuro != null) fondoOscuro.SetActive(nuevo != Modo.AvisoPared);
        if (teclaP != null) teclaP.gameObject.SetActive(nuevo != Modo.Recarga);

        if (grupoIconoPhase != null) grupoIconoPhase.SetActive(nuevo == Modo.Recarga);
        else if (iconoPhase != null) iconoPhase.gameObject.SetActive(nuevo == Modo.Recarga);

        if (iconoPhase != null) iconoPhase.fillAmount = jugador.ProgresoCooldownPhase;

        switch (nuevo)
        {
            case Modo.Esquivar:
                PonerTextos(tituloEsquivar, detalleEsquivar);
                break;
            case Modo.Recarga:
                PonerTextos(tituloRecarga, detalleRecarga);
                break;
            case Modo.AvisoPared:
                PonerTextos(tituloPared, detallePared);
                break;
        }
    }

    private void PonerTextos(string textoTitulo, string textoDetalle)
    {
        if (titulo != null) titulo.text = textoTitulo;
        if (detalle != null) detalle.text = textoDetalle;
    }

    private void OcultarCartel()
    {
        modo = Modo.Ninguno;
        if (cartel != null) cartel.SetActive(false);
    }
}
