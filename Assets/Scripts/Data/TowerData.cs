using UnityEngine;

[CreateAssetMenu(fileName = "NeuerTower", menuName = "TowerDefense/Tower Data")]
public class TowerData : ScriptableObject
{
    public string towerName = "Tower";
    public int kosten = 50;
    public float reichweite = 10f;
    public float schuesseProSekunde = 1f;
    public int schaden = 25;
    public GameObject projektilPrefab;
}