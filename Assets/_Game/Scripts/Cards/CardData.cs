using UnityEngine;

public enum CardType { Attack, Block }

[CreateAssetMenu(fileName = "NewCard", menuName = "Card Game/Card Data")]
public sealed class CardData : ScriptableObject
{
    [SerializeField] private string cardName;
    [SerializeField, TextArea] private string description;
    [SerializeField] private int energyCost;
    [SerializeField] private CardType cardType;
    [SerializeField] private int value;

    public string CardName => cardName;
    public string Description => description;
    public int EnergyCost => energyCost;
    public CardType CardType => cardType;
    public int Value => value;
}
