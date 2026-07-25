using System;
using UnityEngine;

public abstract class CombatCharacter : MonoBehaviour
{
    [SerializeField] private string characterName = "Character";
    [SerializeField] private int maxHP = 50;
    public event Action Changed;
    public string CharacterName => characterName;
    public int MaxHP => maxHP;
    public int CurrentHP { get; private set; }
    public int CurrentBlock { get; private set; }
    public bool IsDead => CurrentHP <= 0;

    public void Initialize() { CurrentHP = maxHP; CurrentBlock = 0; Changed?.Invoke(); }
    public void TakeDamage(int amount) { int incoming = Mathf.Max(0, amount); int absorbed = Mathf.Min(CurrentBlock, incoming); CurrentBlock -= absorbed; CurrentHP = Mathf.Max(0, CurrentHP - (incoming - absorbed)); Changed?.Invoke(); }
    public void GainBlock(int amount) { CurrentBlock += Mathf.Max(0, amount); Changed?.Invoke(); }
    public void ResetBlock() { CurrentBlock = 0; Changed?.Invoke(); }
    public void Heal(int amount) { CurrentHP = Mathf.Min(maxHP, CurrentHP + Mathf.Max(0, amount)); Changed?.Invoke(); }
}
