using UnityEngine;

public enum UpgradeGroessenModus
{
    Faktor,
    FesteGroesse
}

public class TowerShoot : MonoBehaviour
{
    public TowerData daten;
    public Transform schussPunkt;

    [Header("Rotation zum Gegner")]
    public Transform drehTeil;
    public float drehGeschwindigkeit = 10f;
    public float rotationsOffsetY = 0f;

    [Header("Upgrade Größe")]
    public UpgradeGroessenModus groessenModus = UpgradeGroessenModus.Faktor;
    public Vector3 upgradeSkalierung = new Vector3(1.5f, 1.5f, 1.5f);
    [Range(0.1f, 3f)] public float gesamtMultiplikator = 1f;
    public Vector3 upgradePositionOffset = Vector3.zero;
    [Min(0f)] public float animationsDauer = 0.2f;

    [Header("Upgrade Optik")]
    public GameObject upgradeOptik;

    public bool IstUpgraded { get; private set; }
    public float AktuelleReichweite { get; private set; }
    public float AktuelleSchuesseProSekunde { get; private set; }
    public int AktuellerSchaden { get; private set; }

    private float schussCooldown = 0f;
    private Transform aktuellesZiel;

    private Vector3 basisScale;
    private Vector3 basisPosition;
    private Vector3 animStartScale;
    private Vector3 animStartPosition;
    private float animTimer = 0f;
    private bool animLaeuft = false;

    private UpgradeGroessenModus letzterModus;
    private Vector3 letzteSkalierung;
    private float letzterMultiplikator;
    private Vector3 letzterOffset;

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
        UpgradeOptikAktualisieren();

        if (GameManager.Instance != null && GameManager.Instance.aktuellerState != GameState.Playing)
            return;

        if (daten == null || AktuelleSchuesseProSekunde <= 0f)
            return;

        if (schussCooldown > 0f)
        {
            schussCooldown -= Time.deltaTime;
        }

        NaechstenGegnerSuchen();

        if (aktuellesZiel == null)
            return;

        ZumZielDrehen();

        if (schussCooldown <= 0f)
        {
            Schiessen();
            schussCooldown = 1f / AktuelleSchuesseProSekunde;
        }
    }

    void ZumZielDrehen()
    {
        Transform zielTransform = drehTeil != null ? drehTeil : transform;
        Vector3 richtung = aktuellesZiel.position - zielTransform.position;
        richtung.y = 0f;

        if (richtung.sqrMagnitude < 0.001f)
            return;

        Quaternion zielRotation = Quaternion.LookRotation(richtung) * Quaternion.Euler(0f, rotationsOffsetY, 0f);
        zielTransform.rotation = Quaternion.Slerp(zielTransform.rotation, zielRotation, drehGeschwindigkeit * Time.deltaTime);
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

        basisScale = transform.localScale;
        basisPosition = transform.position;
        animStartScale = basisScale;
        animStartPosition = basisPosition;
        animTimer = 0f;

        if (animationsDauer > 0f)
        {
            animLaeuft = true;
        }
        else
        {
            animLaeuft = false;
            transform.localScale = BerechneZielScale();
            transform.position = BerechneZielPosition();
            LetzteWerteMerken();
        }

        if (upgradeOptik != null)
        {
            upgradeOptik.SetActive(true);
        }

        return true;
    }

    void UpgradeOptikAktualisieren()
    {
        if (!IstUpgraded)
            return;

        if (animLaeuft)
        {
            animTimer += Time.deltaTime;
            float t = animationsDauer > 0f ? Mathf.Clamp01(animTimer / animationsDauer) : 1f;
            float eased = Mathf.SmoothStep(0f, 1f, t);

            transform.localScale = Vector3.Lerp(animStartScale, BerechneZielScale(), eased);
            transform.position = Vector3.Lerp(animStartPosition, BerechneZielPosition(), eased);

            if (t >= 1f)
            {
                animLaeuft = false;
                LetzteWerteMerken();
            }
            return;
        }

        if (letzterModus != groessenModus ||
            letzteSkalierung != upgradeSkalierung ||
            !Mathf.Approximately(letzterMultiplikator, gesamtMultiplikator) ||
            letzterOffset != upgradePositionOffset)
        {
            transform.localScale = BerechneZielScale();
            transform.position = BerechneZielPosition();
            LetzteWerteMerken();
        }
    }

    Vector3 BerechneZielScale()
    {
        Vector3 roh = groessenModus == UpgradeGroessenModus.FesteGroesse
            ? upgradeSkalierung * gesamtMultiplikator
            : Vector3.Scale(basisScale, upgradeSkalierung) * gesamtMultiplikator;

        return new Vector3(
            Mathf.Max(0.01f, roh.x),
            Mathf.Max(0.01f, roh.y),
            Mathf.Max(0.01f, roh.z)
        );
    }

    Vector3 BerechneZielPosition()
    {
        return basisPosition + upgradePositionOffset;
    }

    void LetzteWerteMerken()
    {
        letzterModus = groessenModus;
        letzteSkalierung = upgradeSkalierung;
        letzterMultiplikator = gesamtMultiplikator;
        letzterOffset = upgradePositionOffset;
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