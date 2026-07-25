using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class CardView : MonoBehaviour
{
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text typeValueText;
    [SerializeField] private Button button;
    [SerializeField] private CanvasGroup canvasGroup;
    private CardRuntime runtime;
    private BattleManager battle;

    public void Bind(CardRuntime card, BattleManager manager)
    {
        runtime = card; battle = manager;
        CardData data = card.Data;
        cardNameText.text = data.CardName; costText.text = data.EnergyCost.ToString(); descriptionText.text = data.Description;
        typeValueText.text = $"{data.CardType} {data.Value}";
        button.onClick.RemoveAllListeners(); button.onClick.AddListener(OnClicked); RefreshUsable();
    }
    public void RefreshUsable()
    {
        bool usable = battle != null && runtime != null && battle.CanPlay(runtime);
        button.interactable = usable; canvasGroup.alpha = usable ? 1f : 0.5f;
    }
    private void OnClicked() { if (battle != null) battle.TryPlayCard(runtime); }
}
