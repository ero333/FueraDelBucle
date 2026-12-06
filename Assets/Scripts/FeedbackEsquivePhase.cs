using System.Collections.Generic;
using UnityEngine;

// Feedback cuando un disparo o un enemigo atraviesa al jugador en Phase:
// suena un efecto de traspaso y el dibujo del personaje hace un wiggle (una onda que deforma la malla
// de izquierda a derecha). Sin texto en pantalla.
//
// Dos caminos llegan al wiggle:
//  - Eventos.PhaseEvito, que se dispara desde Eventos.ContarPhaseEvito() (disparos y enemigos que tocan
//    el collider del jugador en Phase).
//  - Cada cuadro, mientras el jugador está en Phase, se mira si algún disparo se superpone con su dibujo.
//    Así hay wiggle también cuando el disparo pasa por el dibujo sin tocar la caja del collider (por ejemplo
//    al saltar) o cuando Phase se activa con el disparo ya encima. Esto no suma phaseAvoid: el conteo de
//    Analytics sigue saliendo solo de ContarPhaseEvito().
// Cada disparo hace un solo wiggle, llegue por el camino que llegue.
//
// La deformación la hace el shader "FueraDelBucle/Sprite-Lit-Wiggle" (copia del Sprite-Lit de URP):
// al empezar se pasan a ese shader los sprites del personaje que usan el Sprite-Lit, conservando todas
// las propiedades de su material. Solo se mueven los vértices del dibujo: el collider y la física no cambian.
public class FeedbackEsquivePhase : MonoBehaviour
{
    private const string ShaderLitOriginal = "Universal Render Pipeline/2D/Sprite-Lit-Default";

    private static readonly int IdAmp = Shader.PropertyToID("_PhaseWiggleAmp");
    private static readonly int IdFreq = Shader.PropertyToID("_PhaseWiggleFreq");
    private static readonly int IdSpeed = Shader.PropertyToID("_PhaseWiggleSpeed");

    [Header("Sonido")]
    [Tooltip("Efecto de traspaso (estilo cibernético) que suena al esquivar con Phase.")]
    [SerializeField] private AudioClip sonidoEsquive;
    [SerializeField][Range(0f, 1f)] private float volumenEsquive = 1f;

    [Header("Wiggle")]
    [Tooltip("Shader FueraDelBucle/Sprite-Lit-Wiggle. Tiene que estar asignado para que el shader entre en el build.")]
    [SerializeField] private Shader shaderWiggle;
    [SerializeField] private float duracionWiggle = 0.6f;
    [Tooltip("Parte del wiggle (0 a 1) que va a toda fuerza antes de empezar a apagarse.")]
    [SerializeField][Range(0f, 1f)] private float parteAFondo = 0.4f;
    [Tooltip("Cuánto se corre el dibujo hacia los costados, en unidades del mundo (el personaje mide unas 2 de alto y 0,6 de ancho).")]
    [SerializeField] private float amplitudWiggle = 0.28f;
    [Tooltip("Cuántas ondas entran a lo alto del personaje: más alto = ondas más cortas.")]
    [SerializeField] private float frecuenciaWiggle = 3.5f;
    [Tooltip("Qué tan rápido viaja la onda por el cuerpo.")]
    [SerializeField] private float velocidadWiggle = 28f;

    [Tooltip("Tiempo mínimo entre dos feedbacks por enemigos. Un enemigo que sigue encima del jugador avisa en cada cuadro de física.")]
    [SerializeField] private float intervaloMinimo = 0.4f;

    private PlayerPhysics playerPhysics;
    private SpriteRenderer[] spritesJugador;
    private float tiempoRestanteWiggle;
    private float ultimoFeedbackEnemigo = -999f;
    private readonly List<Material> materialesCreados = new List<Material>();

    // Disparos que ya hicieron wiggle. El valor dice si además sumaron phaseAvoid (tocaron el collider).
    private readonly Dictionary<Proyectil, bool> proyectilesVistos = new Dictionary<Proyectil, bool>();
    private readonly List<Proyectil> paraBorrar = new List<Proyectil>();

    private void Awake()
    {
        playerPhysics = GetComponent<PlayerPhysics>();
        spritesJugador = GetComponentsInChildren<SpriteRenderer>(true);

        if (shaderWiggle == null) shaderWiggle = Shader.Find("FueraDelBucle/Sprite-Lit-Wiggle");
        PasarSpritesAlShaderWiggle();
        ApagarWiggle();
    }

    private void PasarSpritesAlShaderWiggle()
    {
        if (shaderWiggle == null)
        {
            Debug.LogWarning("FeedbackEsquivePhase: falta el shader del wiggle; el esquive solo va a sonar.", this);
            return;
        }

        // Un material nuevo por cada material original, así se siguen agrupando los sprites al dibujarse.
        var reemplazos = new Dictionary<Material, Material>();

        foreach (SpriteRenderer sr in spritesJugador)
        {
            Material original = sr.sharedMaterial;
            if (original == null || original.shader == null || original.shader.name != ShaderLitOriginal) continue;

            if (!reemplazos.TryGetValue(original, out Material conWiggle))
            {
                conWiggle = new Material(original) { name = original.name + " (Wiggle)", shader = shaderWiggle };
                reemplazos[original] = conWiggle;
                materialesCreados.Add(conWiggle);
            }

            sr.sharedMaterial = conWiggle;
        }
    }

