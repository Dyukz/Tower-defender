using System;
using TMPro;
using UnityEngine;

[Serializable]
public class Welle
{
    public GameObject gegnerPrefab;
    public int gegnerProSpawner = 5;
    public float spawnAbstand = 3.5f;
    public int weizenBelohnung = 10;
}

public class WellenManager : MonoBehaviour
{
    public EnemySpawner[] spawner;
    public Welle[] wellen;
    public float pauseZwischenWellen = 5f;

    public TMP_Text wellenText;
    public GameObject victoryPanel;

    private int aktuelleWelleIndex = 0;
    private float pauseTimer = 0f;
    private bool welleLaeuft = false;
    private bool alleWellenGeschafft = false;

    void Start()
    {
        pauseTimer = pauseZwischenWellen;
    }

    void Update()
    {
        if (alleWellenGeschafft)
            return;

        if (GameManager.Instance != null && GameManager.Instance.aktuellerState != GameState.Playing)
            return;

        if (wellen == null || wellen.Length == 0)
            return;

        if (!welleLaeuft)
        {
            pauseTimer -= Time.deltaTime;

            if (wellenText != null)
            {
                int sekunden = Mathf.CeilToInt(pauseTimer);
                wellenText.text = "Welle " + (aktuelleWelleIndex + 1) + " in " + sekunden + "s";
            }

            if (pauseTimer <= 0f)
            {
                NaechsteWelleStarten();
            }
        }
        else
        {
            if (AlleSpawnerFertig() && KeineGegnerMehrDa())
            {
                WelleAbgeschlossen();
            }
        }
    }

    void NaechsteWelleStarten()
    {
        welleLaeuft = true;
        Welle welle = wellen[aktuelleWelleIndex];

        if (wellenText != null)
        {
            wellenText.text = "Welle " + (aktuelleWelleIndex + 1) + " / " + wellen.Length;
        }

        foreach (EnemySpawner s in spawner)
        {
            if (s != null)
            {
                s.WelleStarten(welle.gegnerPrefab, welle.gegnerProSpawner, welle.spawnAbstand);
            }
        }
    }

    void WelleAbgeschlossen()
    {
        welleLaeuft = false;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.WeizenHinzufuegen(wellen[aktuelleWelleIndex].weizenBelohnung);
        }

        aktuelleWelleIndex++;

        if (aktuelleWelleIndex >= wellen.Length)
        {
            alleWellenGeschafft = true;

            if (wellenText != null)
            {
                wellenText.text = "Sieg!";
            }

            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.StateAendern(GameState.Victory);
            }
        }
        else
        {
            pauseTimer = pauseZwischenWellen;
        }
    }

    bool AlleSpawnerFertig()
    {
        foreach (EnemySpawner s in spawner)
        {
            if (s != null && !s.IstFertig)
                return false;
        }
        return true;
    }

    bool KeineGegnerMehrDa()
    {
        return GameObject.FindGameObjectsWithTag("Enemy").Length == 0;
    }
}