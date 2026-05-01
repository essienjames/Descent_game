using UnityEngine;

public class NextRoundButton : MonoBehaviour {
    private BoardManager boardManager;

    public void Init(BoardManager owner) {
        boardManager = owner;
    }

    void OnMouseUpAsButton() {
        boardManager?.AdvanceToNextRound();
    }
}
