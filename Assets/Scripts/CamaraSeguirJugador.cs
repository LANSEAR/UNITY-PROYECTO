using UnityEngine;

public class CamaraSeguirJugador : MonoBehaviour
{
    [SerializeField] private Transform jugador;
    [SerializeField] private Vector3 desplazamiento = new Vector3(2f, 0f, -10f);
    [SerializeField] private float suavizado = 0.15f;

    private Vector3 velocidad;

    private void LateUpdate()
    {
        if (jugador == null)
            return;

        Vector3 posicionObjetivo = jugador.position + desplazamiento;
        transform.position = Vector3.SmoothDamp(
            transform.position,
            posicionObjetivo,
            ref velocidad,
            suavizado
        );
    }
}
