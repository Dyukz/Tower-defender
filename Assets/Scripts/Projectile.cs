using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public static event Action<GameObject, int> OnGegnerGetroffen;

    public float geschwindigkeit = 20f;
    private int schaden = 25;
    private Transform ziel;

    public void ZielSetzen(Transform neuesZiel, int neuerSchaden)
    {
        ziel = neuesZiel;
        schaden = neuerSchaden;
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