using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    public Towerplace towerplace;
    public GameObject upgradePanel;
    public TMP_Text nameText;
    public TMP_Text statsText;
    public Button upgradeButton;
    public TMP_Text upgradeButtonText;
    public Button schliessenButton;

    public Color kostenOkFarbe = Color.white;
    public Color kostenZuTeuerFarbe = new Color(1f, 0.35f, 0.35f, 1f);

    private TowerShoot aktuellerTurm;

    void OnEnable()
    {
        Towerplace.OnTurmAusgewaehlt += TurmAusgewaehlt;
        GameManager.OnWeizenGeaendert += WeizenGeaendert;
        GameManager.OnStateChanged += ZustandGeaendert;
    }

    void OnDisable()
    {
        Towerplace.OnTurmAusgewaehlt -= TurmAusgewaehlt;
        GameManager.OnWeizenGeaendert -= WeizenGeaendert;
        GameManager.OnStateChanged -= ZustandGeaendert;
    }

    void Start()
    {
        if (upgradeButton != null)
        {
            upgradeButton.onClick.AddListener(UpgradeButtonGeklickt);
        }

        if (schliessenButton != null)
        {
            schliessenButton.onClick.AddListener(Schliessen);
        }

        if (towerplace != null)
        {
            aktuellerTurm = towerplace.AusgewaehlterTurm;
        }

        AnzeigeAktualisieren();
    }

    void TurmAusgewaehlt(TowerShoot turm)
    {
        aktuellerTurm = turm;
        AnzeigeAktualisieren();
    }

    void WeizenGeaendert(int neuesWeizen)
    {
        if (aktuellerTurm != null)
        {
            AnzeigeAktualisieren();
        }
    }

    void ZustandGeaendert(GameState neuerState)
    {
        if (neuerState != GameState.Playing)
        {
            Schliessen();
        }
    }

    void UpgradeButtonGeklickt()
    {
        if (aktuellerTurm == null)
            return;

        if (aktuellerTurm.UpgradeKaufen())
        {
            AnzeigeAktualisieren();
        }
    }

    public void Schliessen()
    {
        if (towerplace != null)
        {
            towerplace.TurmAuswahlSetzen(null);
        }
        else
        {
            aktuellerTurm = null;
            AnzeigeAktualisieren();
        }
    }

    void AnzeigeAktualisieren()
    {
        if (upgradePanel == null)
            return;

        if (aktuellerTurm == null || aktuellerTurm.daten == null)
        {
            upgradePanel.SetActive(false);
            return;
        }

        upgradePanel.SetActive(true);
        TowerData daten = aktuellerTurm.daten;

        if (nameText != null)
        {
            nameText.text = aktuellerTurm.IstUpgraded ? daten.towerName + " (MAX)" : daten.towerName;
        }

        if (statsText != null)
        {
            if (aktuellerTurm.IstUpgraded)
            {
                statsText.text =
                    "Schaden: " + aktuellerTurm.AktuellerSchaden + "\n" +
                    "Tempo: " + aktuellerTurm.AktuelleSchuesseProSekunde.ToString("0.#") + "/s\n" +
                    "Reichweite: " + aktuellerTurm.AktuelleReichweite.ToString("0.#");
            }
            else
            {
                statsText.text =
                    "Schaden: " + aktuellerTurm.AktuellerSchaden + " → " + daten.upgradeSchaden + "\n" +
                    "Tempo: " + aktuellerTurm.AktuelleSchuesseProSekunde.ToString("0.#") + " → " + daten.upgradeSchuesseProSekunde.ToString("0.#") + "/s\n" +
                    "Reichweite: " + aktuellerTurm.AktuelleReichweite.ToString("0.#") + " → " + daten.upgradeReichweite.ToString("0.#");
            }
        }

        if (upgradeButton != null)
        {
            if (aktuellerTurm.IstUpgraded)
            {
                upgradeButton.interactable = false;
                if (upgradeButtonText != null)
                {
                    upgradeButtonText.text = "MAX";
                    upgradeButtonText.color = kostenOkFarbe;
                }
            }
            else
            {
                int aktuellesWeizen = GameManager.Instance != null ? GameManager.Instance.weizen : 0;
                bool genugWeizen = aktuellesWeizen >= daten.upgradeKosten;

                upgradeButton.interactable = genugWeizen;
                if (upgradeButtonText != null)
                {
                    upgradeButtonText.text = "Upgrade (" + daten.upgradeKosten + ")";
                    upgradeButtonText.color = genugWeizen ? kostenOkFarbe : kostenZuTeuerFarbe;
                }
            }
        }
    }
}