    private void OnEnable()
    {
        Eventos.PhaseEvito += AlEsquivar;
    }

    private void OnDisable()
    {
        Eventos.PhaseEvito -= AlEsquivar;
        tiempoRestanteWiggle = 0f;
        ApagarWiggle();
    }

    private void OnDestroy()
    {
        foreach (Material m in materialesCreados)
        {
            if (m != null) Destroy(m);
        }
    }

    // Llega desde Eventos.ContarPhaseEvito(): el disparo o el enemigo tocó el collider del jugador en Phase.
    private void AlEsquivar(Object fuente)
    {
        if (fuente is Proyectil proyectil)
        {
            bool yaHizoWiggle = proyectilesVistos.ContainsKey(proyectil);
            proyectilesVistos[proyectil] = true;

            if (!yaHizoWiggle) HacerFeedback();
            return;
        }

        if (Time.time - ultimoFeedbackEnemigo < intervaloMinimo) return;
        ultimoFeedbackEnemigo = Time.time;

        HacerFeedback();
    }

    private void Update()
    {
        LimpiarProyectilesTerminados();
        BuscarProyectilesEncimaDelDibujo();
        AvanzarWiggle();
    }

    private void BuscarProyectilesEncimaDelDibujo()
    {
        if (playerPhysics == null || !playerPhysics.EstaEnPhase || Proyectil.Activos.Count == 0) return;
        if (!CalcularAreaDelDibujo(out Bounds areaJugador)) return;

        foreach (Proyectil proyectil in Proyectil.Activos)
        {
            if (proyectil == null || proyectilesVistos.ContainsKey(proyectil)) continue;

            if (AreaDelProyectil(proyectil).Intersects(areaJugador))
            {
                proyectilesVistos[proyectil] = false; // todavía no tocó el collider
                HacerFeedback();
            }
        }
    }

    // Caja que encierra todo el dibujo del personaje (todas sus piezas visibles).
    private bool CalcularAreaDelDibujo(out Bounds area)
    {
        area = default;
        bool hayAlguno = false;

        foreach (SpriteRenderer sr in spritesJugador)
        {
            if (sr == null || !sr.enabled || !sr.gameObject.activeInHierarchy || sr.sprite == null) continue;

            if (!hayAlguno)
            {
                area = sr.bounds;
                hayAlguno = true;
            }
            else
            {
                area.Encapsulate(sr.bounds);
            }
        }

        return hayAlguno;
    }

    private static Bounds AreaDelProyectil(Proyectil proyectil)
    {
        if (proyectil.TryGetComponent(out SpriteRenderer sr) && sr.sprite != null) return sr.bounds;
        if (proyectil.TryGetComponent(out Collider2D col)) return col.bounds;

        return new Bounds(proyectil.transform.position, Vector3.zero);
    }

    // Saca de la lista los disparos que ya no existen. Si uno pasó por el dibujo en Phase sin tocar
    // el collider, lo avisa en la consola: ese esquive no quedó contado en phaseAvoid.
    private void LimpiarProyectilesTerminados()
    {
        if (proyectilesVistos.Count == 0) return;

        paraBorrar.Clear();

        foreach (KeyValuePair<Proyectil, bool> par in proyectilesVistos)
        {
            if (par.Key != null) continue;

            paraBorrar.Add(par.Key);

            if (!par.Value)
            {
                Debug.Log("[Analytics] (aviso) Un disparo pasó por el dibujo del jugador en Phase sin tocar su collider: no suma phaseAvoid");
            }
        }

        foreach (Proyectil p in paraBorrar) proyectilesVistos.Remove(p);
    }

    private void HacerFeedback()
    {
        Volumen.SonarEfecto(sonidoEsquive, volumenEsquive);
        tiempoRestanteWiggle = duracionWiggle;
        Shader.SetGlobalFloat(IdFreq, frecuenciaWiggle);
        Shader.SetGlobalFloat(IdSpeed, velocidadWiggle);
        Shader.SetGlobalFloat(IdAmp, amplitudWiggle);
    }

    private void AvanzarWiggle()
    {
        if (tiempoRestanteWiggle <= 0f) return;

        tiempoRestanteWiggle -= Time.deltaTime;

        if (tiempoRestanteWiggle <= 0f)
        {
            ApagarWiggle();
            return;
        }

        // Va a toda fuerza durante parteAFondo del tiempo y después se apaga suave.
        float queda = tiempoRestanteWiggle / duracionWiggle;
        float fuerza = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(queda / Mathf.Max(0.01f, 1f - parteAFondo)));
        Shader.SetGlobalFloat(IdAmp, amplitudWiggle * fuerza);
    }

    private static void ApagarWiggle()
    {
        Shader.SetGlobalFloat(IdAmp, 0f);
    }
}
