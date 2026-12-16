using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private GameObject aktuellesPrefab;
    private int verbleibendeGegner = 0;
    private float spawnAbstand = 3.5f;
    private float timer = 0f;

    public bool IstFertig => verbleibendeGegner <= 0;

    public void WelleStarten(GameObject prefab, int anzahl, float abstand)
    {
        aktuellesPrefab = prefab;
        verbleibendeGegner = anzahl;
        spawnAbstand = abstand;
        timer = 0f;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.aktuellerState != GameState.Playing)
            return;

        if (verbleibendeGegner <= 0 || aktuellesPrefab == null)
            return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Instantiate(aktuellesPrefab, transform.position, Quaternion.identity);
            verbleibendeGegner--;
            timer = spawnAbstand;
        }
    }
}