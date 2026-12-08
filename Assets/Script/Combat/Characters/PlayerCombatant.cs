using UnityEngine;

public class PlayerCombatant : MonoBehaviour, ICombatant
{
    [SerializeField] private int pt = 0;
    public int PT => pt;

    public void InitializePlayer(int atk, int def, int hp, int maxHp, int tp)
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

    public int GetHealth()
    {
        throw new System.NotImplementedException();
    }

    public int GetMaxHealth()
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

    public void TakeDamage(int damage)
    {
        throw new System.NotImplementedException();
    }

    public void IncreasePT(int amount)
    {
        pt += amount;
    }
}
