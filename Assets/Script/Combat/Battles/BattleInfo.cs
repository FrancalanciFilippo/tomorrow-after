using UnityEngine;
[CreateAssetMenu(fileName = "New Battle Info", menuName = "Game/Combat/Battle Info")]
public class BattleInfo : ScriptableObject
{
    public GameObject[] enemy = new GameObject[3];
    public GameObject BigEnemy;
}