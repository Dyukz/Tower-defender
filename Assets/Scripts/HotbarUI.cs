using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class HotbarSlot
{
    public Button button;
    public Image hintergrund;
    public TMP_Text kostenText;
}

public class HotbarUI : MonoBehaviour
{
    public Towerplace towerplace;
    public HotbarSlot[] slots;

    public Color normalFarbe = new Color(0.45f, 0.32f, 0.2f, 1f);
    public Color aktivFarbe = new Color(0.85f, 0.65f, 0.2f, 1f);
    public Color zuTeuerFarbe = new Color(0.3f, 0.25f, 0.2f, 0.65f);
    public Color kostenOkFarbe = Color.white;
    public Color kostenZuTeuerFarbe = new Color(1f, 0.35f, 0.35f, 1f);
    public float aktivGroesse = 1.1f;

    private int aktuellerIndex = -1;
    private int aktuellesWeizen = 0;

    void OnEnable()
    {
        Towerplace.OnAuswahlGeaendert += AuswahlGeaendert;
        GameManager.OnWeizenGeaendert += WeizenGeaendert;
    }

    void OnDisable()
    {
        Towerplace.OnAuswahlGeaendert -= AuswahlGeaendert;
        GameManager.OnWeizenGeaendert -= WeizenGeaendert;
    }

    void Start()
    {
        if (slots != null)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                int slotIndex = i;
                if (slots[i].button != null)
                {
                    slots[i].button.onClick.AddListener(() =>
                    {
                        if (towerplace != null)
                        {
                            towerplace.SlotUmschalten(slotIndex);
                        }
                    });
                }
            }
        }

        if (GameManager.Instance != null)
        {
            aktuellesWeizen = GameManager.Instance.weizen;
        }

        if (towerplace != null)
        {
            aktuellerIndex = towerplace.AusgewaehlterIndex;
        }

        AlleSlotsAktualisieren();
    }

    void AuswahlGeaendert(int neuerIndex)
    {
        aktuellerIndex = neuerIndex;
        AlleSlotsAktualisieren();
    }

    void WeizenGeaendert(int neuesWeizen)
    {
        aktuellesWeizen = neuesWeizen;
        AlleSlotsAktualisieren();
    }

    void AlleSlotsAktualisieren()
    {
        if (slots == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            bool istAktiv = (i == aktuellerIndex);
            bool hatTurm = towerplace != null && towerplace.tuerme != null && i < towerplace.tuerme.Length && towerplace.tuerme[i] != null;
            int kosten = hatTurm ? towerplace.GetTurmKosten(i) : 0;
            bool kannKaufen = hatTurm && aktuellesWeizen >= kosten;

            if (slots[i].kostenText != null)
            {
                slots[i].kostenText.text = hatTurm ? kosten.ToString() : "-";
                slots[i].kostenText.color = kannKaufen ? kostenOkFarbe : kostenZuTeuerFarbe;
            }

            if (slots[i].hintergrund != null)
            {
                if (istAktiv)
                    slots[i].hintergrund.color = aktivFarbe;
                else if (!kannKaufen)
                    slots[i].hintergrund.color = zuTeuerFarbe;
                else
                    slots[i].hintergrund.color = normalFarbe;
            }

            if (slots[i].button != null)
            {
                slots[i].button.transform.localScale = istAktiv ? Vector3.one * aktivGroesse : Vector3.one;
            }
        }
    }
}