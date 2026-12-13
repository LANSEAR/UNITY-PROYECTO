using UnityEngine;

public enum TipoObjetoRecogible
{
    Espada,
    Manzana
}

public class ObjetoRecogible : MonoBehaviour
{
    [SerializeField] private TipoObjetoRecogible tipo;
    [SerializeField, Min(1)] private int cantidad = 1;

    private bool recogido;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (recogido)
            return;

        MovimientoJugador jugador = other.GetComponentInParent<MovimientoJugador>();

        if (jugador == null)
            return;

        if (tipo == TipoObjetoRecogible.Espada)
        {
            jugador.danoAtaque *= 2;
            recogido = true;
            Destroy(gameObject);
            return;
        }

        if (jugador.vidaActual >= jugador.vidaMaxima)
            return;

        jugador.vidaActual = Mathf.Min(
            jugador.vidaMaxima,
            jugador.vidaActual + cantidad
        );

        recogido = true;
        Destroy(gameObject);
    }
}
