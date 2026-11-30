using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuPrincipal : MonoBehaviour
{
    private Text mensaje;
    private MenuOpciones menuOpciones;
    private AudioSource audioMusica;
    private Transform raizCanvas;
    private Button botonJugar;

    private void Awake()
    {
        ConfigurarMusica();
        ConstruirMenu();
    }

    private void ConfigurarMusica()
    {
        audioMusica = GetComponent<AudioSource>();
        if (audioMusica == null)
        {
            audioMusica = gameObject.AddComponent<AudioSource>();
        }

        AudioClip pista = Resources.Load<AudioClip>("Music/ClementPanchout_TheYoungPriest");
        if (pista == null)
        {
            Debug.LogError("No se encontró la música del menú en Resources/Music.");
            return;
        }

        audioMusica.clip = pista;
        audioMusica.loop = true;
        audioMusica.playOnAwake = false;
        audioMusica.spatialBlend = 0f;
        audioMusica.volume = PlayerPrefs.GetFloat("AventuraMedieval_VolumenMusica", audioMusica.volume);
        audioMusica.Play();
    }
    private void ConstruirMenu()
    {
        GameObject objetoCanvas = new GameObject("CanvasMenu", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        raizCanvas = objetoCanvas.transform;
        menuOpciones = GetComponent<MenuOpciones>();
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

        Texture2D fondo = Resources.Load<Texture2D>("UI/fondoMenu");
        RawImage imagenFondo = CrearRawImage(objetoCanvas.transform, "Fondo");
        imagenFondo.texture = fondo;
        imagenFondo.uvRect = new Rect(0f, 0.078f, 1f, 0.844f);
        imagenFondo.color = fondo == null ? new Color(0.08f, 0.08f, 0.1f, 1f) : Color.white;
        CrearPanel(objetoCanvas.transform, "SombraPanelIzquierdo", new Vector2(0f, 0f), new Vector2(0.48f, 1f), new Color(0.025f, 0.02f, 0.025f, 0.28f));

        Font fuente = Resources.Load<Font>("Fonts/boldpixels");
        if (fuente == null)
        {
            fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        CrearTexto(objetoCanvas.transform, "AVENTURA\nMEDIEVAL", 78, new Color(0.93f, 0.82f, 0.66f), fuente, new Vector2(90f, 260f), new Vector2(650f, 185f), TextAnchor.MiddleCenter);

        botonJugar = CrearBoton(objetoCanvas.transform, "JUGAR", new Vector2(95f, 65f), fuente, IniciarJuego);
        CrearBoton(objetoCanvas.transform, "OPCIONES", new Vector2(95f, -55f), fuente, AbrirOpciones);
        CrearBoton(objetoCanvas.transform, "CRÉDITOS", new Vector2(95f, -175f), fuente, MostrarPendiente);
        CrearBoton(objetoCanvas.transform, "SALIR", new Vector2(95f, -295f), fuente, SalirDelJuego);
        mensaje = CrearTexto(objetoCanvas.transform, "", 24, new Color(0.94f, 0.79f, 0.52f), fuente, new Vector2(95f, -420f), new Vector2(650f, 55f), TextAnchor.MiddleCenter);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(botonJugar.gameObject);
        }
    }

    private RawImage CrearRawImage(Transform padre, string nombre)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return objeto.GetComponent<RawImage>();
    }

    private Image CrearPanel(Transform padre, string nombre, Vector2 anclaMinima, Vector2 anclaMaxima, Color color)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = anclaMinima;
        rect.anchorMax = anclaMaxima;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image imagen = objeto.GetComponent<Image>();
        imagen.color = color;
        imagen.raycastTarget = false;
        return imagen;
    }

    private Text CrearTexto(Transform padre, string contenido, int tamanoFuente, Color color, Font fuente, Vector2 posicion, Vector2 tamano, TextAnchor alineacion)
    {
        GameObject objeto = new GameObject("Texto_" + contenido.Replace("\n", "_"), typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        Text texto = objeto.GetComponent<Text>();
        texto.text = contenido;
        texto.font = fuente;
        texto.fontSize = tamanoFuente;
        texto.color = color;
        texto.alignment = alineacion;
        texto.horizontalOverflow = HorizontalWrapMode.Wrap;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        return texto;
    }

    private Button CrearBoton(Transform padre, string etiqueta, Vector2 posicion, Font fuente, UnityEngine.Events.UnityAction accion)
    {
        GameObject objeto = new GameObject("Boton_" + etiqueta, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(640f, 88f);

        Image fondo = objeto.GetComponent<Image>();
        fondo.color = new Color(0.58f, 0.39f, 0.20f, 0.95f);

        Button boton = objeto.GetComponent<Button>();
        boton.targetGraphic = fondo;
        boton.transition = Selectable.Transition.ColorTint;
        ColorBlock colores = boton.colors;
        colores.normalColor = Color.white;
        colores.highlightedColor = new Color(1f, 0.78f, 0.43f, 1f);
        colores.pressedColor = new Color(0.75f, 0.48f, 0.22f, 1f);
        colores.selectedColor = new Color(1f, 0.9f, 0.68f, 1f);
        boton.colors = colores;
        boton.onClick.AddListener(accion);

        Image interior = CrearPanel(objeto.transform, "InteriorOscuro", Vector2.zero, Vector2.one, new Color(0.10f, 0.085f, 0.08f, 0.96f));
        interior.rectTransform.offsetMin = new Vector2(4f, 4f);
        interior.rectTransform.offsetMax = new Vector2(-4f, -4f);
        CrearTexto(objeto.transform, etiqueta, 36, new Color(0.93f, 0.83f, 0.70f), fuente, Vector2.zero, new Vector2(620f, 78f), TextAnchor.MiddleCenter);
        return boton;
    }

    private void IniciarJuego()
    {
        SceneManager.LoadScene("PrototypeLevel");
    }

    private void AbrirOpciones()
    {
        if (menuOpciones != null)
        {
            menuOpciones.Mostrar(raizCanvas, SeleccionarJugar, audioMusica);
        }
    }

    private void SeleccionarJugar()
    {
        if (EventSystem.current != null && botonJugar != null)
        {
            EventSystem.current.SetSelectedGameObject(botonJugar.gameObject);
        }
    }

    private void MostrarPendiente()
    {
        if (mensaje != null)
        {
            mensaje.text = "SUBMENÚ EN DESARROLLO";
        }
    }

    private void SalirDelJuego()
    {
        Application.Quit();
        Debug.Log("Salir del juego: esta acción solo cierra una compilación.");
    }
}





