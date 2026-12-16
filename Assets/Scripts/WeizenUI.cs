using TMPro;
using UnityEngine;

public class WeizenUI : MonoBehaviour
{
    public TMP_Text weizenText;

    void OnEnable()
    {
        GameManager.OnWeizenGeaendert += AnzeigeAktualisieren;
    }

    void OnDisable()
    {
        GameManager.OnWeizenGeaendert -= AnzeigeAktualisieren;
    }

    void Start()
    {
        if (GameManager.Instance != null)
        {
            AnzeigeAktualisieren(GameManager.Instance.weizen);
        }
    }

    void AnzeigeAktualisieren(int aktuellesWeizen)
    {
        if (weizenText != null)
        {
            weizenText.text = "x" + aktuellesWeizen;
        }
    }
}