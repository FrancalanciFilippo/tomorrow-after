using UnityEngine;
[CreateAssetMenu(fileName = "New Battle Info", menuName = "Game/Combat/Battle Info")]
public class BattleInfo : ScriptableObject
{
    EnemyInfo enemyleft;
    EnemyInfo enemyCenter;
    EnemyInfo enemyRight;
    EnemyInfo BigEnemy;
}