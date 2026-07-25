using UnityEngine;

public sealed class PlayerCharacter : CombatCharacter
{
    [SerializeField] private int maxEnergy = 3;
    [SerializeField] private int cardsDrawnEachTurn = 5;
    public int MaxEnergy => maxEnergy;
    public int CardsDrawnEachTurn => cardsDrawnEachTurn;
}
