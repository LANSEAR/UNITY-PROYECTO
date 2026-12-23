using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Enemigo))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class IAMago : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform jugador;
    [SerializeField, Min(0.1f)] private float rangoDeteccion = 8f;
    [SerializeField, Min(0.1f)] private float diferenciaVerticalMaxima = 1.5f;

    [Header("Movimiento")]
    [SerializeField, Min(0.1f)] private float velocidadMovimiento = 1.5f;
    [SerializeField, Min(0.1f)] private float distanciaPreferida = 1.6f;
    [SerializeField, Min(0.1f)] private float distanciaMinima = 1f;
    [SerializeField] private LayerMask capaSuelo = 1 << 3;
    [SerializeField, Min(0.1f)] private float distanciaComprobacionSuelo = 1.5f;
    [SerializeField, Min(0f)] private float desplazamientoPiesX = 0.29f;
    [SerializeField, Min(0f)] private float alturaRaycastSuelo = 0.2f;

    [Header("Ataque")]
    [SerializeField, Min(0.1f)] private float alcanceAtaque = 2.1f;
    [SerializeField, Min(0f)] private float intervaloAtaques = 1.4f;
    [SerializeField, Min(0f)] private float retrasoDano = 0.2f;
    [SerializeField, Min(0.1f)] private float duracionAtaque = 0.42f;
    [SerializeField, Min(1)] private int danoAtaque = 1;

    private static readonly int hashAtacar = Animator.StringToHash("Atacar");

    private Enemigo enemigo;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool ataqueEnCurso;
    private float siguienteAtaque;

    private void Start()
    {
        enemigo = GetComponent<Enemigo>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (jugador == null)
        {
            GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
            if (objetoJugador != null)
                jugador = objetoJugador.transform;
        }

        if (jugador == null)
        {
            Debug.LogError("No se ha encontrado el jugador para IAMago.", this);
            enabled = false;
            return;
        }

        if (!TieneTriggerAtacar())
        {
            Debug.LogError(
                "El Animator del mago necesita el trigger Atacar.",
                this
            );
            enabled = false;
        }
    }

    private void Update()
    {
        if (jugador == null || enemigo == null || enemigo.vidaActual <= 0)
            return;

        Vector2 diferencia = jugador.position - transform.position;
        float distanciaHorizontal = Mathf.Abs(diferencia.x);
        float distanciaVertical = Mathf.Abs(diferencia.y);

        if (spriteRenderer != null && distanciaHorizontal > 0.01f)
            spriteRenderer.flipX = diferencia.x < 0f;

        if (distanciaHorizontal > rangoDeteccion ||
            distanciaVertical > diferenciaVerticalMaxima)
        {
            return;
        }

        if (ataqueEnCurso)
            return;

        float direccion = Mathf.Sign(diferencia.x);
        float movimiento = 0f;

        if (distanciaHorizontal > distanciaPreferida)
        {
            movimiento = direccion;
        }
        else if (distanciaHorizontal < distanciaMinima)
        {
            movimiento = -direccion;
        }

        if (Mathf.Abs(movimiento) > 0.01f &&
            MoverSobreSuelo(movimiento))
        {
            return;
        }

        if (distanciaHorizontal <= alcanceAtaque &&
            Time.time >= siguienteAtaque)
        {
            StartCoroutine(RealizarAtaque());
        }
    }

    private bool MoverSobreSuelo(float direccion)
    {
        float desplazamiento = direccion * velocidadMovimiento * Time.deltaTime;
        float siguienteX = transform.position.x + desplazamiento;
        float xRaycast = siguienteX + desplazamientoPiesX;

        Vector2 origen = new Vector2(
            xRaycast,
            transform.position.y + alturaRaycastSuelo
        );

        RaycastHit2D suelo = Physics2D.Raycast(
            origen,
            Vector2.down,
            distanciaComprobacionSuelo,
            capaSuelo
        );

        if (suelo.collider == null || suelo.collider.isTrigger)
            return false;

        transform.position += Vector3.right * desplazamiento;
        return true;
    }

    private IEnumerator RealizarAtaque()
    {
        ataqueEnCurso = true;
        siguienteAtaque = Time.time + intervaloAtaques;

        animator.ResetTrigger(hashAtacar);
        animator.SetTrigger(hashAtacar);

        yield return new WaitForSeconds(retrasoDano);

        if (enemigo != null && enemigo.vidaActual > 0 && EnRangoDeAtaque())
        {
            MovimientoJugador movimientoJugador =
                jugador.GetComponent<MovimientoJugador>();

            if (movimientoJugador == null)
                movimientoJugador =
                    jugador.GetComponentInParent<MovimientoJugador>();

            if (movimientoJugador != null)
                movimientoJugador.RecibirDano(danoAtaque);
        }

        float tiempoRestante = Mathf.Max(0f, duracionAtaque - retrasoDano);
        if (tiempoRestante > 0f)
            yield return new WaitForSeconds(tiempoRestante);

        ataqueEnCurso = false;
    }

    private bool EnRangoDeAtaque()
    {
        Vector2 diferencia = jugador.position - transform.position;

        return Mathf.Abs(diferencia.x) <= alcanceAtaque &&
               Mathf.Abs(diferencia.y) <= diferenciaVerticalMaxima;
    }

    private bool TieneTriggerAtacar()
    {
        foreach (AnimatorControllerParameter parametro in animator.parameters)
        {
            if (parametro.name == "Atacar" &&
                parametro.type == AnimatorControllerParameterType.Trigger)
            {
                return true;
            }
        }

        return false;
    }
}
