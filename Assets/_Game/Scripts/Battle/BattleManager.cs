using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class BattleManager : MonoBehaviour
{
    [SerializeField] private PlayerCharacter player;
    [SerializeField] private EnemyCharacter enemy;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private DeckManager deck;
    [SerializeField] private BattleUI ui;
    public PlayerCharacter Player => player; public EnemyCharacter Enemy => enemy; public DeckManager Deck => deck;
    public BattleState State => turnManager.State; public int CurrentEnergy { get; private set; } public string Message { get; private set; } = "Prepare for battle.";

    private void Start()
    {
        if (player == null || enemy == null || turnManager == null || deck == null || ui == null) { Debug.LogError("BattleManager has missing required references.", this); enabled = false; return; }
        player.Changed += Refresh; enemy.Changed += Refresh; ui.Initialize(this); BeginBattle();
    }
    private void OnDestroy() { if (player != null) player.Changed -= Refresh; if (enemy != null) enemy.Changed -= Refresh; }
    public void BeginBattle() { turnManager.SetState(BattleState.Initializing); player.Initialize(); enemy.Initialize(); deck.InitializeDeck(); Message = "Battle started."; BeginPlayerTurn(); }
    private void BeginPlayerTurn() { if (player.IsDead || enemy.IsDead) return; turnManager.SetState(BattleState.PlayerTurn); player.ResetBlock(); CurrentEnergy = player.MaxEnergy; deck.DrawTo(player.CardsDrawnEachTurn); Message = "Choose a card or end your turn."; ui.RebuildHand(this); Refresh(); }
    public bool CanPlay(CardRuntime card) => State == BattleState.PlayerTurn && deck.IsInHand(card) && card.Data != null && CurrentEnergy >= card.Data.EnergyCost;
    public void TryPlayCard(CardRuntime card)
    {
        if (!CanPlay(card)) { Message = "Not enough energy."; Refresh(); return; }
        CardData data = card.Data; CurrentEnergy -= data.EnergyCost;
        if (data.CardType == CardType.Attack) { enemy.TakeDamage(data.Value); Message = $"Played {data.CardName}: dealt {data.Value} damage."; }
        else { player.GainBlock(data.Value); Message = $"Played {data.CardName}: gained {data.Value} Block."; }
        deck.Discard(card); ui.RebuildHand(this);
        if (enemy.IsDead) Finish(true); else Refresh();
    }
    public void EndPlayerTurn() { if (State != BattleState.PlayerTurn) return; turnManager.SetState(BattleState.EnemyTurn); deck.DiscardHand(); ui.RebuildHand(this); Message = "Enemy prepares to attack."; Refresh(); StartCoroutine(EnemyTurnRoutine()); }
    private IEnumerator EnemyTurnRoutine() { yield return new WaitForSeconds(0.5f); if (State != BattleState.EnemyTurn) yield break; enemy.Act(player); Message = $"{enemy.CharacterName} attacked for {enemy.AttackDamage}."; if (player.IsDead) Finish(false); else BeginPlayerTurn(); }
    private void Finish(bool won) { StopAllCoroutines(); turnManager.SetState(won ? BattleState.Won : BattleState.Lost); Message = won ? "The enemy is defeated!" : "The Wanderer has fallen."; ui.RebuildHand(this); ui.ShowResult(won ? "Victory" : "Defeat"); Refresh(); }
    public void RestartBattle() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }
    private void Refresh() { if (ui != null && player != null && enemy != null) ui.Refresh(this); }
}
