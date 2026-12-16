using UnityEngine;

public class GegnerLeben : MonoBehaviour
{
    public int leben = 100; // Bei 25 Schaden pro Schuss stirbt er nach 4 Treffern

    void OnEnable()
    {
        // Hört auf das Treffer-Signal vom Projektil-Skript deines Kollegen
        Projectile.OnGegnerGetroffen += SchadenNehmen;
    }

    void OnDisable()
    {
        // Meldet sich sauber wieder ab, wenn der Gegner stirbt
        Projectile.OnGegnerGetroffen -= SchadenNehmen;
    }

    void SchadenNehmen(GameObject getroffenerGegner, int schaden)
    {
        // Prüft, ob wirklich DIESER Gegner getroffen wurde (nicht ein anderer)
        if (getroffenerGegner == gameObject)
        {
            leben -= schaden;

            if (leben <= 0)
            {
                Destroy(gameObject); // Gegner verschwindet
            }
        }
    }
}