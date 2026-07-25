using UnityEngine;

public sealed class TurnManager : MonoBehaviour
{
    public BattleState State { get; private set; } = BattleState.Initializing;
    public void SetState(BattleState state) { State = state; }
}
