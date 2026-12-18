using UnityEngine;
using UnityEngine.AI;

public class GegnerZielAngriff : MonoBehaviour
{
    [Tooltip("Ab welcher Entfernung zum Ziel soll die Maus anhalten und schlagen?")]
    public float angriffsAbstand = 2f;

    private NavMeshAgent agent;
    private Animator animator;
    private bool greiftAn = false;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (greiftAn || agent == null || animator == null)
            return;

        if (!agent.enabled || !agent.isOnNavMesh || agent.pathPending || !agent.hasPath)
            return;

        if (agent.remainingDistance <= angriffsAbstand)
        {
            greiftAn = true;

            Vector3 blickRichtung = agent.destination - transform.position;
            blickRichtung.y = 0f;
            if (blickRichtung.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.LookRotation(blickRichtung);
            }

            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            animator.SetBool("GreiftAn", true);
        }
    }
}