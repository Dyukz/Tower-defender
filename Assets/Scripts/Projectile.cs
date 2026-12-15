using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
   
    public static event Action<GameObject, int> OnGegnerGetroffen;

    public float geschwindigkeit = 20f;
    public int schaden = 25;
    private Transform ziel;

    public void ZielSetzen(Transform neuesZiel)
    {
        ziel = neuesZiel;
    }

    void Update()
    {
        if (ziel == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 richtung = ziel.position - transform.position;
        float distanzInDiesemFrame = geschwindigkeit * Time.deltaTime;

        if (richtung.magnitude <= distanzInDiesemFrame)
        {
            Treffer();
            return;
        }

        transform.Translate(richtung.normalized * distanzInDiesemFrame, Space.World);
        transform.LookAt(ziel);
    }

    void Treffer()
    {
       
        OnGegnerGetroffen?.Invoke(ziel.gameObject, schaden);

        Destroy(gameObject);
    }
}