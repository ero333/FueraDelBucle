using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Opciones de reinicio que elige el jugador:
// - Reinicio directo: al morir el nivel vuelve a empezar solo, sin pantalla de derrota. Se guarda en
//   PlayerPrefs. Está en la pantalla de derrota y en el menú de pausa (en todos los niveles), así se
//   puede volver a destildar aunque ya no se vea la pantalla de derrota.
// - Repetir la práctica de PHASE (solo Nivel 6): vale para el próximo reintento y después se destilda sola.
// Las casillas se arman por código, así no hay que tocar a mano la UI de cada escena.
public static class OpcionesReinicio
{
    private const string ClaveReinicioDirecto = "ReinicioDirecto";

    public const string TextoReinicioDirecto = "REINICIO DIRECTO";
    public const string TextoRepetirPractica = "REPETIR PRÁCTICA PHASE";

    private static readonly Color colorCaja = new Color(0.08f, 0.1f, 0.18f, 1f);
    private static readonly Color colorBorde = new Color(0.45f, 0.85f, 1f, 1f);
    private static readonly Color colorTilde = new Color(0.45f, 0.85f, 1f, 1f);

    private static bool repetirPracticaPhase;

    public static bool ReinicioDirecto
    {
        get { return PlayerPrefs.GetInt(ClaveReinicioDirecto, 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(ClaveReinicioDirecto, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    // La tilda la pantalla de derrota del Nivel 6; la lee (y la borra) TutorialPhaseNivel6 al cargar.
    public static bool RepetirPracticaPhase
    {
        get { return repetirPracticaPhase; }
        set { repetirPracticaPhase = value; }
    }

    public static bool ConsumirRepetirPracticaPhase()
    {
        bool valor = repetirPracticaPhase;
        repetirPracticaPhase = false;
        return valor;
    }

    // Crea una casilla (cuadrado + texto) dentro de "padre", centrada en "posicion".
    public static Toggle CrearCasilla(Transform padre, string nombre, string texto, Vector2 posicion,
        bool valorInicial, TMP_FontAsset fuente, float tamanoTexto, float ancho)
    {
        const float lado = 18f;

        GameObject raiz = new GameObject(nombre, typeof(RectTransform));
        RectTransform rtRaiz = raiz.GetComponent<RectTransform>();
        rtRaiz.SetParent(padre, false);
        rtRaiz.anchorMin = rtRaiz.anchorMax = new Vector2(0.5f, 0.5f);
        rtRaiz.pivot = new Vector2(0.5f, 0.5f);
        rtRaiz.anchoredPosition = posicion;
        rtRaiz.sizeDelta = new Vector2(ancho, lado + 6f);

        // Área clickeable invisible que cubre casilla y texto.
        Image area = raiz.AddComponent<Image>();
        area.color = new Color(1f, 1f, 1f, 0f);

        // Borde y caja.
        GameObject borde = new GameObject("Borde", typeof(RectTransform));
        RectTransform rtBorde = borde.GetComponent<RectTransform>();
        rtBorde.SetParent(rtRaiz, false);
        rtBorde.anchorMin = rtBorde.anchorMax = new Vector2(0f, 0.5f);
        rtBorde.pivot = new Vector2(0f, 0.5f);
        rtBorde.anchoredPosition = Vector2.zero;
        rtBorde.sizeDelta = new Vector2(lado, lado);
        Image imgBorde = borde.AddComponent<Image>();
        imgBorde.color = colorBorde;

        GameObject caja = new GameObject("Caja", typeof(RectTransform));
        RectTransform rtCaja = caja.GetComponent<RectTransform>();
        rtCaja.SetParent(rtBorde, false);
        rtCaja.anchorMin = Vector2.zero;
        rtCaja.anchorMax = Vector2.one;
        rtCaja.offsetMin = new Vector2(2f, 2f);
        rtCaja.offsetMax = new Vector2(-2f, -2f);
        Image imgCaja = caja.AddComponent<Image>();
        imgCaja.color = colorCaja;

        GameObject tilde = new GameObject("Tilde", typeof(RectTransform));
        RectTransform rtTilde = tilde.GetComponent<RectTransform>();
        rtTilde.SetParent(rtCaja, false);
        rtTilde.anchorMin = Vector2.zero;
        rtTilde.anchorMax = Vector2.one;
        rtTilde.offsetMin = new Vector2(2f, 2f);
        rtTilde.offsetMax = new Vector2(-2f, -2f);
        Image imgTilde = tilde.AddComponent<Image>();
        imgTilde.color = colorTilde;

        // Texto.
        GameObject etiqueta = new GameObject("Texto", typeof(RectTransform));
        RectTransform rtTexto = etiqueta.GetComponent<RectTransform>();
        rtTexto.SetParent(rtRaiz, false);
        rtTexto.anchorMin = new Vector2(0f, 0f);
        rtTexto.anchorMax = new Vector2(1f, 1f);
        rtTexto.offsetMin = new Vector2(lado + 6f, 0f);
        rtTexto.offsetMax = Vector2.zero;
        TextMeshProUGUI tmp = etiqueta.AddComponent<TextMeshProUGUI>();
        if (fuente != null) tmp.font = fuente;
        tmp.text = texto;
        tmp.fontSize = tamanoTexto;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;

        // Con ancho 0 se ajusta al texto con AjustarAlTexto cuando el panel ya está prendido
        // (con el panel apagado TextMeshPro no puede medir el texto).
        if (ancho <= 0f) rtRaiz.sizeDelta = new Vector2(lado + 6f, lado + 6f);

        Toggle toggle = raiz.AddComponent<Toggle>();
        toggle.targetGraphic = imgBorde;
        toggle.graphic = imgTilde;
        toggle.transition = Selectable.Transition.ColorTint;
        toggle.isOn = valorInicial;

        return toggle;
    }

    // Pone el ancho de la casilla según su texto. Llamar con el panel ya visible. Devuelve el ancho.
    public static float AjustarAlTexto(Toggle casilla)
    {
        if (casilla == null) return 0f;

        RectTransform rt = (RectTransform)casilla.transform;
        TMP_Text tmp = casilla.GetComponentInChildren<TMP_Text>(true);
        if (tmp == null) return rt.sizeDelta.x;

        tmp.ForceMeshUpdate();
        float alto = rt.sizeDelta.y;
        float ancho = (alto) + tmp.GetPreferredValues(tmp.text).x + 2f;
        rt.sizeDelta = new Vector2(ancho, alto);
        return ancho;
    }

    // Busca una fuente TMP ya usada dentro de "raiz" (los botones usan Orbitron).
    public static TMP_FontAsset FuenteDe(Transform raiz)
    {
        if (raiz == null) return null;

        TMP_Text texto = raiz.GetComponentInChildren<TMP_Text>(true);
        return texto != null ? texto.font : null;
    }
}
