using UnityEngine;

public sealed class EnemyCharacter : CombatCharacter
{
    [SerializeField] private int attackDamage = 7;
    public int AttackDamage => attackDamage;
    public string Intent => $"Attack {attackDamage}";
    public void Act(PlayerCharacter player) { if (player != null && !player.IsDead) player.TakeDamage(attackDamage); }
}
