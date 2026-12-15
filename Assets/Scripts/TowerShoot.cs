using UnityEngine;

public class TowerShoot : MonoBehaviour
{
    public GameObject projektilPrefab;     public Transform schussPunkt;      
    public float reichweite = 10f;
    public float schuesseProSekunde = 1f;

    private float schussCooldown = 0f;
    private Transform aktuellesZiel;

    void Update()
    {
        NaechstenGegnerSuchen();

        if (aktuellesZiel == null)
            return;

        if (schussCooldown <= 0f)
        {
            Schiessen();
            schussCooldown = 1f / schuesseProSekunde;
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

        if (naechsterGegner != null && kuerzesteDistanz <= reichweite)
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
       
        Vector3 startPos = schussPunkt != null ? schussPunkt.position : transform.position;

        GameObject projektilObjekt = Instantiate(projektilPrefab, startPos, Quaternion.identity);
        Projectile projektil = projektilObjekt.GetComponent<Projectile>();

        if (projektil != null)
        {
            projektil.ZielSetzen(aktuellesZiel);
        }
    }

    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, reichweite);
    }
}