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

    [Header("Upgrade (1x)")]
    public int upgradeKosten = 10;
    public int upgradeSchaden = 35;
    public float upgradeSchuesseProSekunde = 1.5f;
    public float upgradeReichweite = 9f;
}