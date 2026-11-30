using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MenuOpciones : MonoBehaviour
{
    private const string claveVolumenMusica = "AventuraMedieval_VolumenMusica";
    private const string claveVolumenEfectos = "AventuraMedieval_VolumenEfectos";
    private const string clavePantallaCompleta = "AventuraMedieval_PantallaCompleta";
    private const string claveResolucionAncho = "AventuraMedieval_ResolucionAncho";
    private const string claveResolucionAlto = "AventuraMedieval_ResolucionAlto";

    private GameObject panelOpciones;
    private UnityAction accionVolver;
    private AudioSource audioMusica;
    private Slider sliderMusica;
    private Slider sliderEfectos;
    private Text textoMusica;
    private Text textoEfectos;
    private Text textoResolucion;
    private Toggle togglePantallaCompleta;
    private Text textoPantallaCompleta;
    private readonly List<Vector2Int> resoluciones = new List<Vector2Int>();

    private float volumenMusica;
    private float volumenEfectos;
    private bool pantallaCompleta;
    private int indiceResolucion;

    public bool EstaAbierto
    {
        get { return panelOpciones != null && panelOpciones.activeSelf; }
    }

    private void Awake()
    {
        CargarPreferencias();
        CargarResoluciones();
        AplicarResolucionGuardada();
    }

    public void Mostrar(Transform padre, UnityAction volver, AudioSource fuenteMusica)
    {
        accionVolver = volver;
        audioMusica = fuenteMusica;

        if (panelOpciones == null)
        {
            CrearInterfaz(padre);
        }

        CargarPreferencias();
        CargarResoluciones();
        ActualizarControles();
        panelOpciones.SetActive(true);
        Seleccionar(sliderMusica);
    }

    public void Cerrar()
    {
        if (!EstaAbierto)
        {
            return;
        }

        panelOpciones.SetActive(false);
        UnityAction volver = accionVolver;
        accionVolver = null;

        if (volver != null)
        {
            volver.Invoke();
        }
    }

    private void CrearInterfaz(Transform padre)
    {
        panelOpciones = new GameObject("PanelOpcionesCompartido", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panelOpciones.transform.SetParent(padre, false);

        RectTransform rectPanel = panelOpciones.GetComponent<RectTransform>();
        rectPanel.anchorMin = Vector2.zero;
        rectPanel.anchorMax = Vector2.one;
        rectPanel.offsetMin = Vector2.zero;
        rectPanel.offsetMax = Vector2.zero;
        panelOpciones.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.72f);

        GameObject contenido = new GameObject("ContenidoOpciones", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        contenido.transform.SetParent(panelOpciones.transform, false);
        RectTransform rectContenido = contenido.GetComponent<RectTransform>();
        rectContenido.anchorMin = new Vector2(0.5f, 0.5f);
        rectContenido.anchorMax = new Vector2(0.5f, 0.5f);
        rectContenido.pivot = new Vector2(0.5f, 0.5f);
        rectContenido.anchoredPosition = Vector2.zero;
        rectContenido.sizeDelta = new Vector2(900f, 740f);
        contenido.GetComponent<Image>().color = new Color(0.015f, 0.015f, 0.02f, 0.94f);

        Transform raiz = contenido.transform;
        CrearTexto(raiz, "OPCIONES", 46, new Vector2(0f, 310f), new Vector2(650f, 60f));
        CrearTexto(raiz, "AUDIO", 28, new Vector2(-245f, 235f), new Vector2(260f, 42f), TextAnchor.MiddleLeft);

        CrearTexto(raiz, "Música", 24, new Vector2(-275f, 180f), new Vector2(200f, 42f), TextAnchor.MiddleLeft);
        sliderMusica = CrearSlider(raiz, "SliderMusica", new Vector2(10f, 180f), volumenMusica);
        textoMusica = CrearTexto(raiz, "", 23, new Vector2(285f, 180f), new Vector2(100f, 42f), TextAnchor.MiddleLeft);
        sliderMusica.onValueChanged.AddListener(CambiarVolumenMusica);

        CrearTexto(raiz, "Efectos", 24, new Vector2(-275f, 125f), new Vector2(200f, 42f), TextAnchor.MiddleLeft);
        sliderEfectos = CrearSlider(raiz, "SliderEfectos", new Vector2(10f, 125f), volumenEfectos);
        textoEfectos = CrearTexto(raiz, "", 23, new Vector2(285f, 125f), new Vector2(100f, 42f), TextAnchor.MiddleLeft);
        sliderEfectos.onValueChanged.AddListener(CambiarVolumenEfectos);

        CrearSeparador(raiz, 83f);
        CrearTexto(raiz, "PANTALLA", 28, new Vector2(-245f, 48f), new Vector2(260f, 42f), TextAnchor.MiddleLeft);
        CrearTexto(raiz, "Resolución", 24, new Vector2(-275f, -2f), new Vector2(200f, 42f), TextAnchor.MiddleLeft);
        CrearBoton(raiz, "<", new Vector2(80f, -2f), new Vector2(48f, 42f), ResolucionAnterior);
        textoResolucion = CrearTexto(raiz, "", 22, new Vector2(185f, -2f), new Vector2(160f, 42f));
        CrearBoton(raiz, ">", new Vector2(300f, -2f), new Vector2(48f, 42f), ResolucionSiguiente);

        togglePantallaCompleta = CrearToggle(raiz, new Vector2(-375f, -52f));
        textoPantallaCompleta = CrearTexto(raiz, "Pantalla completa", 24, new Vector2(-135f, -52f), new Vector2(400f, 42f), TextAnchor.MiddleLeft);
        togglePantallaCompleta.onValueChanged.AddListener(CambiarPantallaCompleta);

        CrearSeparador(raiz, -96f);
        CrearTexto(raiz, "CONTROLES", 28, new Vector2(-245f, -132f), new Vector2(260f, 42f), TextAnchor.MiddleLeft);
        CrearTexto(raiz, "Movimiento: A / D", 21, new Vector2(-65f, -180f), new Vector2(620f, 36f), TextAnchor.MiddleLeft);
        CrearTexto(raiz, "Salto: Espacio", 21, new Vector2(-65f, -220f), new Vector2(620f, 36f), TextAnchor.MiddleLeft);
        CrearTexto(raiz, "Ataque: clic izquierdo", 21, new Vector2(-65f, -260f), new Vector2(620f, 36f), TextAnchor.MiddleLeft);
        CrearTexto(raiz, "Bloquear: F", 21, new Vector2(-65f, -300f), new Vector2(620f, 36f), TextAnchor.MiddleLeft);
        CrearBoton(raiz, "[ VOLVER ]", new Vector2(-300f, -337f), new Vector2(190f, 48f), Cerrar);

        ActualizarControles();
        panelOpciones.SetActive(false);
    }

    private void CargarPreferencias()
    {
        volumenMusica = PlayerPrefs.GetFloat(claveVolumenMusica, 0.35f);
        volumenEfectos = PlayerPrefs.GetFloat(claveVolumenEfectos, 1f);
        pantallaCompleta = PlayerPrefs.GetInt(clavePantallaCompleta, Screen.fullScreen ? 1 : 0) == 1;
    }

    private void CargarResoluciones()
    {
        resoluciones.Clear();
        Resolution[] disponibles = Screen.resolutions;

        for (int i = 0; i < disponibles.Length; i++)
        {
            Vector2Int resolucion = new Vector2Int(disponibles[i].width, disponibles[i].height);
            if (!resoluciones.Contains(resolucion))
            {
                resoluciones.Add(resolucion);
            }
        }

        if (resoluciones.Count == 0)
        {
            resoluciones.Add(new Vector2Int(Screen.width, Screen.height));
        }

        int anchoGuardado = PlayerPrefs.GetInt(claveResolucionAncho, Screen.width);
        int altoGuardado = PlayerPrefs.GetInt(claveResolucionAlto, Screen.height);
        indiceResolucion = resoluciones.IndexOf(new Vector2Int(anchoGuardado, altoGuardado));

        if (indiceResolucion < 0)
        {
            resoluciones.Add(new Vector2Int(anchoGuardado, altoGuardado));
            indiceResolucion = resoluciones.Count - 1;
        }
    }

    private void AplicarResolucionGuardada()
    {
        if (!PlayerPrefs.HasKey(claveResolucionAncho) || !PlayerPrefs.HasKey(claveResolucionAlto))
        {
            return;
        }

        int ancho = PlayerPrefs.GetInt(claveResolucionAncho);
        int alto = PlayerPrefs.GetInt(claveResolucionAlto);
        FullScreenMode modo = pantallaCompleta ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(ancho, alto, modo);
    }

    private Slider CrearSlider(Transform padre, string nombre, Vector2 posicion, float valorInicial)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(Slider));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(250f, 30f);

        GameObject fondo = CrearImagen(objeto.transform, "Fondo", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Vector2.zero, Vector2.zero, new Color(0.25f, 0.25f, 0.27f, 1f));
        GameObject areaRelleno = CrearImagen(objeto.transform, "AreaRelleno", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0f));
        GameObject relleno = CrearImagen(areaRelleno.transform, "Relleno", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.72f, 0.62f, 0.42f, 1f));
        GameObject areaControl = new GameObject("AreaControl", typeof(RectTransform));
        areaControl.transform.SetParent(objeto.transform, false);
        RectTransform rectAreaControl = areaControl.GetComponent<RectTransform>();
        rectAreaControl.anchorMin = Vector2.zero;
        rectAreaControl.anchorMax = Vector2.one;
        rectAreaControl.offsetMin = Vector2.zero;
        rectAreaControl.offsetMax = Vector2.zero;

        GameObject control = CrearImagen(areaControl.transform, "Control", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), Vector2.zero, new Vector2(18f, 30f), Color.white);

        Slider slider = objeto.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.wholeNumbers = false;
        slider.direction = Slider.Direction.LeftToRight;
        slider.fillRect = relleno.GetComponent<RectTransform>();
        slider.handleRect = control.GetComponent<RectTransform>();
        slider.targetGraphic = control.GetComponent<Image>();
        slider.SetValueWithoutNotify(valorInicial);

        fondo.GetComponent<Image>().raycastTarget = false;
        areaRelleno.GetComponent<Image>().raycastTarget = false;
        relleno.GetComponent<Image>().raycastTarget = false;
        return slider;
    }

    private GameObject CrearImagen(Transform padre, string nombre, Vector2 anclaMinima, Vector2 anclaMaxima, Vector2 desplazamientoMinimo, Vector2 tamanoODesplazamientoMaximo, Color color)
    {
        GameObject objeto = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = anclaMinima;
        rect.anchorMax = anclaMaxima;
        rect.offsetMin = desplazamientoMinimo;
        rect.offsetMax = tamanoODesplazamientoMaximo;
        objeto.GetComponent<Image>().color = color;
        return objeto;
    }

    private Toggle CrearToggle(Transform padre, Vector2 posicion)
    {
        GameObject objeto = new GameObject("TogglePantallaCompleta", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Toggle));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = new Vector2(30f, 30f);

        Image caja = objeto.GetComponent<Image>();
        caja.color = new Color(0.28f, 0.28f, 0.3f, 1f);

        GameObject marca = CrearImagen(objeto.transform, "Marca", Vector2.zero, Vector2.one, new Vector2(5f, 5f), new Vector2(-5f, -5f), new Color(0.52f, 0.33f, 0.82f, 1f));
        Toggle toggle = objeto.GetComponent<Toggle>();
        toggle.targetGraphic = caja;
        toggle.graphic = marca.GetComponent<Image>();
        toggle.isOn = pantallaCompleta;
        return toggle;
    }

    private Button CrearBoton(Transform padre, string etiqueta, Vector2 posicion, Vector2 tamano, UnityAction accion)
    {
        GameObject objeto = new GameObject("Boton_" + etiqueta.Replace(" ", ""), typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        objeto.transform.SetParent(padre, false);
        RectTransform rect = objeto.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = posicion;
        rect.sizeDelta = tamano;

        Image fondo = objeto.GetComponent<Image>();
        fondo.color = new Color(0.32f, 0.27f, 0.21f, 0.94f);

        Button boton = objeto.GetComponent<Button>();
        boton.targetGraphic = fondo;
        boton.transition = Selectable.Transition.ColorTint;
        ColorBlock colores = boton.colors;
        colores.normalColor = Color.white;
        colores.highlightedColor = new Color(1f, 0.82f, 0.55f, 1f);
        colores.pressedColor = new Color(0.75f, 0.55f, 0.3f, 1f);
        boton.colors = colores;
        boton.onClick.AddListener(accion);

        CrearTexto(objeto.transform, etiqueta, 21, Vector2.zero, new Vector2(tamano.x - 8f, tamano.y - 6f));
        return boton;
    }

    private Text CrearTexto(Transform padre, string texto, int tamanoFuente, Vector2 posicion, Vector2 tamano, TextAnchor alineacion = TextAnchor.MiddleCenter)
    {
        GameObject objeto = new GameObject("Texto_" + texto.Replace(" ", "_"), typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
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

        Text componenteTexto = objeto.GetComponent<Text>();
        componenteTexto.text = texto;
        componenteTexto.font = fuente;
        componenteTexto.fontSize = tamanoFuente;
        componenteTexto.color = new Color(0.9f, 0.88f, 0.84f);
        componenteTexto.alignment = alineacion;
        componenteTexto.horizontalOverflow = HorizontalWrapMode.Wrap;
        componenteTexto.verticalOverflow = VerticalWrapMode.Overflow;
        componenteTexto.raycastTarget = false;
        return componenteTexto;
    }

    private void CrearSeparador(Transform padre, float posicionY)
    {
        GameObject separador = CrearImagen(padre, "Separador", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(0f, -1f), new Vector2(0f, 1f), new Color(0.35f, 0.35f, 0.37f, 0.8f));
        RectTransform rect = separador.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, posicionY);
        rect.sizeDelta = new Vector2(820f, 1f);
        separador.GetComponent<Image>().raycastTarget = false;
    }

    private void CambiarVolumenMusica(float valor)
    {
        volumenMusica = valor;
        PlayerPrefs.SetFloat(claveVolumenMusica, volumenMusica);
        PlayerPrefs.Save();

        if (audioMusica != null)
        {
            audioMusica.volume = volumenMusica;
        }

        ActualizarControles();
    }

    private void CambiarVolumenEfectos(float valor)
    {
        volumenEfectos = valor;
        PlayerPrefs.SetFloat(claveVolumenEfectos, volumenEfectos);
        PlayerPrefs.Save();
        ActualizarControles();
    }

    private void ResolucionAnterior()
    {
        CambiarResolucion(-1);
    }

    private void ResolucionSiguiente()
    {
        CambiarResolucion(1);
    }

    private void CambiarResolucion(int cambio)
    {
        if (resoluciones.Count == 0)
        {
            return;
        }

        indiceResolucion = (indiceResolucion + cambio + resoluciones.Count) % resoluciones.Count;
        AplicarResolucionSeleccionada();
    }

    private void AplicarResolucionSeleccionada()
    {
        Vector2Int resolucion = resoluciones[indiceResolucion];
        PlayerPrefs.SetInt(claveResolucionAncho, resolucion.x);
        PlayerPrefs.SetInt(claveResolucionAlto, resolucion.y);
        PlayerPrefs.Save();

        FullScreenMode modo = pantallaCompleta ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(resolucion.x, resolucion.y, modo);
        ActualizarControles();
    }

    private void CambiarPantallaCompleta(bool activar)
    {
        pantallaCompleta = activar;
        PlayerPrefs.SetInt(clavePantallaCompleta, pantallaCompleta ? 1 : 0);
        PlayerPrefs.Save();

        if (resoluciones.Count > 0)
        {
            AplicarResolucionSeleccionada();
        }
        else
        {
            Screen.fullScreen = pantallaCompleta;
        }

        ActualizarControles();
    }

    private void ActualizarControles()
    {
        if (textoMusica != null)
        {
            textoMusica.text = Mathf.RoundToInt(volumenMusica * 100f) + "%";
        }

        if (textoEfectos != null)
        {
            textoEfectos.text = Mathf.RoundToInt(volumenEfectos * 100f) + "%";
        }

        if (textoResolucion != null && resoluciones.Count > 0)
        {
            Vector2Int resolucion = resoluciones[indiceResolucion];
            textoResolucion.text = resolucion.x + " x " + resolucion.y;
        }

        if (textoPantallaCompleta != null)
        {
            textoPantallaCompleta.color = pantallaCompleta
                ? new Color(0.42f, 0.85f, 0.55f)
                : new Color(0.9f, 0.88f, 0.84f);
        }
    }

    private void Seleccionar(Selectable elemento)
    {
        if (EventSystem.current != null && elemento != null)
        {
            EventSystem.current.SetSelectedGameObject(elemento.gameObject);
        }
    }
}


