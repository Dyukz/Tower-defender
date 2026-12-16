using UnityEngine;

public class GegnerLeben : MonoBehaviour
{
    public EnemyData daten;
    private int leben;

    void Start()
    {
        leben = daten != null ? daten.maxLeben : 100;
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
        if (getroffenerGegner == gameObject)
        {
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
}