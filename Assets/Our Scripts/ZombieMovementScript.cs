using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ZombieAI : MonoBehaviour
{
    [Header("Ustawienia")]
    public float detectionRange = 8f;   // od jakiej odległości zombie widzi gracza
    public float loseRange = 15f;        // po jakiej odległości traci gracza (opcjonalnie)
    public float moveSpeed = 3f;
    public float stopDistance = 1.5f;    // zatrzymuje się blisko gracza (później: atak)

    private NavMeshAgent agent;
    private Transform player;
    private bool isChasing;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = moveSpeed;
        agent.stoppingDistance = stopDistance;
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (!isChasing && distance <= detectionRange)
            isChasing = true;
        else if (isChasing && distance > loseRange)
            isChasing = false;

        if (isChasing)
            agent.SetDestination(player.position);
        else if (agent.hasPath)
            agent.ResetPath();   // stoi w miejscu, dopóki gracz się nie zbliży
    }

    // Podgląd zasięgu w edytorze
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRange);
    }
}