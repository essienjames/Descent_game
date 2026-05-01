using UnityEngine;

public class SkipTurnButton : MonoBehaviour {
    private BoardManager boardManager;

    public void Init(BoardManager owner) {
        boardManager = owner;
    }

    void OnMouseUpAsButton() {
        boardManager?.SkipPlayerTurn();
    }
}
