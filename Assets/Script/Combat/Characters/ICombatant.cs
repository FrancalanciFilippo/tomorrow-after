public interface ICombatant
{
    public void TakeDamage(int damage);
    public void Heal(int amount);
    public bool IsDead();
    public int GetHealth();
    public int GetMaxHealth();
    public int GetAttack();
    public int GetDefense();
}
