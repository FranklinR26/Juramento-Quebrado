using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    private GhostAI ghostAI;

    void Start()
    {
        currentHealth = maxHealth;
        ghostAI = GetComponent<GhostAI>();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log($"{name} recibió daño. Vida restante: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log($"{name} ha muerto!");
        if (ghostAI != null)
            ghostAI.Die();
    }
}
