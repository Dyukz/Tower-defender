using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject gegnerPrefab;
    public float abstandSekunden = 2f;
    public int anzahlGegner = 5;

    private int gespawnteGegner = 0;

    void Start()
    {
        InvokeRepeating("GegnerSpawnen", 0f, abstandSekunden);
    }

    void GegnerSpawnen()
    {
        if (GameManager.Instance != null && GameManager.Instance.aktuellerState != GameState.Playing)
            return;

        if (gespawnteGegner >= anzahlGegner)
        {
            CancelInvoke("GegnerSpawnen");
            return;
        }

        Instantiate(gegnerPrefab, transform.position, Quaternion.identity);
        gespawnteGegner++;
    }
}