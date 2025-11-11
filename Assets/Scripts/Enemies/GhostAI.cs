using UnityEngine;

public class GhostAI : MonoBehaviour
{
    [Header("Estadísticas del fantasma")]
    public int maxHealth = 50;
    private int currentHealth;

    [Header("Movimiento y ataque")]
    public float speed = 2f;
    public float attackRange = 1.5f;
    public int damage = 10;
    public float attackCooldown = 1.5f;
    public float detectionRange = 5f;

    private float nextAttackTime = 0f;
    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isDead = false;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (isDead || player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        // Si el jugador está dentro del rango de detección, moverse hacia él
        if (distance <= detectionRange)
        {
            MoveTowardsPlayer();

            // Si está dentro del rango de ataque, atacar
            if (distance <= attackRange && Time.time >= nextAttackTime)
            {
                Attack();
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero; // Quieto si no ve al jugador
        }
    }

    void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * speed, direction.y * speed);

        // Voltear sprite según dirección
        if (direction.x > 0)
            transform.localScale = new Vector3(3, 3, 3);
        else if (direction.x < 0)
            transform.localScale = new Vector3(-3, 3, 3);
    }

    void Attack()
    {
        if (animator != null)
            animator.SetTrigger("Attack");

        // Verificar si el jugador sigue dentro del rango físico
        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= attackRange)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;
        Debug.Log("Fantasma recibió daño, vida restante: " + currentHealth);

        if (animator != null)
            animator.SetTrigger("Hurt");

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.SetTrigger("Die");

        // Desactivar colisión
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 🔹 Notificar al GameManager
        GameManager gm = FindObjectOfType<GameManager>();
        if (gm != null)
            gm.EnemyDefeated();

        // 🔹 Destruir el fantasma después de 1 segundo
        Destroy(gameObject, 1f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
