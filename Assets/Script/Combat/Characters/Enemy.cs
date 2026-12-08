using System.Collections.Generic;
using UnityEngine;

public enum EnemyPosition
{
    Left,
    Right,
    Center,
    Big
}

public class Enemy : MonoBehaviour, ICombatant
{

    [SerializeField] private string enemyName;
    public string EnemyName => enemyName;
    [SerializeField] private EnemyPosition position;
    public EnemyPosition Position => position;
    [SerializeField, TextArea] private string description;
    public string Description => description;
    [SerializeField] private int health;
    public int Health => health;
    [SerializeField] private int attack;
    public int Attack => attack;
    [SerializeField] private int defense;
    public int Defense => defense;
    
    [SerializeField] private List<EnemyAttack> sequencialAttack = new List<EnemyAttack>();

    [SerializeField] private List<EnemyAttack> randomAttack = new List<EnemyAttack>();
    public List<EnemyAttack> SequencialAttack => sequencialAttack;
    public List<EnemyAttack> RandomAttack => randomAttack;


    [SerializeField] private bool canCure;
    [Range(1, 100), SerializeField] private int cureTrigger;
    [SerializeField] private int cureTime;
    [SerializeField] private int cureAmount;
    //Dialogue When Cure

    public void TakeDamage(int damage)
    {
        throw new System.NotImplementedException();
    }

    public void Heal(int amount)
    {
        throw new System.NotImplementedException();
    }

    public bool IsDead()
    {
        throw new System.NotImplementedException();
    }

    public int GetHealth()
    {
        throw new System.NotImplementedException();
    }

    public int GetMaxHealth()
    {
        throw new System.NotImplementedException();
    }

    public int GetAttack()
    {
        throw new System.NotImplementedException();
    }

    public int GetDefense()
    {
        throw new System.NotImplementedException();
    }
}
