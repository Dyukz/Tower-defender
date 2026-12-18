using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Wellen-Skalierung")]
    [Tooltip("Aktiv lassen, solange WellenManager.cs die Wellennummer noch nicht direkt übergibt.")]
    public bool welleAutomatischHochzaehlen = true;

    private GameObject aktuellesPrefab;
    private int verbleibendeGegner = 0;
    private float spawnAbstand = 3.5f;
    private float timer = 0f;
    private int aktuelleWelle = 0;
    private bool externeWelleGesetzt = false;

    public bool IstFertig => verbleibendeGegner <= 0;
    public int AktuelleWelle => Mathf.Max(1, aktuelleWelle);

    public void WelleStarten(GameObject prefab, int anzahl, float abstand)
    {
        bool hatExterneWelle = WellenSkalierung.Instance != null && WellenSkalierung.Instance.WurdeExternGesetzt;

        if (hatExterneWelle)
        {
            aktuelleWelle = WellenSkalierung.Instance.aktuelleWelle;
        }
        else if (welleAutomatischHochzaehlen && !externeWelleGesetzt)
        {
            int maxWellen = WellenSkalierung.Instance != null ? WellenSkalierung.Instance.maxWellen : 5;
            aktuelleWelle = Mathf.Clamp(aktuelleWelle + 1, 1, maxWellen);
        }
        else if (aktuelleWelle <= 0)
        {
            aktuelleWelle = 1;
        }

        StartDatenSetzen(prefab, anzahl, abstand);
    }

    public void WelleStarten(GameObject prefab, int anzahl, float abstand, int wellenNummer)
    {
        externeWelleGesetzt = true;
        int maxWellen = WellenSkalierung.Instance != null ? WellenSkalierung.Instance.maxWellen : 5;
        aktuelleWelle = Mathf.Clamp(wellenNummer, 1, maxWellen);

        if (WellenSkalierung.Instance != null)
        {
            WellenSkalierung.Instance.WelleSetzen(aktuelleWelle);
        }

        StartDatenSetzen(prefab, anzahl, abstand);
    }

    void StartDatenSetzen(GameObject prefab, int anzahl, float abstand)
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
            GameObject neuerGegner = Instantiate(aktuellesPrefab, transform.position, Quaternion.identity);

            if (WellenSkalierung.Instance != null)
            {
                int wellenNummer = WellenSkalierung.Instance.WurdeExternGesetzt
                    ? WellenSkalierung.Instance.aktuelleWelle
                    : AktuelleWelle;

                float faktor = WellenSkalierung.Instance.GetGroessenFaktor(wellenNummer);
                WellenSkalierung.Instance.AufGegnerAnwenden(neuerGegner, wellenNummer);

                Transform skaliertesObjekt = neuerGegner.transform;
                if (WellenSkalierung.Instance.nurKindObjektSkalieren && neuerGegner.transform.childCount > 0)
                {
                    Animator anim = neuerGegner.GetComponentInChildren<Animator>();
                    skaliertesObjekt = (anim != null && anim.transform != neuerGegner.transform)
                        ? anim.transform
                        : neuerGegner.transform.GetChild(0);
                }

                Debug.Log($"[WellenTest] {neuerGegner.name} | Welle={wellenNummer} | Faktor={faktor} | Root={neuerGegner.transform.localScale} | Ziel={skaliertesObjekt.name}:{skaliertesObjekt.localScale}");
            }
            else
            {
                Debug.LogWarning($"[WellenTest] WellenSkalierung.Instance ist NULL! Bitte WellenSkalierung.cs auf WellenManager ziehen (Gegner={neuerGegner.name}).");
            }

            verbleibendeGegner--;
            timer = spawnAbstand;
        }
    }
}