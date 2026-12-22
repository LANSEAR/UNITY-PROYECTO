
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MovimientoJugador : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 3f;
    public float velocidadCarrera = 5f;

    [Header("Deslizamiento")]
    public float velocidadSlide = 9f;
    public float alturaDeslizando = 0.10f;

    [Header("Salto")]
    public float fuerzaSalto = 10f;
    public Transform comprobadorSuelo;
    public float radioSuelo = 0.2f;
    public LayerMask capaSuelo;

    [Header("Escalada")]
    public float velocidadEscalada = 1f;
    public float alturaMaximaEscalada = 3f;
    public LayerMask capaMuro;
    public LayerMask capaSuperficieEscalada;
    public float radioDeteccionMuro = 0.35f;
    public float alturaDeteccionMuro = 0.8f;
    public float distanciaDeteccionMuro = 0.35f;
    public float margenBorde = 0.05f;

    [Header("Escaleras")]
    [SerializeField] private float velocidadEscalera = 2f;

    [Header("Ataque")]
    public string estadoAtaqueDerecha = "MainAttack";
    public string estadoAtaqueIzquierda = "LeftAttack1";
    public string estadoAtaque2Derecha = "MainAttack2";
    public string estadoAtaque2Izquierda = "LeftAttack2";

    [Header("Zona de ataque")]
    public Transform puntoAtaque;
    public float radioAtaque = 0.5f;
    public int danoAtaque = 1;
    public LayerMask capaEnemigo;

    [Header("Vida")]
    public int vidaMaxima = 3;
    public int vidaActual;

    [Header("Caída")]
    [SerializeField, Min(0.1f)] private float distanciaCaidaMuerte = 10f;

    private Rigidbody2D rb;
    private Animator animator;
    private CapsuleCollider2D colliderJugador;

    private Vector2 tamanoNormal;
    private Vector2 offsetNormal;
    private Vector2 destinoEscalada;

    private MenuMuerte menuMuerte;
    private Vector3 posicionInicial;

    private float gravedadNormal;
    private float velocidadAnimatorNormal = 1f;
    private float movimientoHorizontal;
    private float direccion = 1f;

    private bool corriendo;
    private bool agachado;
    private bool deslizando;
    private bool enSuelo;
    private bool saltando;
    private bool atacando;
    private bool bloqueando;
    private bool muerto;

    private bool escalando;
    private bool tocandoMuro;

    private readonly Dictionary<Collider2D, Escalera> escalerasPorCollider =
        new Dictionary<Collider2D, Escalera>();
    private Escalera escaleraActual;
    private bool enEscalera;
    private float movimientoVerticalEscalera;
    private bool tieneParametroEscalandoEscalera;
    private Collider2D colliderSuperficieIgnorada;

    private const string nombreParametroEscalandoEscalera = "EscalandoEscalera";

    private bool comboSolicitado;
    private bool segundoAtaque;
    private bool ataqueIniciado;

    private bool golpeAplicado;

    private int hashAtaqueActual;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        colliderJugador = GetComponent<CapsuleCollider2D>();
        menuMuerte = GetComponent<MenuMuerte>();
        posicionInicial = transform.position;

        if (animator != null)
        {
            velocidadAnimatorNormal = animator.speed;

            foreach (AnimatorControllerParameter parametro in animator.parameters)
            {
                if (parametro.name == nombreParametroEscalandoEscalera &&
                    parametro.type == AnimatorControllerParameterType.Bool)
                {
                    tieneParametroEscalandoEscalera = true;
                    break;
                }
            }
        }

        vidaActual = vidaMaxima;

        if (rb != null)
            gravedadNormal = rb.gravityScale;
        else
            Debug.LogError("Falta Rigidbody2D en el jugador.");

        if (animator == null)
            Debug.LogError("Falta Animator en el jugador.");

        if (comprobadorSuelo == null)
            Debug.LogError("Asigna ComprobadorSuelo en el Inspector.");

        if (puntoAtaque == null)
            Debug.LogError("Asigna PuntoAtaque en el Inspector.");

        if (colliderJugador != null)
        {
            tamanoNormal = colliderJugador.size;
            offsetNormal = colliderJugador.offset;
        }
        else
        {
            Debug.LogError("Falta CapsuleCollider2D en el jugador.");
        }
    }

    void Update()
    {
        if (rb == null || animator == null)
            return;

        if (muerto)
            return;

        if (transform.position.y <= posicionInicial.y - distanciaCaidaMuerte)
        {
            Morir();
            return;
        }

        movimientoHorizontal = Input.GetAxisRaw("Horizontal");

        if (movimientoHorizontal < 0)
            direccion = -1f;
        else if (movimientoHorizontal > 0)
            direccion = 1f;

        // Detectar un muro escalable delante del jugador.
        Vector2 origenMuro = new Vector2(
            transform.position.x + direccion * distanciaDeteccionMuro,
            transform.position.y
        );

        Vector2 tamanoDeteccion = new Vector2(
            radioDeteccionMuro * 2f,
            alturaDeteccionMuro
        );

        tocandoMuro = Physics2D.OverlapBox(
            origenMuro,
            tamanoDeteccion,
            0f,
            capaMuro
        );

        // Comprobar el suelo.
        enSuelo = false;

        if (comprobadorSuelo != null)
        {
            enSuelo = Physics2D.OverlapCircle(
                comprobadorSuelo.position,
                radioSuelo,
                capaSuelo
            );
        }

        if (enSuelo && rb.linearVelocity.y <= 0.01f)
            saltando = false;

        // Gestionar la escalada.
        if (escalando)
        {
            animator.SetBool("Escalando", true);
            animator.SetBool("Saltando", false);
            animator.SetBool("EnSuelo", false);
            animator.SetFloat("Velocidad", 0f);

            // Pulsar espacio permite abandonar la escalada.
            if (Input.GetKeyDown(KeyCode.Space))
            {
                TerminarEscalada();
            }

            return;
        }

        // Mientras está en una escalera, la entrada vertical controla el ascenso.
        if (enEscalera)
        {
            bool salirConEspacio = Input.GetKeyDown(KeyCode.Space);
            bool abandonarEscalera =
                Mathf.Abs(movimientoHorizontal) > 0.01f ||
                salirConEspacio ||
                Input.GetMouseButtonDown(0);

            if (abandonarEscalera)
            {
                SalirEscalera();

                if (salirConEspacio)
                    return;
            }
            else
            {
                movimientoVerticalEscalera = Input.GetAxisRaw("Vertical");
                ActualizarAnimacionEscalera(
                    Mathf.Abs(movimientoVerticalEscalera) > 0.01f
                );
                return;
            }
        }

        corriendo =
            (Input.GetKey(KeyCode.LeftShift) ||
             Input.GetKey(KeyCode.RightShift))
            && Mathf.Abs(movimientoHorizontal) > 0;

        agachado = Input.GetKey(KeyCode.S) ||
                   Input.GetKey(KeyCode.DownArrow);

        bloqueando = Input.GetKey(KeyCode.F);
        animator.SetBool("Bloqueando", bloqueando);

        bool controlPulsado =
            Input.GetKey(KeyCode.LeftControl) ||
            Input.GetKey(KeyCode.RightControl);

        deslizando = corriendo && controlPulsado;

        float movimientoVertical = Input.GetAxisRaw("Vertical");

        if (escaleraActual != null &&
            !escalando && !atacando && !bloqueando && !deslizando &&
            !Input.GetMouseButtonDown(0) &&
            Mathf.Abs(movimientoVertical) > 0.01f)
        {
            IniciarEscalera(movimientoVertical);
            return;
        }

        // Reducir el collider durante el deslizamiento.
        if (colliderJugador != null)
        {
            if (deslizando)
            {
                colliderJugador.size = new Vector2(
                    tamanoNormal.x,
                    Mathf.Clamp(
                        alturaDeslizando,
                        0.05f,
                        tamanoNormal.y
                    )
                );
            }
            else
            {
                colliderJugador.size = tamanoNormal;
                colliderJugador.offset = offsetNormal;
            }
        }

        // Si hay un muro escalable delante, Espacio inicia la escalada.
        // Si no hay muro, Espacio conserva el salto normal.
        if (Input.GetKeyDown(KeyCode.Space) &&
            !agachado && !deslizando &&
            !atacando && !bloqueando && !escalando)
        {
            if (tocandoMuro)
            {
                IniciarEscalada();
                return;
            }
            else if (enSuelo)
            {
                saltando = true;

                rb.linearVelocity = new Vector2(
                    rb.linearVelocity.x,
                    fuerzaSalto
                );
            }
        }

        // Ataque y combo.
        if (Input.GetMouseButtonDown(0))
        {
            if (atacando && !segundoAtaque)
            {
                comboSolicitado = true;
                animator.SetBool("Combo", true);
            }
            else if (!atacando && !escalando)
            {
                IniciarAtaque(
                    direccion < 0
                    ? estadoAtaqueIzquierda
                    : estadoAtaqueDerecha
                );
            }
        }

        // Comprobar el final del ataque actual.
        if (atacando)
        {
            AnimatorStateInfo estado =
                animator.GetCurrentAnimatorStateInfo(0);

            if (estado.fullPathHash == hashAtaqueActual)
            {
                ataqueIniciado = true;

                if (estado.normalizedTime >= 1f)
                {
                    if (!segundoAtaque && comboSolicitado)
                    {
                        string siguienteAtaque =
                            direccion < 0
                            ? estadoAtaque2Izquierda
                            : estadoAtaque2Derecha;

                        IniciarSegundoAtaque(siguienteAtaque);
                    }
                    else
                    {
                        TerminarAtaque();
                    }
                }
            }
        }

        animator.SetFloat(
            "Velocidad",
            Mathf.Abs(movimientoHorizontal)
        );

        animator.SetFloat("Direccion", direccion);
        animator.SetBool("Corriendo", corriendo);
        animator.SetBool("Agachado", agachado);
        animator.SetBool("Deslizando", deslizando);
        animator.SetBool("Saltando", saltando);
        animator.SetBool("EnSuelo", enSuelo);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Escalera escalera = other.GetComponentInParent<Escalera>();

        if (escalera != null && !escalerasPorCollider.ContainsKey(other))
        {
            escalerasPorCollider.Add(other, escalera);

            if (escaleraActual == null && !enEscalera)
                escaleraActual = escalera;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!escalerasPorCollider.TryGetValue(other, out Escalera escalera))
            return;

        escalerasPorCollider.Remove(other);

        if (escalera == escaleraActual ||
            (escaleraActual == null && !enEscalera))
        {
            escaleraActual = ObtenerEscaleraEnContacto();

            if (enEscalera && escaleraActual == null)
                SalirEscalera();
        }
    }

    private Escalera ObtenerEscaleraEnContacto()
    {
        foreach (KeyValuePair<Collider2D, Escalera> contacto in escalerasPorCollider)
        {
            if (contacto.Key != null && contacto.Key.enabled &&
                contacto.Value != null && contacto.Value.isActiveAndEnabled)
            {
                return contacto.Value;
            }
        }

        return null;
    }

    private void IniciarEscalera(float movimientoVertical)
    {
        if (rb == null || escaleraActual == null || escalando ||
            atacando || bloqueando || deslizando ||
            Input.GetMouseButtonDown(0))
            return;

        enEscalera = true;
        movimientoVerticalEscalera = movimientoVertical;

        if (colliderJugador != null && escaleraActual.SuperficieSuperior != null)
        {
            colliderSuperficieIgnorada = escaleraActual.SuperficieSuperior;
            Physics2D.IgnoreCollision(colliderJugador, colliderSuperficieIgnorada, true);
        }
        corriendo = false;
        agachado = false;
        deslizando = false;
        saltando = false;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;

        ActualizarAnimacionEscalera(true);
        animator.Play("Base Layer.MainLadderClimb", 0, 0f);
    }

    private void SalirEscalera()
    {
        if (!enEscalera)
            return;

        enEscalera = false;
        movimientoVerticalEscalera = 0f;

        if (colliderJugador != null && colliderSuperficieIgnorada != null)
        {
            Physics2D.IgnoreCollision(colliderJugador, colliderSuperficieIgnorada, false);
            colliderSuperficieIgnorada = null;
        }

        escaleraActual = ObtenerEscaleraEnContacto();

        if (rb != null)
        {
            rb.gravityScale = gravedadNormal;
            rb.linearVelocity = Vector2.zero;
        }

        ActualizarAnimacionEscalera(false);
    }

    private void ActualizarAnimacionEscalera(bool estaEscalando)
    {
        if (animator == null)
            return;

        // Mantener el estado de escalera activo y pausar su pose al soltar el eje vertical.
        if (tieneParametroEscalandoEscalera)
            animator.SetBool(nombreParametroEscalandoEscalera, enEscalera);

        animator.speed = enEscalera && !estaEscalando
            ? 0f
            : velocidadAnimatorNormal;

        animator.SetFloat("Velocidad", 0f);
        animator.SetBool("Corriendo", false);
        animator.SetBool("Agachado", false);
        animator.SetBool("Deslizando", false);
        animator.SetBool("Saltando", false);
        animator.SetBool("EnSuelo", enEscalera || enSuelo);
        animator.SetBool("Bloqueando", false);
        animator.SetBool("Atacando", false);
        animator.SetBool("Combo", false);
    }

    // INICIAR ESCALADA
    void IniciarEscalada()
    {
        if (colliderJugador == null || enEscalera)
            return;

        Bounds limites = colliderJugador.bounds;

        // Detectar el muro a la altura del centro del jugador.
        Vector2 origenMuro = limites.center;

        float distancia = limites.extents.x +
                          distanciaDeteccionMuro + 0.5f;

        RaycastHit2D golpeMuro = Physics2D.Raycast(
            origenMuro,
            Vector2.right * direccion,
            distancia,
            capaMuro
        );

        if (!golpeMuro)
        {
            Debug.Log("No se detecta el muro. Comprueba la capa y la distancia.");
            return;
        }

        Debug.Log("Muro detectado correctamente.");

        // Calcular la posición horizontal del jugador.
        float centroDestinoX = golpeMuro.point.x +
            direccion * (limites.extents.x + margenBorde);

        // Buscar la superficie superior.
        Vector2 origenSuperior = new Vector2(
            centroDestinoX,
            limites.max.y + alturaMaximaEscalada + 0.5f
        );

        RaycastHit2D golpeSuperior = Physics2D.Raycast(
            origenSuperior,
            Vector2.down,
            alturaMaximaEscalada + limites.size.y + 1f,
            capaSuperficieEscalada
        );

        if (!golpeSuperior)
        {
            Debug.Log("No se encuentra la superficie superior.");
            return;
        }

        // Comprobar que la plataforma está dentro
        // de la altura máxima permitida.
        float diferenciaAltura =
            golpeSuperior.point.y - limites.min.y;

        if (diferenciaAltura <= 0 ||
            diferenciaAltura > alturaMaximaEscalada)
        {
            Debug.Log("La plataforma está fuera del alcance.");
            return;
        }

        // Compensar el offset del collider.
        Vector2 offsetMundo = transform.TransformVector(
            colliderJugador.offset
        );

        // Calcular la posición final del jugador.
        destinoEscalada = new Vector2(
            centroDestinoX,
            golpeSuperior.point.y + limites.extents.y
        ) - offsetMundo;

        // Activar la escalada.
        escalando = true;
        saltando = false;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        animator.SetBool("Saltando", false);
        animator.SetBool("Escalando", true);

        animator.Play("Base Layer.Movimiento.MainWallClimb", 0, 0f);

        Debug.Log("Escalada activada.");
    }

    // TERMINAR ESCALADA
    void TerminarEscalada()
    {
        escalando = false;

        if (rb != null)
        {
            rb.gravityScale = gravedadNormal;
            rb.linearVelocity = Vector2.zero;
        }

        if (animator != null)
        {
            animator.SetBool("Escalando", false);
            animator.SetBool("Saltando", false);
            animator.SetBool("EnSuelo", true);

            animator.Play("Base Layer.Movimiento.MainIdle", 0, 0f);
        }
    }

    // INICIAR ATAQUE
    void IniciarAtaque(string nombreEstado)
    {
        int hash = Animator.StringToHash(
            "Base Layer." + nombreEstado
        );

        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning(
                "No se encuentra el estado de ataque: " + nombreEstado
            );
            return;
        }

        atacando = true;
        segundoAtaque = false;
        comboSolicitado = false;
        ataqueIniciado = false;
        golpeAplicado = false;
        hashAtaqueActual = hash;

        animator.SetBool("Atacando", true);
        animator.SetBool("Combo", false);
        animator.Play(hashAtaqueActual, 0, 0f);
    }

    // SEGUNDO ATAQUE
    void IniciarSegundoAtaque(string nombreEstado)
    {
        int hash = Animator.StringToHash(
            "Base Layer." + nombreEstado
        );

        if (!animator.HasState(0, hash))
        {
            Debug.LogWarning(
                "No se encuentra el segundo ataque: " + nombreEstado
            );

            TerminarAtaque();
            return;
        }

        segundoAtaque = true;
        comboSolicitado = false;
        ataqueIniciado = false;
        golpeAplicado = false;
        hashAtaqueActual = hash;

        animator.SetBool("Combo", false);
        animator.Play(hashAtaqueActual, 0, 0f);
    }

    // APLICAR DAÑO AL ENEMIGO
    // Este método se llama desde un Animation Event.
    public void AplicarDanoAtaque()
    {
        if (golpeAplicado || puntoAtaque == null)
            return;

        golpeAplicado = true;

        // Calcular la posición del ataque según la dirección.
        float posicionX = transform.position.x +
            Mathf.Abs(puntoAtaque.localPosition.x) * direccion;

        Vector2 centroAtaque = new Vector2(
            posicionX,
            puntoAtaque.position.y
        );

        Collider2D[] enemigosDetectados = Physics2D.OverlapCircleAll(
            centroAtaque,
            radioAtaque,
            capaEnemigo
        );

        HashSet<Enemigo> enemigosGolpeados = new HashSet<Enemigo>();

        foreach (Collider2D colision in enemigosDetectados)
        {
            Enemigo enemigo = colision.GetComponentInParent<Enemigo>();

            if (enemigo != null && enemigosGolpeados.Add(enemigo))
            {
                enemigo.RecibirDano(danoAtaque);
                Debug.Log("Has golpeado a un enemigo.");
            }
        }
    }

    // TERMINAR ATAQUE
    public void TerminarAtaque()
    {
        atacando = false;
        ataqueIniciado = false;
        comboSolicitado = false;
        segundoAtaque = false;
        golpeAplicado = false;

        animator.SetBool("Atacando", false);
        animator.SetBool("Combo", false);
    }

    // RECIBIR DAÑO
    public void RecibirDano(int cantidad)
    {
        if (cantidad <= 0 || vidaActual <= 0 || muerto)
            return;

        vidaActual = Mathf.Max(0, vidaActual - cantidad);

        Debug.Log("Vida del jugador: " + vidaActual);

        if (vidaActual <= 0)
            Morir();
    }

    // MOSTRAR LA PANTALLA DE MUERTE
    private void Morir()
    {
        muerto = true;
        SalirEscalera();
        escaleraActual = null;
        escalerasPorCollider.Clear();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = gravedadNormal;
        }

        atacando = false;
        escalando = false;
        comboSolicitado = false;
        segundoAtaque = false;
        ataqueIniciado = false;
        golpeAplicado = false;
        bloqueando = false;
        saltando = false;

        if (colliderJugador != null)
        {
            colliderJugador.size = tamanoNormal;
            colliderJugador.offset = offsetNormal;
        }

        if (animator != null)
        {
            animator.SetBool("Atacando", false);
            animator.SetBool("Combo", false);
            animator.SetBool("Bloqueando", false);
            animator.SetBool("Saltando", false);
            animator.SetBool("Deslizando", false);
            animator.SetBool("Escalando", false);
            animator.SetBool("EscalandoEscalera", false);
            animator.SetFloat("Velocidad", 0f);
            animator.SetFloat("Direccion", direccion);
            animator.ResetTrigger("Muerte");
            animator.SetTrigger("Muerte");
        }

        StartCoroutine(EsperarAnimacionMuerte());
    }

    private IEnumerator EsperarAnimacionMuerte()
    {
        string nombreEstado = direccion < 0f
            ? "Base Layer.LeftDeath"
            : "Base Layer.MainDeath";

        float tiempoEspera = 0f;
        while (!animator.GetCurrentAnimatorStateInfo(0).IsName(nombreEstado) && tiempoEspera < 1f)
        {
            tiempoEspera += Time.unscaledDeltaTime;
            yield return null;
        }

        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(nombreEstado))
        {
            Debug.LogWarning("No se pudo iniciar la animación de muerte del jugador.");
            FinalizarMuerte();
            yield break;
        }

        while (animator.GetCurrentAnimatorStateInfo(0).IsName(nombreEstado) &&
               animator.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        FinalizarMuerte();
    }

    private void FinalizarMuerte()
    {
        if (menuMuerte != null)
        {
            menuMuerte.Mostrar();
            return;
        }

        Debug.LogWarning("Falta MenuMuerte en WarriorManRun_0; se reaparecerá automáticamente.");
        ReiniciarJugador();
    }

    private void ReiniciarJugador()
    {
        muerto = false;
        vidaActual = vidaMaxima;
        corriendo = false;
        agachado = false;
        deslizando = false;
        saltando = false;
        atacando = false;
        bloqueando = false;
        escalando = false;
        enEscalera = false;
        escaleraActual = null;
        escalerasPorCollider.Clear();

        if (rb != null)
        {
            rb.position = posicionInicial;
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = gravedadNormal;
        }

        transform.position = posicionInicial;

        if (colliderJugador != null)
        {
            colliderJugador.size = tamanoNormal;
            colliderJugador.offset = offsetNormal;
        }

        if (animator != null)
        {
            animator.speed = velocidadAnimatorNormal;
            animator.ResetTrigger("Muerte");
            animator.SetBool("Atacando", false);
            animator.SetBool("Combo", false);
            animator.SetBool("Bloqueando", false);
            animator.SetBool("Saltando", false);
            animator.SetBool("Deslizando", false);
            animator.SetBool("Escalando", false);
            animator.SetBool("EscalandoEscalera", false);
            animator.SetBool("Corriendo", false);
            animator.SetBool("Agachado", false);
            animator.SetFloat("Velocidad", 0f);
            animator.Play(
                direccion < 0f ? "Base Layer.Movimiento.LeftIdle" : "Base Layer.Movimiento.MainIdle",
                0,
                0f
            );
        }
    }

    // MOVIMIENTO FÍSICO
    void FixedUpdate()
    {
        if (rb == null)
            return;

        if (muerto)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // Movimiento de escalada.
        if (escalando)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;

            Vector2 nuevaPosicion = Vector2.MoveTowards(
                rb.position,
                destinoEscalada,
                velocidadEscalada * Time.fixedDeltaTime
            );

            rb.MovePosition(nuevaPosicion);

            if (Vector2.Distance(nuevaPosicion, destinoEscalada) < 0.02f)
            {
                rb.MovePosition(destinoEscalada);
                TerminarEscalada();
            }

            return;
        }

        if (enEscalera)
        {
            if (escaleraActual == null)
            {
                SalirEscalera();
            }
            else
            {
                rb.gravityScale = 0f;
                rb.linearVelocity = new Vector2(
                    0f,
                    movimientoVerticalEscalera * velocidadEscalera
                );
                return;
            }
        }

        float velocidadActual;

        if (deslizando)
            velocidadActual = velocidadSlide;
        else if (corriendo)
            velocidadActual = velocidadCarrera;
        else
            velocidadActual = velocidad;

        float movimiento = deslizando
            ? direccion
            : movimientoHorizontal;

        if (atacando)
            movimiento = 0f;

        rb.linearVelocity = new Vector2(
            movimiento * velocidadActual,
            rb.linearVelocity.y
        );
    }

    // GIZMOS DE DETECCIÓN
    void OnDrawGizmosSelected()
    {
        if (comprobadorSuelo != null)
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawWireSphere(
                comprobadorSuelo.position,
                radioSuelo
            );
        }

        float direccionGizmo = direccion < 0 ? -1f : 1f;

        Vector2 origenMuro = new Vector2(
            transform.position.x +
                direccionGizmo * distanciaDeteccionMuro,
            transform.position.y
        );

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireCube(
            origenMuro,
            new Vector2(
                radioDeteccionMuro * 2f,
                alturaDeteccionMuro
            )
        );

        // Mostrar la zona de ataque.
        if (puntoAtaque != null)
        {
            float posicionX = transform.position.x +
                Mathf.Abs(puntoAtaque.localPosition.x) * direccion;

            Vector2 centroAtaque = new Vector2(
                posicionX,
                puntoAtaque.position.y
            );

            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(centroAtaque, radioAtaque);
        }
    }
}
