using UnityEngine;

public class CaballeroAttack : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 0.3f;
    public int attackDamage = 25;
    public LayerMask enemyLayers;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Cambia esto para usar click izquierdo (botón 0)
        if (Input.GetMouseButtonDown(0))
        {
            Attack();
        }
    }

    void Attack()
    {
        // Activar la animación de ataque
        animator.SetTrigger("Attack");

        // Detectar enemigos en el rango
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            Debug.Log("Golpeó a " + enemy.name);
            enemy.GetComponent<EnemyHealth>()?.TakeDamage(attackDamage);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
