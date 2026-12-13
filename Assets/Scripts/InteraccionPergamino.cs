using UnityEngine;

public class InteraccionPergamino : MonoBehaviour
{
    [SerializeField] private GameObject panelLectura;
    [SerializeField] private KeyCode teclaInteraccion = KeyCode.E;

    private bool jugadorEnRango;

    private void Update()
    {
        if (!jugadorEnRango || !Input.GetKeyDown(teclaInteraccion) || panelLectura == null)
            return;

        panelLectura.SetActive(!panelLectura.activeSelf);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<MovimientoJugador>() != null)
            jugadorEnRango = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<MovimientoJugador>() == null)
            return;

        jugadorEnRango = false;

        if (panelLectura != null)
            panelLectura.SetActive(false);
    }

    private void OnDisable()
    {
        jugadorEnRango = false;

        if (panelLectura != null)
            panelLectura.SetActive(false);
    }
}
