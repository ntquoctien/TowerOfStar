using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class DeckManager : MonoBehaviour
{
    [SerializeField] private List<CardData> starterDeck = new();
    private readonly List<CardRuntime> drawPile = new();
    private readonly List<CardRuntime> discardPile = new();
    private readonly List<CardRuntime> hand = new();
    public IReadOnlyList<CardRuntime> Hand => hand;
    public int DrawCount => drawPile.Count;
    public int DiscardCount => discardPile.Count;
    public int TotalRuntimeCards => drawPile.Count + discardPile.Count + hand.Count;

    public void InitializeDeck()
    {
        drawPile.Clear(); discardPile.Clear(); hand.Clear();
        foreach (CardData data in starterDeck) if (data != null) drawPile.Add(new CardRuntime(data));
        Shuffle(drawPile);
    }

    public void DrawTo(int target, int handLimit = 10)
    {
        int desired = Mathf.Min(target, handLimit);
        while (hand.Count < desired)
        {
            if (drawPile.Count == 0) Reshuffle();
            if (drawPile.Count == 0) break;
            CardRuntime card = drawPile[drawPile.Count - 1]; drawPile.RemoveAt(drawPile.Count - 1); hand.Add(card);
        }
    }

    public bool IsInHand(CardRuntime card) => card != null && hand.Contains(card);
    public bool Discard(CardRuntime card) { if (!hand.Remove(card)) return false; discardPile.Add(card); return true; }
    public void DiscardHand() { discardPile.AddRange(hand); hand.Clear(); }
    private void Reshuffle() { if (discardPile.Count == 0) return; drawPile.AddRange(discardPile); discardPile.Clear(); Shuffle(drawPile); }
    private static void Shuffle<T>(List<T> list) { for (int i = list.Count - 1; i > 0; i--) { int j = UnityEngine.Random.Range(0, i + 1); (list[i], list[j]) = (list[j], list[i]); } }
}
