using UnityEngine;
using UnityEngine.AI;

public class GegnerLaufen : MonoBehaviour
{
    public EnemyData daten;

    void Start()
    {
        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        if (daten != null && agent != null)
        {
            agent.speed = daten.geschwindigkeit;
        }

        GameObject ziel = GameObject.Find("Ziel");

        if (ziel != null && agent != null)
        {
            agent.SetDestination(ziel.transform.position);
        }
    }
}