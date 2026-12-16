using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseHealth : MonoBehaviour
{
    public int baseLeben = 100;
    public int schadenProTick = 5;
    public float schadenIntervall = 3f;

    public GameObject gameOverPanel;

    private Dictionary<GameObject, float> gegnerInBase = new Dictionary<GameObject, float>();
    private bool istGameOver = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && !gegnerInBase.ContainsKey(other.gameObject))
        {
            gegnerInBase.Add(other.gameObject, 0f);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (gegnerInBase.ContainsKey(other.gameObject))
        {
            gegnerInBase.Remove(other.gameObject);
        }
    }

    void Update()
    {
        if (istGameOver) return;

        List<GameObject> aktuelleGegner = new List<GameObject>(gegnerInBase.Keys);

        foreach (GameObject gegner in aktuelleGegner)
        {
            if (gegner == null)
            {
                gegnerInBase.Remove(gegner);
                continue;
            }

            gegnerInBase[gegner] += Time.deltaTime;

            if (gegnerInBase[gegner] >= schadenIntervall)
            {
                SchadenNehmen(schadenProTick);
                gegnerInBase[gegner] = 0f;
            }
        }
    }

    void SchadenNehmen(int schaden)
    {
        if (istGameOver) return;

        baseLeben -= schaden;

        if (baseLeben <= 0)
        {
            GameOverAusloesen();
        }
    }

    void GameOverAusloesen()
    {
        istGameOver = true;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.StateAendern(GameState.GameOver);
        }
        else
        {
            Time.timeScale = 0f;
        }
    }

    public void SpielNeuStarten()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}