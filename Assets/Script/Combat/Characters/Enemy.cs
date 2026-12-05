using System.Collections.Generic;
using UnityEngine;
    
public class Enemy : MonoBehaviour, ICombatant
{
    [SerializeField] private List<EnemyAttack> attacks = new List<EnemyAttack>();
    public List<EnemyAttack> Attacks => attacks;
}
