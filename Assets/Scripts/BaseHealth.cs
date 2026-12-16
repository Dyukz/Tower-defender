using System.Collections.Generic;
using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    public int baseLeben = 100;
    public int schadenProTick = 5;
    public float schadenIntervall = 3f;

    private Dictionary<GameObject, float> gegnerInBase = new Dictionary<GameObject, float>();

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy") && !gegnerInBase.ContainsKey(other.gameObject))
        {
          
            gegnerInBase.Add(other.gameObject, 0f);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (gegnerInBase.ContainsKey(other.gameObject))
        {
            gegnerInBase.Remove(other.gameObject);
        }
    }

    void Update()
    {
        
        List<GameObject> aktuelleGegner = new List<GameObject>(gegnerInBase.Keys);

        foreach (GameObject gegner in aktuelleGegner)
        {
           
            if (gegner == null)
            {
                gegnerInBase.Remove(gegner);
                continue;
            }

            gegnerInBase[gegner] += Time.deltaTime;

            if (gegnerInBase[gegner] >= schadenIntervall)
            {
                SchadenNehmen(schadenProTick);
                gegnerInBase[gegner] = 0f; 
            }
        }
    }

    void SchadenNehmen(int schaden)
    {
        baseLeben -= schaden;
        Debug.Log("Base getroffen! Restliches Leben: " + baseLeben);

        if (baseLeben <= 0)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
    }
}