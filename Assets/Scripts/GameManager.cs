using System;
using UnityEngine;

public enum GameState
{
    Playing,
    Paused,
    GameOver,
    Victory
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState aktuellerState = GameState.Playing;
    public int weizen = 20;

    public static event Action<GameState> OnStateChanged;
    public static event Action<int> OnWeizenGeaendert;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        StateAendern(GameState.Playing);
        OnWeizenGeaendert?.Invoke(weizen);
    }

    public void StateAendern(GameState neuerState)
    {
        aktuellerState = neuerState;

        switch (neuerState)
        {
            case GameState.Playing:
                Time.timeScale = 1f;
                break;

            case GameState.Paused:
            case GameState.GameOver:
            case GameState.Victory:
                Time.timeScale = 0f;
                break;
        }

        OnStateChanged?.Invoke(neuerState);
    }

    public bool WeizenAusgeben(int betrag)
    {
        if (weizen < betrag)
            return false;

        weizen -= betrag;
        OnWeizenGeaendert?.Invoke(weizen);
        return true;
    }

    public void WeizenHinzufuegen(int betrag)
    {
        weizen += betrag;
        OnWeizenGeaendert?.Invoke(weizen);
    }
}