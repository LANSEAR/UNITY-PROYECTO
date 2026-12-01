using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuMuerte : MonoBehaviour
{
    [Header("Sonido")]
    [SerializeField] private AudioClip sonidoMuerte;

    private GameObject panelMuerte;
    private AudioSource fuenteAudio;
    private bool mostrado;

    private void Awake()
    {
        fuenteAudio = GetComponent<AudioSource>();

        if (fuenteAudio == null)
        {
            fuenteAudio = gameObject.AddComponent<AudioSource>();
        }

        fuenteAudio.playOnAwake = false;
        fuenteAudio.spatialBlend = 0f;
        fuenteAudio.ignoreListenerPause = true;
    }

    public void Mostrar()
    {
        MostrarResultado(false);
    }

    public void MostrarVictoria()
    {
        MostrarResultado(true);
    }

    private void MostrarResultado(bool victoria)
    {
        if (mostrado)
            return;

        mostrado = true;

        if (!victoria && sonidoMuerte != null)
        {
            float volumen = PlayerPrefs.GetFloat("AventuraMedieval_VolumenEfectos", 1f);
            fuenteAudio.PlayOneShot(sonidoMuerte, Mathf.Clamp01(volumen));
        }
        else if (!victoria)
        {
            Debug.LogWarning("Asigna sci_fi_error.wav en el componente MenuMuerte.");
        }

        MenuPausa menuPausa = FindAnyObjectByType<MenuPausa>();
        if (menuPausa != null)
        {
            menuPausa.enabled = false;
        }

        CrearInterfaz(victoria);
        panelMuerte.SetActive(true);

        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Button botonReaparecer = panelMuerte.GetComponentInChildren<Button>();
        if (EventSystem.current != null && botonReaparecer != null)
        {
            EventSystem.current.SetSelectedGameObject(botonReaparecer.gameObject);
        }
    }

    private void CrearInterfaz(bool victoria)
    {
        if (panelMuerte != null)
            return;

        GameObject objetoCanvas = new GameObject(
            "CanvasMuerte",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster)
        );

        Canvas canvas = objetoCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler escalador = objetoCanvas.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        if (EventSystem.current == null)
        {
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        panelMuerte = CrearImagen(objetoCanvas.transform, "PanelMuerte", new Color(0f, 0f, 0f, 0.72f));
        EstirarAPantalla(panelMuerte.GetComponent<RectTransform>());

        GameObject contenido = CrearImagen(panelMuerte.transform, "ContenidoMuerte", new Color(0.035f, 0.025f, 0.02f, 0.96f));
        RectTransform rectContenido = contenido.GetComponent<RectTransform>();
        rectContenido.anchorMin = new Vector2(0.5f, 0.5f);
        rectContenido.anchorMax = new Vector2(0.5f, 0.5f);
        rectContenido.pivot = new Vector2(0.5f, 0.5f);
        rectContenido.anchoredPosition = Vector2.zero;
        rectContenido.sizeDelta = new Vector2(760f, 460f);

        string titulo = victoria ? "¡HAS GANADO!" : "HAS MUERTO";
        string textoReintento = victoria ? "VOLVER A JUGAR" : "REAPARECER";
        CrearTexto(contenido.transform, titulo, 58, new Vector2(0f, 115f), new Vector2(680f, 100f));
        CrearBoton(contenido.transform, textoReintento, new Vector2(0f, 5f), true, Reaparecer);
        CrearBoton(contenido.transform, "MENÚ PRINCIPAL", new Vector2(0f, -100f), false, VolverAlMenuPrincipal);

        panelMuerte.SetActive(false);
    }

    private GameObject CrearImagen(Transform padre, string nombre, Color color)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objeto.transform.SetParent(padre, false);
        objeto.GetComponent<Image>().color = color;
        return objeto;
    }

    private void EstirarAPantalla(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private void CrearTexto(Transform padre, string contenido, int tamanoFuente, Vector2 posicion, Vector2 tamano)
    {
        GameObject objeto = new GameObject("Texto_" + contenido.Replace(" ", "_"), typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        Font fuente = Resources.Load<Font>("Fonts/boldpixels");
        if (fuente == null)
        {
            fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        Text texto = objeto.GetComponent<Text>();
        texto.text = contenido;
        texto.font = fuente;
        texto.fontSize = tamanoFuente;
        texto.color = new Color(0.93f, 0.83f, 0.70f);
        texto.alignment = TextAnchor.MiddleCenter;
        texto.raycastTarget = false;
    }

    private void CrearBoton(Transform padre, string etiqueta, Vector2 posicion, bool destacado, UnityEngine.Events.UnityAction accion)
    {
        GameObject objeto = new GameObject("Boton_" + etiqueta.Replace(" ", "_"), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(540f, 76f);

        Image fondo = objeto.GetComponent<Image>();
        fondo.color = destacado
            ? new Color(0.72f, 0.48f, 0.20f, 1f)
            : new Color(0.22f, 0.18f, 0.15f, 1f);

        Button boton = objeto.GetComponent<Button>();
        boton.targetGraphic = fondo;
        boton.onClick.AddListener(accion);

        CrearTexto(objeto.transform, etiqueta, 30, Vector2.zero, new Vector2(520f, 68f));
    }

    private void Reaparecer()
    {
        CambiarEscena("PrototypeLevel");
    }

    private void VolverAlMenuPrincipal()
    {
        CambiarEscena("MainMenu");
    }

    private void CambiarEscena(string nombreEscena)
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        SceneManager.LoadScene(nombreEscena);
    }
}
