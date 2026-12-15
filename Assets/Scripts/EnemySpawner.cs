using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject gegnerPrefab;    // Hier kommt gleich dein Gegner-Prefab rein
    public float abstandSekunden = 2f; // Pause zwischen zwei Gegnern
    public int anzahlGegner = 5;       // Wie viele Gegner insgesamt kommen

    private int gespawnteGegner = 0;

    void Start()
    {
        // Startet sofort (0f) und ruft die Funktion alle "abstandSekunden" neu auf
        InvokeRepeating("GegnerSpawnen", 0f, abstandSekunden);
    }

    void GegnerSpawnen()
    {
        if (gespawnteGegner >= anzahlGegner)
        {
            CancelInvoke("GegnerSpawnen"); // Stoppt, wenn alle Gegner da sind
            return;
        }

        // Erstellt eine Kopie vom Gegner genau an der Position vom Spawner
        Instantiate(gegnerPrefab, transform.position, Quaternion.identity);
        gespawnteGegner++;
    }
}