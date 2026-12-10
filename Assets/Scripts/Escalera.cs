using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class Escalera : MonoBehaviour
{
    [Header("Acceso a plataforma")]
    [SerializeField] private Collider2D superficieSuperior;

    public Collider2D SuperficieSuperior => superficieSuperior;
}
