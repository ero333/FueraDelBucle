using UnityEngine;
using UnityEngine.UI;

public class PhaseUI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PlayerPhysics jugador;
    [SerializeField] private Image imagenRelleno;

    [Header("Glow en los primeros usos")]
    [Tooltip("Imagen del glow (GlowPhase). Va justo antes del ícono en el Canvas para quedar detrás de él.")]
    [SerializeField] private Image glow;
    [SerializeField] private Color colorGlow = new Color(0.66f, 0.25f, 1f, 1f);
    [Tooltip("Cuando Phase está cargado, el glow late hasta que el jugador lo usó esta cantidad de veces (contando todo el juego). 0 = nunca.")]
    [SerializeField] private int usosConGlow = 3;
    [Tooltip("Cuántas veces por segundo se prende y se apaga el glow.")]
    [SerializeField] private float pulsosPorSegundo = 0.8f;
    [Tooltip("Lo mínimo que queda prendido el glow entre pulso y pulso (0 = se apaga del todo).")]
    [SerializeField][Range(0f, 1f)] private float intensidadMinima = 0.2f;
    [Tooltip("Cuánto crece el glow en lo más alto del pulso.")]
    [SerializeField] private float escalaMaxima = 1.08f;
    [Tooltip("Qué tan rápido aparece o desaparece el glow cuando Phase se carga o se usa.")]
    [SerializeField] private float velocidadFundido = 4f;

    [Header("Brillo del ícono durante el glow")]
    [Tooltip("Shader FueraDelBucle/UI-BrilloPhase. Tiene que estar asignado para que el shader entre en el build.")]
    [SerializeField] private Shader shaderBrillo;
    [Tooltip("Cuánto se aclara el ícono en lo más alto del pulso (0 = nada, 1 = el doble de claro).")]
    [SerializeField][Range(0f, 2f)] private float brilloMaximo = 0.6f;

    private static readonly int IdBrillo = Shader.PropertyToID("_Brillo");
    private static readonly int IdColorBrillo = Shader.PropertyToID("_ColorBrillo");

    private Material materialBrillo;
    private bool estabaEnPhase;
    private bool estabaCargado;
    private float momentoCargado;
    private float intensidad;

    void Start()
    {
        if (imagenRelleno != null)
        {
            imagenRelleno.type = Image.Type.Filled;
            imagenRelleno.fillMethod = Image.FillMethod.Horizontal;
            imagenRelleno.fillOrigin = (int)Image.OriginHorizontal.Left;

            // Material propio del ícono para poder subirle el brillo sin tocar ningún asset.
            if (shaderBrillo == null) shaderBrillo = Shader.Find("FueraDelBucle/UI-BrilloPhase");

            if (shaderBrillo != null)
            {
                materialBrillo = new Material(shaderBrillo) { name = "IconoPhase (Brillo)" };
                materialBrillo.SetColor(IdColorBrillo, colorGlow);
                imagenRelleno.material = materialBrillo;
            }
        }

        AplicarGlow(0f);
    }

    private void OnDestroy()
    {
        if (materialBrillo != null) Destroy(materialBrillo);
    }

    void Update()
    {
        if (jugador == null || imagenRelleno == null)
            return;


        if (jugador.EstaEnPhase)
        {
            imagenRelleno.fillAmount = jugador.ProgresoDuracionPhase;
        }
        else
        {
            imagenRelleno.fillAmount = jugador.ProgresoCooldownPhase;
        }

        ContarUsos();
        LatirGlow();
    }

    private void OnDisable()
    {
        intensidad = 0f;
        AplicarGlow(0f);
    }

    // Cada vez que el jugador entra en Phase suma un uso (deja de contar al llegar al límite).
    private void ContarUsos()
    {
        bool enPhase = jugador.EstaEnPhase;

        if (enPhase && !estabaEnPhase && UsosPhase.Cantidad < usosConGlow)
        {
            UsosPhase.Contar();
        }

        estabaEnPhase = enPhase;
    }

    private void LatirGlow()
    {
        bool cargado = jugador.PuedeHacerPhase;

        if (cargado && !estabaCargado) momentoCargado = Time.time;
        estabaCargado = cargado;

        float objetivo = 0f;

        if (cargado && UsosPhase.Cantidad < usosConGlow)
        {
            // Pulso suave: arranca en lo mínimo, sube y baja como una respiración.
            float pulso = 0.5f - 0.5f * Mathf.Cos((Time.time - momentoCargado) * pulsosPorSegundo * 2f * Mathf.PI);
            objetivo = Mathf.Lerp(intensidadMinima, 1f, pulso);
        }

        // Nunca salta de golpe: al cargarse aparece de a poco y al usar Phase se apaga de a poco.
        intensidad = Mathf.MoveTowards(intensidad, objetivo, velocidadFundido * Time.deltaTime);
        AplicarGlow(intensidad);
    }

    private void AplicarGlow(float valor)
    {
        if (materialBrillo != null) materialBrillo.SetFloat(IdBrillo, brilloMaximo * valor);

        if (glow == null) return;

        Color color = colorGlow;
        color.a *= valor;
        glow.color = color;
        glow.enabled = valor > 0f;
        glow.rectTransform.localScale = Vector3.one * Mathf.Lerp(1f, escalaMaxima, valor);
    }
}
