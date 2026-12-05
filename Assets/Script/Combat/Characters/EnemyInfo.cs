using UnityEngine;
[CreateAssetMenu(fileName = "New Enemy Info", menuName = "Game/Combat/Enemy Info")]
public class EnemyInfo : ScriptableObject
{
    public string enemyName;
    public string description;
    public GameObject enemyPrefab;
    public int health;
    public int attack;
    public int defense;
}