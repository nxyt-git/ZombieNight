using UnityEngine;
using UnityEngine.AI;

public class Health : MonoBehaviour
{
    [Header("Zdrowie")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Śmierć")]
    public float destroyDelay = 3f;

    public bool IsDead { get; private set; }

    void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;

        currentHealth -= amount;
        Debug.Log(name + " HP: " + Mathf.Max(currentHealth, 0f));

        if (currentHealth <= 0f)
            Die();
    }

    void Die()
    {
        IsDead = true;

        ZombieAI ai = GetComponent<ZombieAI>();
        if (ai != null) ai.enabled = false;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.isStopped = true;
            agent.enabled = false;
        }

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        Destroy(gameObject, destroyDelay);
    }
}