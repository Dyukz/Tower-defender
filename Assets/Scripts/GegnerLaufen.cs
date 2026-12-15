using UnityEngine;
using UnityEngine.AI; // Wichtig für NavMesh!

public class GegnerLaufen : MonoBehaviour
{
    void Start()
    {
        // Holt die NavMeshAgent-Komponente vom Gegner
        NavMeshAgent agent = GetComponent<NavMeshAgent>();

        // Sucht automatisch das Objekt namens "Ziel" in der Szene
        GameObject ziel = GameObject.Find("Ziel");

        // Sagt dem NavMeshAgent, wo er hinlaufen soll
        if (ziel != null)
        {
            agent.SetDestination(ziel.transform.position);
        }
    }
}