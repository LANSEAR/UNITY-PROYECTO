using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Enemigo))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class IAEnemigo : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform jugador;
    [SerializeField] private float rangoDeteccion = 5f;
    [SerializeField] private float diferenciaVerticalMaxima = 1.5f;

    [Header("Movimiento y ataque")]
    [SerializeField] private float velocidadMovimiento = 1.5f;
    [SerializeField] private float alcanceAtaque = 1.1f;
    [SerializeField] private int ataquesNormalesAntesDelEspecial = 3;

    private static readonly int hashEnMovimiento = Animator.StringToHash("EnMovimiento");
    private static readonly int hashAtaqueNormal = Animator.StringToHash("AtaqueNormal");
    private static readonly int hashLanzar = Animator.StringToHash("Lanzar");

    private Enemigo enemigo;
    private Rigidbody2D cuerpo;
    private Animator animator;

    [Header("Daño")]
    [SerializeField] private int danoAtaqueNormal = 1;
    [SerializeField] private int danoAtaquePesado = 2;

    private bool persiguiendo;
    private bool realizandoAtaque;
    private bool danoAplicadoEnAtaque;
    private int ataquesNormalesRealizados;

    private void Start()
    {
        enemigo = GetComponent<Enemigo>();
        cuerpo = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (jugador == null)
        {
            Debug.LogError("Asigna el jugador en el componente IAEnemigo.", this);
            enabled = false;
            return;
        }

        if (!TieneParametro("EnMovimiento", AnimatorControllerParameterType.Bool) ||
            !TieneParametro("AtaqueNormal", AnimatorControllerParameterType.Trigger) ||
            !TieneParametro("Lanzar", AnimatorControllerParameterType.Trigger))
        {
            Debug.LogError("Faltan parámetros de IA en el Animator del enemigo.", this);
            enabled = false;
            return;
        }

        animator.SetBool(hashEnMovimiento, false);
    }

    private void Update()
    {
        if (enemigo == null || enemigo.vidaActual <= 0 || jugador == null)
        {
            DetenerMovimiento();
            return;
        }

        Vector2 diferencia = jugador.position - transform.position;
        float distanciaHorizontal = Mathf.Abs(diferencia.x);

        if (distanciaHorizontal > rangoDeteccion ||
            Mathf.Abs(diferencia.y) > diferenciaVerticalMaxima)
        {
            DetenerMovimiento();
            return;
        }

        if (distanciaHorizontal > alcanceAtaque)
        {
            persiguiendo = true;
            animator.SetBool(hashEnMovimiento, true);

            return;
        }

        DetenerMovimiento();

        if (!realizandoAtaque)
            StartCoroutine(RealizarSiguienteAtaque());
    }

    private void FixedUpdate()
    {
        if (!persiguiendo || cuerpo == null || jugador == null)
            return;

        float direccion = Mathf.Sign(jugador.position.x - transform.position.x);
        Vector2 destino = cuerpo.position +
            Vector2.right * direccion * velocidadMovimiento * Time.fixedDeltaTime;

        cuerpo.MovePosition(destino);
    }

    private IEnumerator RealizarSiguienteAtaque()
    {
        realizandoAtaque = true;

        // Espera a que termine la transición desde EnemyWalk, si venía persiguiendo.
        yield return EsperarEstado("EnemyIdle", 2f);

        if (enemigo.vidaActual <= 0)
        {
            realizandoAtaque = false;
            yield break;
        }

        if (ataquesNormalesRealizados >= ataquesNormalesAntesDelEspecial)
        {
            animator.ResetTrigger(hashLanzar);
            animator.SetTrigger(hashLanzar);

            yield return EsperarEstado("Cast", 2f);
            yield return EsperarSalidaEstado("Cast", 2f);
            yield return EsperarEstado("HeavyAttack", 2f);
            danoAplicadoEnAtaque = false;
            yield return EsperarSalidaEstado("HeavyAttack", 2f);

            ataquesNormalesRealizados = 0;
        }
        else
        {
            danoAplicadoEnAtaque = false;
            animator.ResetTrigger(hashAtaqueNormal);
            animator.SetTrigger(hashAtaqueNormal);

            yield return EsperarEstado("Attack_1", 2f);
            yield return EsperarSalidaEstado("Attack_1", 2f);

            ataquesNormalesRealizados++;
        }

        realizandoAtaque = false;
    }

    private IEnumerator EsperarEstado(string nombreEstado, float tiempoMaximo)
    {
        float limite = Time.time + tiempoMaximo;

        while (enemigo.vidaActual > 0 &&
               !animator.GetCurrentAnimatorStateInfo(0).IsName(nombreEstado) &&
               Time.time < limite)
        {
            yield return null;
        }
    }

    private IEnumerator EsperarSalidaEstado(string nombreEstado, float tiempoMaximo)
    {
        float limite = Time.time + tiempoMaximo;

        while (enemigo.vidaActual > 0 &&
               animator.GetCurrentAnimatorStateInfo(0).IsName(nombreEstado) &&
               Time.time < limite)
        {
            yield return null;
        }
    }

    // Estos métodos se asignan como Animation Events en los clips de ataque.
    public void AplicarDanoAtaqueNormal()
    {
        AplicarDanoJugador(danoAtaqueNormal, "Attack_1");
    }

    public void AplicarDanoAtaquePesado()
    {
        AplicarDanoJugador(danoAtaquePesado, "HeavyAttack");
    }

    private void AplicarDanoJugador(int cantidad, string estadoAtaque)
    {
        if (danoAplicadoEnAtaque || enemigo == null || enemigo.vidaActual <= 0 ||
            jugador == null || animator == null)
        {
            return;
        }

        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(estadoAtaque))
            return;

        // El enemigo está orientado hacia la izquierda, donde se acerca el jugador.
        Vector2 diferencia = jugador.position - transform.position;

        if (diferencia.x >= 0f ||
            Mathf.Abs(diferencia.x) > alcanceAtaque + 0.15f ||
            Mathf.Abs(diferencia.y) > diferenciaVerticalMaxima)
        {
            danoAplicadoEnAtaque = true;
            return;
        }

        danoAplicadoEnAtaque = true;

        MovimientoJugador movimientoJugador = jugador.GetComponent<MovimientoJugador>();

        if (movimientoJugador == null)
            movimientoJugador = jugador.GetComponentInParent<MovimientoJugador>();

        if (movimientoJugador != null)
            movimientoJugador.RecibirDano(cantidad);
    }

    private void DetenerMovimiento()
    {
        persiguiendo = false;

        if (animator != null)
            animator.SetBool(hashEnMovimiento, false);
    }

    private bool TieneParametro(string nombre, AnimatorControllerParameterType tipo)
    {
        foreach (AnimatorControllerParameter parametro in animator.parameters)
        {
            if (parametro.name == nombre && parametro.type == tipo)
                return true;
        }

        return false;
    }
}
