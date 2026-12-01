
using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 3;
    public int vidaActual;

    private Animator animator;
    private MenuMuerte menuMuerte;
    private bool muerto;
    private bool tieneParametroHerido;

    void Start()
    {
        animator = GetComponent<Animator>();
        menuMuerte = FindAnyObjectByType<MenuMuerte>();

        if (animator != null)
        {
            foreach (AnimatorControllerParameter parametro in animator.parameters)
            {
                if (parametro.name == "Herido" && parametro.type == AnimatorControllerParameterType.Trigger)
                {
                    tieneParametroHerido = true;
                    break;
                }
            }

            if (!tieneParametroHerido)
            {
                Debug.LogWarning("Falta el trigger Herido en el Animator del enemigo.");
            }
        }

        vidaActual = vidaMaxima;

        if (animator == null)
        {
            Debug.LogError("Falta Animator en el enemigo.");
        }
    }

    // RECIBIR DAÑO
    public void RecibirDano(int cantidad)
    {
        if (muerto || cantidad <= 0)
            return;

        vidaActual -= cantidad;

        Debug.Log("Vida del enemigo: " + vidaActual);

        if (vidaActual <= 0)
        {
            Morir();
        }
        else if (tieneParametroHerido)
        {
            animator.ResetTrigger("Herido");
            animator.SetTrigger("Herido");
        }
    }

    public void DestruirEnemigo()
    {
        if (muerto)
        {
            if (menuMuerte != null)
            {
                menuMuerte.MostrarVictoria();
            }
            else
            {
                Debug.LogWarning("No se encontró MenuMuerte para mostrar la pantalla de victoria.");
            }
        }

        Destroy(gameObject);
    }
    // MORIR
    void Morir()
    {
        muerto = true;

        if (animator != null)
        {
            if (tieneParametroHerido)
            {
                animator.ResetTrigger("Herido");
            }

            animator.SetBool("Muerto", true);
        }

        Debug.Log("El enemigo ha muerto.");
    }
}
