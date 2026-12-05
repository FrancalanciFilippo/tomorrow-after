using UnityEngine;


[CreateAssetMenu(fileName = "New Projectile", menuName = "Game/Combat/Projectile")]
public class Projectile : ScriptableObject
{
    public GameObject DodgeProjectilePrefab;
    public GameObject ParryProjectilePrefab;
    public GameObject NoneProjectilePrefab;
    public GameObject CrossProjectilePrefab;
}

