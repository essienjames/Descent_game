using UnityEngine;

public class RestartButton : MonoBehaviour {
    private BoardManager boardManager;

    public void Init(BoardManager owner) {
        boardManager = owner;
    }

    void OnMouseUpAsButton() {
        boardManager?.RestartGame();
    }
}
