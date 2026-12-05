public interface IAttack
{
    public void StartAttack(ICombatant attacker, ICombatant defender);
    public bool GetRunning();
    public void SetRunning(bool running);
}
