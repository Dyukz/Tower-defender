using UnityEngine;

public class GegnerLeben : MonoBehaviour
{
    public EnemyData daten;

    public int MaxLeben => maxLeben;
    public int AktuellesLeben => leben;

    private int basisLeben;
    private int maxLeben;
    private int leben;
    private bool wurdeInitialisiert = false;

    void Awake()
    {
        BasisLebenInitialisieren();
    }

    void BasisLebenInitialisieren()
    {
        if (wurdeInitialisiert)
            return;

        basisLeben = daten != null ? daten.maxLeben : 100;
        maxLeben = Mathf.Max(1, basisLeben);
        leben = maxLeben;
        wurdeInitialisiert = true;
    }

    public void HpSkalieren(float faktor)
    {
        BasisLebenInitialisieren();
        maxLeben = Mathf.Max(1, Mathf.RoundToInt(basisLeben * Mathf.Max(0.1f, faktor)));
        leben = maxLeben;
    }

    void OnEnable()
    {
        Projectile.OnGegnerGetroffen += SchadenNehmen;
    }

    void OnDisable()
    {
        Projectile.OnGegnerGetroffen -= SchadenNehmen;
    }

    void SchadenNehmen(GameObject getroffenerGegner, int schaden)
    {
        if (getroffenerGegner != gameObject)
            return;

        BasisLebenInitialisieren();
        leben -= schaden;

        if (leben <= 0)
        {
            if (GameManager.Instance != null && daten != null)
            {
                GameManager.Instance.WeizenHinzufuegen(daten.geldBelohnung);
            }

            Destroy(gameObject);
        }
    }
}