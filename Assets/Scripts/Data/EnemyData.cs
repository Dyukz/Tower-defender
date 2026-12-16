using UnityEngine;

[CreateAssetMenu(fileName = "NeuerGegner", menuName = "TowerDefense/Enemy Data")]
public class EnemyData : ScriptableObject
{
    public string gegnerName = "Farm-Zombie";
    public int maxLeben = 100;
    public float geschwindigkeit = 3f;
    public int schadenAnBase = 5;
    public float schadenIntervall = 3f;
    public int geldBelohnung = 10;
}