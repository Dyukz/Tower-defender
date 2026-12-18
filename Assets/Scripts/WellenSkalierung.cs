using UnityEngine;

public class WellenSkalierung : MonoBehaviour
{
    public static WellenSkalierung Instance { get; private set; }

    [Header("5-Wellen-Werte (Element 0 = Welle 1 ... Element 4 = Welle 5)")]
    [Min(1)] public int maxWellen = 5;
    public float[] groessenFaktoren = new float[] { 1.0f, 1.1f, 1.2f, 1.3f, 1.4f };
    public float[] hpFaktoren = new float[] { 1.0f, 1.25f, 1.5f, 1.75f, 2.0f };

    [Header("Aktuelle Welle (Anzeige / Steuerung)")]
    [Min(1)] public int aktuelleWelle = 1;

    [Header("Optik-Einstellung")]
    [Tooltip("Aktiv lassen, damit nur die Maus (Kind-Objekt) wächst und der NavMeshAgent sauber bleibt.")]
    public bool nurKindObjektSkalieren = true;
    [Tooltip("Falls ein Gegner beim Wachsen leicht im Boden einsinkt, z. B. 0.5 testen (bei Mixamo meist 0).")]
    public float yOffsetProExtraGroesse = 0f;

    public bool WurdeExternGesetzt { get; private set; } = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        aktuelleWelle = Mathf.Clamp(aktuelleWelle, 1, Mathf.Max(1, maxWellen));
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void WelleSetzen(int wellenNummer)
    {
        WurdeExternGesetzt = true;
        aktuelleWelle = Mathf.Clamp(wellenNummer, 1, Mathf.Max(1, maxWellen));
    }

    public float GetGroessenFaktor(int wellenNummer)
    {
        if (groessenFaktoren == null || groessenFaktoren.Length == 0)
            return 1f;

        int maxIndex = Mathf.Max(0, Mathf.Min(maxWellen, groessenFaktoren.Length) - 1);
        int index = Mathf.Clamp(wellenNummer - 1, 0, maxIndex);
        return Mathf.Max(0.1f, groessenFaktoren[index]);
    }

    public float GetHpFaktor(int wellenNummer)
    {
        if (hpFaktoren == null || hpFaktoren.Length == 0)
            return 1f;

        int maxIndex = Mathf.Max(0, Mathf.Min(maxWellen, hpFaktoren.Length) - 1);
        int index = Mathf.Clamp(wellenNummer - 1, 0, maxIndex);
        return Mathf.Max(0.1f, hpFaktoren[index]);
    }

    public void AufGegnerAnwenden(GameObject frischGespawnterGegner, int wellenNummer)
    {
        if (frischGespawnterGegner == null)
            return;

        int welle = Mathf.Clamp(wellenNummer, 1, Mathf.Max(1, maxWellen));
        aktuelleWelle = welle;

        GroesseAnwenden(frischGespawnterGegner, welle);

        GegnerLeben gegnerLeben = frischGespawnterGegner.GetComponent<GegnerLeben>();
        if (gegnerLeben != null)
        {
            gegnerLeben.HpSkalieren(GetHpFaktor(welle));
        }
    }

    public void GroesseAnwenden(GameObject frischGespawnterGegner, int wellenNummer)
    {
        if (frischGespawnterGegner == null)
            return;

        float faktor = GetGroessenFaktor(wellenNummer);
        Transform zielTransform = frischGespawnterGegner.transform;

        if (nurKindObjektSkalieren && frischGespawnterGegner.transform.childCount > 0)
        {
            Animator anim = frischGespawnterGegner.GetComponentInChildren<Animator>();
            if (anim != null && anim.transform != frischGespawnterGegner.transform)
            {
                zielTransform = anim.transform;
            }
            else
            {
                zielTransform = frischGespawnterGegner.transform.GetChild(0);
            }
        }

        zielTransform.localScale *= faktor;

        if (yOffsetProExtraGroesse != 0f)
        {
            Vector3 pos = zielTransform.localPosition;
            pos.y += (faktor - 1f) * yOffsetProExtraGroesse;
            zielTransform.localPosition = pos;
        }
    }
}