using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuPausa : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MovimientoJugador jugador;
    [SerializeField] private KeyCode teclaPausa = KeyCode.Escape;

    private MenuOpciones menuOpciones;
    private Transform raizCanvas;
    private GameObject panelPausa;
    private Transform contenidoPausa;
    private Button botonContinuar;
    private Button botonOpciones;

    private bool juegoPausado;
    private bool jugadorEstabaActivo;
    private bool audioPausadoAnterior;
    private bool cursorVisibleAnterior;
    private CursorLockMode bloqueoCursorAnterior;
    private float escalaTiempoAnterior;

    private void Awake()
    {
        if (jugador == null)
        {
            jugador = FindFirstObjectByType<MovimientoJugador>();
        }

        menuOpciones = GetComponent<MenuOpciones>();
        if (menuOpciones == null)
        {
            Debug.LogError("Falta el componente MenuOpciones en GestorPausa.");
        }

        CrearInterfaz();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(teclaPausa))
        {
            return;
        }

        if (!juegoPausado)
        {
            PausarJuego();
        }
        else if (menuOpciones != null && menuOpciones.EstaAbierto)
        {
            menuOpciones.Cerrar();
        }
        else
        {
            ContinuarJuego();
        }
    }

    private void CrearInterfaz()
    {
        GameObject objetoCanvas = new GameObject("CanvasPausa", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        raizCanvas = objetoCanvas.transform;

        Canvas canvas = objetoCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler escalador = objetoCanvas.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        if (EventSystem.current == null)
        {
            GameObject objetoEventos = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            objetoEventos.transform.SetParent(raizCanvas, false);
        }

        panelPausa = CrearPanelPantalla(raizCanvas, "PanelPausa");
        contenidoPausa = CrearPanelContenido(panelPausa.transform, "ContenidoPausa", new Vector2(700f, 660f));
        Transform contenido = contenidoPausa;
        CrearTexto(contenido, "PAUSA", 68, new Vector2(0f, 235f), new Vector2(600f, 100f));

        botonContinuar = CrearBoton(contenido, "CONTINUAR", new Vector2(0f, 115f), ContinuarJuego);
        botonOpciones = CrearBoton(contenido, "OPCIONES", new Vector2(0f, 20f), AbrirOpciones);
        CrearBoton(contenido, "MENÚ PRINCIPAL", new Vector2(0f, -75f), VolverAlMenuPrincipal);
        CrearBoton(contenido, "SALIR", new Vector2(0f, -170f), SalirDelJuego);

        panelPausa.SetActive(false);
    }

    private GameObject CrearPanelPantalla(Transform padre, string nombre)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        objeto.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.025f, 0.42f);
        return objeto;
    }

    private Transform CrearPanelContenido(Transform padre, string nombre, Vector2 tamano)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = tamano;

        objeto.GetComponent<Image>().color = new Color(0.055f, 0.045f, 0.04f, 0.88f);
        return objeto.transform;
    }

    private Text CrearTexto(Transform padre, string contenido, int tamanoFuente, Vector2 posicion, Vector2 tamano)
    {
        GameObject objeto = new GameObject("Texto_" + contenido, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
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
        texto.horizontalOverflow = HorizontalWrapMode.Wrap;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        return texto;
    }

    private Button CrearBoton(Transform padre, string etiqueta, Vector2 posicion, UnityEngine.Events.UnityAction accion)
    {
        GameObject objeto = new GameObject("Boton_" + etiqueta, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(540f, 76f);

        Image fondo = objeto.GetComponent<Image>();
        fondo.color = new Color(0.48f, 0.32f, 0.18f, 0.82f);

        Button boton = objeto.GetComponent<Button>();
        boton.targetGraphic = fondo;
        boton.transition = Selectable.Transition.ColorTint;
        ColorBlock colores = boton.colors;
        colores.normalColor = Color.white;
        colores.highlightedColor = new Color(1f, 0.78f, 0.43f, 1f);
        colores.pressedColor = new Color(0.75f, 0.48f, 0.22f, 1f);
        boton.colors = colores;
        boton.onClick.AddListener(accion);

        CrearTexto(objeto.transform, etiqueta, 30, Vector2.zero, new Vector2(524f, 68f));
        return boton;
    }

    private void PausarJuego()
    {
        escalaTiempoAnterior = Time.timeScale;
        audioPausadoAnterior = AudioListener.pause;
        cursorVisibleAnterior = Cursor.visible;
        bloqueoCursorAnterior = Cursor.lockState;

        jugadorEstabaActivo = jugador != null && jugador.enabled;
        if (jugadorEstabaActivo)
        {
            jugador.enabled = false;
        }

        juegoPausado = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        panelPausa.SetActive(true);
        Seleccionar(botonContinuar);
    }

    private void ContinuarJuego()
    {
        RestaurarJuego();
        panelPausa.SetActive(false);
    }

    private void RestaurarJuego()
    {
        Time.timeScale = escalaTiempoAnterior;
        AudioListener.pause = audioPausadoAnterior;

        if (jugador != null)
        {
            jugador.enabled = jugadorEstabaActivo;
        }

        Cursor.visible = cursorVisibleAnterior;
        Cursor.lockState = bloqueoCursorAnterior;
        juegoPausado = false;
    }

    private void AbrirOpciones()
    {
        if (menuOpciones != null)
        {
            contenidoPausa.gameObject.SetActive(false);
            menuOpciones.Mostrar(raizCanvas, VolverAPausa, null);
        }
    }

    private void VolverAPausa()
    {
        contenidoPausa.gameObject.SetActive(true);
        Seleccionar(botonOpciones);
    }

    private void VolverAlMenuPrincipal()
    {
        RestaurarJuego();
        SceneManager.LoadScene("MainMenu");
    }

    private void SalirDelJuego()
    {
        RestaurarJuego();
        Application.Quit();
        Debug.Log("Salir del juego: esta acción solo cierra una compilación.");
    }

    private void Seleccionar(Selectable elemento)
    {
        if (EventSystem.current != null && elemento != null)
        {
            EventSystem.current.SetSelectedGameObject(elemento.gameObject);
        }
    }

    private void OnDestroy()
    {
        if (juegoPausado)
        {
            RestaurarJuego();
        }
    }
}
