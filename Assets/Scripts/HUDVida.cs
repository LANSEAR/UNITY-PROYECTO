using UnityEngine;
using UnityEngine.UI;

public class HUDVida : MonoBehaviour
{
    [Header("Barras")]
    [SerializeField] private GameObject barraJugador;
    [SerializeField] private GameObject barraEnemigo;
    [SerializeField] private Sprite[] estadosBarra = new Sprite[9];

    [Header("Personajes")]
    [SerializeField] private GameObject objetoJugador;
    [SerializeField] private GameObject objetoEnemigo;

    private Image imagenJugador;
    private Image imagenEnemigo;
    private MovimientoJugador movimientoJugador;
    private Enemigo controladorEnemigo;

    private void Awake()
    {
        if (barraJugador != null)
            imagenJugador = barraJugador.GetComponent<Image>();

        if (barraEnemigo != null)
            imagenEnemigo = barraEnemigo.GetComponent<Image>();

        if (objetoJugador != null)
            movimientoJugador = objetoJugador.GetComponent<MovimientoJugador>();

        if (objetoEnemigo != null)
            controladorEnemigo = objetoEnemigo.GetComponent<Enemigo>();
    }

    private void Update()
    {
        if (movimientoJugador != null)
            ActualizarBarra(imagenJugador, movimientoJugador.vidaActual, movimientoJugador.vidaMaxima);

        if (controladorEnemigo != null)
            ActualizarBarra(imagenEnemigo, controladorEnemigo.vidaActual, controladorEnemigo.vidaMaxima);
    }

    private void ActualizarBarra(Image imagen, int vidaActual, int vidaMaxima)
    {
        if (imagen == null || estadosBarra == null || estadosBarra.Length == 0 || vidaMaxima <= 0)
            return;

        float porcentajeVida = Mathf.Clamp01((float)vidaActual / vidaMaxima);
        int indice = Mathf.RoundToInt((1f - porcentajeVida) * (estadosBarra.Length - 1));

        if (estadosBarra[indice] != null)
            imagen.sprite = estadosBarra[indice];
    }
}
