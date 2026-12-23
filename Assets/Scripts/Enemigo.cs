using UnityEngine;

public class Enemigo : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 3;
    public int vidaActual;

    private Animator animator;
    private bool muerto;
    private bool tieneParametroHerido;
    private bool tieneParametroMuerto;
    private bool tieneTriggerMorir;

    private void Start()
    {
        animator = GetComponent<Animator>();
        vidaActual = vidaMaxima;

        if (animator == null)
        {
            Debug.LogError("Falta Animator en el enemigo.", this);
            return;
        }

        tieneParametroHerido = TieneParametro(
            "Herido",
            AnimatorControllerParameterType.Trigger
        );
        tieneParametroMuerto = TieneParametro(
            "Muerto",
            AnimatorControllerParameterType.Bool
        );
        tieneTriggerMorir = TieneParametro(
            "Morir",
            AnimatorControllerParameterType.Trigger
        );
    }

    public void RecibirDano(int cantidad)
    {
        if (muerto || cantidad <= 0)
            return;

        vidaActual = Mathf.Max(0, vidaActual - cantidad);
        Debug.Log("Vida del enemigo: " + vidaActual);

        if (vidaActual <= 0)
        {
            Morir();
        }
        else if (animator != null && tieneParametroHerido)
        {
            animator.ResetTrigger("Herido");
            animator.SetTrigger("Herido");
        }
    }

    public void DestruirEnemigo()
    {
        Destroy(gameObject);
    }

    private void Morir()
    {
        muerto = true;

        if (animator == null)
            return;

        if (tieneParametroHerido)
            animator.ResetTrigger("Herido");

        if (tieneTriggerMorir)
        {
            animator.ResetTrigger("Morir");
            animator.SetTrigger("Morir");
        }
        else if (tieneParametroMuerto)
        {
            animator.SetBool("Muerto", true);
        }
        else
        {
            Debug.LogWarning(
                "El Animator del enemigo no tiene un parámetro de muerte compatible.",
                this
            );
        }

        Debug.Log("El enemigo ha muerto.");
    }

    private bool TieneParametro(
        string nombre,
        AnimatorControllerParameterType tipo
    )
    {
        foreach (AnimatorControllerParameter parametro in animator.parameters)
        {
            if (parametro.name == nombre && parametro.type == tipo)
                return true;
        }

        return false;
    }
}
