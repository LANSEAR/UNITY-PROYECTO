using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuPausa : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private MovimientoJugador jugador;
    [SerializeField] private KeyCode teclaPausa = KeyCode.Escape;

    private GameObject panelPausa;
    private GameObject panelOpciones;
    private Button botonContinuar;
    private Button botonOpciones;
    private Text textoVolumenMusica;
    private Text textoVolumenEfectos;
    private Text textoPantallaCompleta;

    private bool juegoPausado;
    private bool jugadorEstabaActivo;
    private bool audioPausadoAnterior;
    private bool cursorVisibleAnterior;
    private CursorLockMode bloqueoCursorAnterior;
    private bool pantallaCompleta;

    private float escalaTiempoAnterior;
    private float volumenMusica;
    private float volumenEfectos;

    private const string claveVolumenMusica = "AventuraMedieval_VolumenMusica";
    private const string claveVolumenEfectos = "AventuraMedieval_VolumenEfectos";
    private const string clavePantallaCompleta = "AventuraMedieval_PantallaCompleta";

    private void Awake()
    {
        if (jugador == null)
        {
            jugador = FindFirstObjectByType<MovimientoJugador>();
        }

        volumenMusica = PlayerPrefs.GetFloat(claveVolumenMusica, 1f);
        volumenEfectos = PlayerPrefs.GetFloat(claveVolumenEfectos, 1f);
        pantallaCompleta = PlayerPrefs.GetInt(clavePantallaCompleta, Screen.fullScreen ? 1 : 0) == 1;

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
        else if (panelOpciones.activeSelf)
        {
            VolverAPausa();
        }
        else
        {
            ContinuarJuego();
        }
    }

    private void CrearInterfaz()
    {
        GameObject objetoCanvas = new GameObject("CanvasPausa", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = objetoCanvas.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler escalador = objetoCanvas.GetComponent<CanvasScaler>();
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;

        if (EventSystem.current == null)
        {
            GameObject objetoEventos = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            objetoEventos.transform.SetParent(objetoCanvas.transform, false);
        }

        panelPausa = CrearPanelPantalla(objetoCanvas.transform, "PanelPausa");
        CrearPanelContenido(panelPausa.transform, "ContenidoPausa", new Vector2(700f, 660f));
        CrearTexto(panelPausa.transform.GetChild(0), "PAUSA", 68, new Vector2(0f, 235f), new Vector2(600f, 100f));

        botonContinuar = CrearBoton(panelPausa.transform.GetChild(0), "CONTINUAR", new Vector2(0f, 115f), ContinuarJuego);
        botonOpciones = CrearBoton(panelPausa.transform.GetChild(0), "OPCIONES", new Vector2(0f, 20f), AbrirOpciones);
        CrearBoton(panelPausa.transform.GetChild(0), "MENÚ PRINCIPAL", new Vector2(0f, -75f), VolverAlMenuPrincipal);
        CrearBoton(panelPausa.transform.GetChild(0), "SALIR", new Vector2(0f, -170f), SalirDelJuego);

        panelOpciones = CrearPanelPantalla(objetoCanvas.transform, "PanelOpciones");
        CrearPanelContenido(panelOpciones.transform, "ContenidoOpciones", new Vector2(760f, 660f));
        Transform contenidoOpciones = panelOpciones.transform.GetChild(0);
        CrearTexto(contenidoOpciones, "AJUSTES", 62, new Vector2(0f, 235f), new Vector2(650f, 90f));

        CrearTexto(contenidoOpciones, "VOLUMEN DE MÚSICA", 28, new Vector2(-155f, 115f), new Vector2(350f, 60f), TextAnchor.MiddleLeft);
        CrearBoton(contenidoOpciones, "−", new Vector2(80f, 115f), AjustarVolumenMusicaMenos, new Vector2(72f, 64f));
        textoVolumenMusica = CrearTexto(contenidoOpciones, "", 28, new Vector2(165f, 115f), new Vector2(100f, 60f));
        CrearBoton(contenidoOpciones, "+", new Vector2(250f, 115f), AjustarVolumenMusicaMas, new Vector2(72f, 64f));

        CrearTexto(contenidoOpciones, "VOLUMEN DE EFECTOS", 28, new Vector2(-155f, 25f), new Vector2(350f, 60f), TextAnchor.MiddleLeft);
        CrearBoton(contenidoOpciones, "−", new Vector2(80f, 25f), AjustarVolumenEfectosMenos, new Vector2(72f, 64f));
        textoVolumenEfectos = CrearTexto(contenidoOpciones, "", 28, new Vector2(165f, 25f), new Vector2(100f, 60f));
        CrearBoton(contenidoOpciones, "+", new Vector2(250f, 25f), AjustarVolumenEfectosMas, new Vector2(72f, 64f));

        textoPantallaCompleta = CrearTexto(contenidoOpciones, "", 26, new Vector2(0f, -70f), new Vector2(620f, 65f));
        CrearBoton(contenidoOpciones, "CAMBIAR PANTALLA", new Vector2(0f, -140f), CambiarPantallaCompleta, new Vector2(500f, 68f));
        CrearBoton(contenidoOpciones, "VOLVER", new Vector2(0f, -235f), VolverAPausa);

        ActualizarTextosAjustes();
        panelPausa.SetActive(false);
        panelOpciones.SetActive(false);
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

        Image imagen = objeto.GetComponent<Image>();
        imagen.color = new Color(0.02f, 0.02f, 0.025f, 0.42f);
        return objeto;
    }

    private void CrearPanelContenido(Transform padre, string nombre, Vector2 tamano)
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
    }

    private Text CrearTexto(Transform padre, string contenido, int tamanoFuente, Vector2 posicion, Vector2 tamano, TextAnchor alineacion = TextAnchor.MiddleCenter)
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
        texto.alignment = alineacion;
        texto.horizontalOverflow = HorizontalWrapMode.Wrap;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        return texto;
    }

    private Button CrearBoton(Transform padre, string etiqueta, Vector2 posicion, UnityEngine.Events.UnityAction accion, Vector2? tamanoPersonalizado = null)
    {
        GameObject objeto = new GameObject("Boton_" + etiqueta, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        objeto.transform.SetParent(padre, false);

        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamanoPersonalizado ?? new Vector2(540f, 76f);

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

        CrearTexto(objeto.transform, etiqueta, 30, Vector2.zero, new Vector2(rect.sizeDelta.x - 16f, rect.sizeDelta.y - 8f));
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

        panelOpciones.SetActive(false);
        panelPausa.SetActive(true);
        Seleccionar(botonContinuar);
    }

    private void ContinuarJuego()
    {
        RestaurarJuego();
        panelPausa.SetActive(false);
        panelOpciones.SetActive(false);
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
        panelPausa.SetActive(false);
        panelOpciones.SetActive(true);
        Seleccionar(panelOpciones.GetComponentInChildren<Button>());
    }

    private void VolverAPausa()
    {
        panelOpciones.SetActive(false);
        panelPausa.SetActive(true);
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

    private void AjustarVolumenMusicaMenos()
    {
        volumenMusica = Mathf.Clamp01(volumenMusica - 0.1f);
        PlayerPrefs.SetFloat(claveVolumenMusica, volumenMusica);
        PlayerPrefs.Save();
        ActualizarTextosAjustes();
    }

    private void AjustarVolumenMusicaMas()
    {
        volumenMusica = Mathf.Clamp01(volumenMusica + 0.1f);
        PlayerPrefs.SetFloat(claveVolumenMusica, volumenMusica);
        PlayerPrefs.Save();
        ActualizarTextosAjustes();
    }

    private void AjustarVolumenEfectosMenos()
    {
        volumenEfectos = Mathf.Clamp01(volumenEfectos - 0.1f);
        PlayerPrefs.SetFloat(claveVolumenEfectos, volumenEfectos);
        PlayerPrefs.Save();
        ActualizarTextosAjustes();
    }

    private void AjustarVolumenEfectosMas()
    {
        volumenEfectos = Mathf.Clamp01(volumenEfectos + 0.1f);
        PlayerPrefs.SetFloat(claveVolumenEfectos, volumenEfectos);
        PlayerPrefs.Save();
        ActualizarTextosAjustes();
    }

    private void CambiarPantallaCompleta()
    {
        pantallaCompleta = !pantallaCompleta;
        Screen.fullScreen = pantallaCompleta;
        PlayerPrefs.SetInt(clavePantallaCompleta, pantallaCompleta ? 1 : 0);
        PlayerPrefs.Save();
        ActualizarTextosAjustes();
    }

    private void ActualizarTextosAjustes()
    {
        if (textoVolumenMusica != null)
        {
            textoVolumenMusica.text = Mathf.RoundToInt(volumenMusica * 100f) + "%";
        }

        if (textoVolumenEfectos != null)
        {
            textoVolumenEfectos.text = Mathf.RoundToInt(volumenEfectos * 100f) + "%";
        }

        if (textoPantallaCompleta != null)
        {
            textoPantallaCompleta.text = "PANTALLA COMPLETA: " + (pantallaCompleta ? "SÍ" : "NO");
        }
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
