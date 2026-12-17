using UnityEngine;

public class TowerShoot : MonoBehaviour
{
    public TowerData daten;
    public Transform schussPunkt;

    [Header("Upgrade Optik")]
    public float upgradeScaleFaktor = 1.2f;
    public GameObject upgradeOptik;

    public bool IstUpgraded { get; private set; }
    public float AktuelleReichweite { get; private set; }
    public float AktuelleSchuesseProSekunde { get; private set; }
    public int AktuellerSchaden { get; private set; }

    private float schussCooldown = 0f;
    private Transform aktuellesZiel;

    void Awake()
    {
        if (daten != null)
        {
            AktuelleReichweite = daten.reichweite;
            AktuelleSchuesseProSekunde = daten.schuesseProSekunde;
            AktuellerSchaden = daten.schaden;
        }

        if (upgradeOptik != null)
        {
            upgradeOptik.SetActive(false);
        }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.aktuellerState != GameState.Playing)
            return;

        if (daten == null || AktuelleSchuesseProSekunde <= 0f)
            return;

        NaechstenGegnerSuchen();

        if (aktuellesZiel == null)
            return;

        if (schussCooldown <= 0f)
        {
            Schiessen();
            schussCooldown = 1f / AktuelleSchuesseProSekunde;
        }

        schussCooldown -= Time.deltaTime;
    }

    void NaechstenGegnerSuchen()
    {
        GameObject[] gegnerListe = GameObject.FindGameObjectsWithTag("Enemy");
        float kuerzesteDistanz = Mathf.Infinity;
        GameObject naechsterGegner = null;

        foreach (GameObject gegner in gegnerListe)
        {
            float distanz = Vector3.Distance(transform.position, gegner.transform.position);
            if (distanz < kuerzesteDistanz)
            {
                kuerzesteDistanz = distanz;
                naechsterGegner = gegner;
            }
        }

        if (naechsterGegner != null && kuerzesteDistanz <= AktuelleReichweite)
        {
            aktuellesZiel = naechsterGegner.transform;
        }
        else
        {
            aktuellesZiel = null;
        }
    }

    void Schiessen()
    {
        if (daten.projektilPrefab == null)
            return;

        Vector3 startPos = schussPunkt != null ? schussPunkt.position : transform.position;

        GameObject projektilObjekt = Instantiate(daten.projektilPrefab, startPos, Quaternion.identity);
        Projectile projektil = projektilObjekt.GetComponent<Projectile>();

        if (projektil != null)
        {
            projektil.ZielSetzen(aktuellesZiel, AktuellerSchaden);
        }
    }

    public bool UpgradeKaufen()
    {
        if (daten == null || IstUpgraded)
            return false;

        if (GameManager.Instance != null && !GameManager.Instance.WeizenAusgeben(daten.upgradeKosten))
            return false;

        IstUpgraded = true;
        AktuellerSchaden = daten.upgradeSchaden;
        AktuelleSchuesseProSekunde = daten.upgradeSchuesseProSekunde;
        AktuelleReichweite = daten.upgradeReichweite;

        if (upgradeScaleFaktor > 0f && !Mathf.Approximately(upgradeScaleFaktor, 1f))
        {
            transform.localScale *= upgradeScaleFaktor;
        }

        if (upgradeOptik != null)
        {
            upgradeOptik.SetActive(true);
        }

        return true;
    }

    void OnDrawGizmosSelected()
    {
        if (daten == null)
            return;

        float radius = Application.isPlaying ? AktuelleReichweite : daten.reichweite;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}