using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class BattleUI : MonoBehaviour
{
    [Header("Texts")]
    [SerializeField] private TMP_Text turnText, battleMessageText, playerNameText, playerHPText, playerBlockText, enemyNameText, enemyHPText, enemyIntentText, energyText, drawPileCountText, discardPileCountText, resultText;
    [Header("Bars")]
    [SerializeField] private Image playerHPFill, enemyHPFill;
    [Header("Controls")]
    [SerializeField] private Transform cardContainer;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Button endTurnButton;
    [SerializeField] private GameObject resultPanel;

    public Button EndTurnButton => endTurnButton;
    public void Initialize(BattleManager battle)
    {
        endTurnButton.onClick.RemoveAllListeners(); endTurnButton.onClick.AddListener(battle.EndPlayerTurn);
        resultPanel.SetActive(false);
    }
    public void Refresh(BattleManager b)
    {
        PlayerCharacter p = b.Player; EnemyCharacter e = b.Enemy;
        turnText.text = b.State == BattleState.PlayerTurn ? "Player Turn" : b.State == BattleState.EnemyTurn ? "Enemy Turn" : b.State.ToString();
        battleMessageText.text = b.Message;
        playerNameText.text = p.CharacterName; playerHPText.text = $"HP: {p.CurrentHP} / {p.MaxHP}"; playerBlockText.text = $"Block: {p.CurrentBlock}";
        enemyNameText.text = e.CharacterName; enemyHPText.text = $"HP: {e.CurrentHP} / {e.MaxHP}"; enemyIntentText.text = $"Intent: {e.Intent}";
        playerHPFill.fillAmount = p.MaxHP > 0 ? (float)p.CurrentHP / p.MaxHP : 0; enemyHPFill.fillAmount = e.MaxHP > 0 ? (float)e.CurrentHP / e.MaxHP : 0;
        energyText.text = $"Energy: {b.CurrentEnergy} / {p.MaxEnergy}"; drawPileCountText.text = $"Draw\n{b.Deck.DrawCount}"; discardPileCountText.text = $"Discard\n{b.Deck.DiscardCount}";
        endTurnButton.interactable = b.State == BattleState.PlayerTurn;
        foreach (CardView card in cardContainer.GetComponentsInChildren<CardView>()) card.RefreshUsable();
    }
    public void RebuildHand(BattleManager battle)
    {
        for (int i = cardContainer.childCount - 1; i >= 0; i--) Destroy(cardContainer.GetChild(i).gameObject);
        foreach (CardRuntime card in battle.Deck.Hand) Instantiate(cardPrefab, cardContainer).GetComponent<CardView>().Bind(card, battle);
    }
    public void ShowResult(string value) { resultText.text = value; resultPanel.SetActive(true); }
}
