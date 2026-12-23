using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class CofreInteractivo : MonoBehaviour
{
    [Header("Apertura")]
    [SerializeField] private Sprite[] framesApertura;
    [SerializeField, Min(1f)] private float framesPorSegundo = 10f;

    [Header("Recompensas")]
    [SerializeField] private Sprite spriteEspada;
    [SerializeField] private Sprite spriteManzana;
    [SerializeField] private GameObject pergamino;
    [SerializeField, Min(0.1f)] private float separacionRecompensas = 0.25f;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D zonaInteraccion;
    private bool jugadorEnRango;
    private bool abierto;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        zonaInteraccion = GetComponent<BoxCollider2D>();

        if (zonaInteraccion != null)
            zonaInteraccion.isTrigger = true;

        if (pergamino != null)
            pergamino.SetActive(false);

        if (framesApertura != null && framesApertura.Length > 0 &&
            spriteRenderer != null)
        {
            spriteRenderer.sprite = framesApertura[0];
        }
    }

    private void Update()
    {
        if (jugadorEnRango && !abierto && Input.GetKeyDown(KeyCode.E))
            Abrir();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<MovimientoJugador>() != null)
            jugadorEnRango = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<MovimientoJugador>() != null)
            jugadorEnRango = false;
    }

    private void Abrir()
    {
        abierto = true;
        StartCoroutine(AbrirYSoltarRecompensas());
    }

    private IEnumerator AbrirYSoltarRecompensas()
    {
        if (framesApertura != null && framesApertura.Length > 1)
        {
            float espera = 1f / framesPorSegundo;

            for (int i = 1; i < framesApertura.Length; i++)
            {
                if (framesApertura[i] != null)
                    spriteRenderer.sprite = framesApertura[i];

                yield return new WaitForSeconds(espera);
            }
        }

        SoltarRecompensas();
    }

    private void SoltarRecompensas()
    {
        Bounds limites = spriteRenderer.bounds;
        Vector3 puntoSalida = new Vector3(
            limites.center.x,
            limites.min.y + 0.09f,
            transform.position.z
        );

        if (spriteEspada != null)
        {
            CrearRecompensa(
                "BoosterEspadaCofre",
                spriteEspada,
                TipoObjetoRecogible.Espada,
                puntoSalida + Vector3.left * separacionRecompensas
            );
        }

        if (spriteManzana != null)
        {
            CrearRecompensa(
                "BoosterManzanaCofre",
                spriteManzana,
                TipoObjetoRecogible.Manzana,
                puntoSalida + Vector3.right * separacionRecompensas
            );
        }

        if (pergamino != null)
            pergamino.SetActive(true);
    }

    private void CrearRecompensa(
        string nombre,
        Sprite sprite,
        TipoObjetoRecogible tipo,
        Vector3 posicion
    )
    {
        GameObject objeto = new GameObject(nombre);
        objeto.transform.position = posicion;

        SpriteRenderer rendererObjeto = objeto.AddComponent<SpriteRenderer>();
        rendererObjeto.sprite = sprite;
        rendererObjeto.sortingOrder = spriteRenderer.sortingOrder + 1;

        BoxCollider2D colliderObjeto = objeto.AddComponent<BoxCollider2D>();
        colliderObjeto.isTrigger = true;
        colliderObjeto.size = new Vector2(0.6f, 0.6f);

        ObjetoRecogible recogible = objeto.AddComponent<ObjetoRecogible>();
        recogible.Configurar(tipo, 1);
    }
}
