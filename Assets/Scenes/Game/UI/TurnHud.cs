using UnityEngine;

public class TurnHud : MonoBehaviour {
    private TextMesh[] heartLabels;
    private TextMesh[] pipLabels;
    private TextMesh bonusPipLabel;
    private TextMesh stuckLabel;
    private SkipTurnButton skipTurnButton;

    public void Init(BoardManager boardManager, Sprite sprite, Camera cameraComponent, int maxHealth, int maxActions) {
        transform.position = new Vector3(cameraComponent.transform.position.x, cameraComponent.transform.position.y, -3f);

        CreateHearts(maxHealth, -1.95f, -2.45f);
        CreateActionPips(maxActions, 0.95f, -2.45f);
        CreateStuckLabel(1.35f, -2.9f);
        CreateSkipTurnButton(boardManager, sprite, 1.95f, -4.0f);
    }

    public void UpdateHearts(int currentHealth) {
        if (heartLabels == null) {
            return;
        }

        for (int i = 0; i < heartLabels.Length; i++) {
            var isFilled = i < currentHealth;
            heartLabels[i].text = isFilled ? "♥" : "♡";
        }
    }

    public void UpdateActionPips(int remainingActions, int bonusActions) {
        if (pipLabels == null) {
            return;
        }

        for (int i = 0; i < pipLabels.Length; i++) {
            var isFilled = i < remainingActions;
            pipLabels[i].text = isFilled ? "●" : "○";
        }

        if (bonusPipLabel == null) {
            return;
        }

        bonusPipLabel.gameObject.SetActive(bonusActions > 0);
    }

    public void SetSkipTurnVisible(bool isVisible) {
        if (skipTurnButton == null) {
            return;
        }

        skipTurnButton.gameObject.SetActive(isVisible);
    }

    public void SetStuckVisible(bool isVisible) {
        if (stuckLabel == null) {
            return;
        }

        stuckLabel.gameObject.SetActive(isVisible);
    }

    void CreateHearts(int maxHealth, float startX, float startY) {
        heartLabels = new TextMesh[maxHealth];

        for (int i = 0; i < maxHealth; i++) {
            var heartObject = new GameObject($"Heart_{i}");
            heartObject.transform.SetParent(transform, false);
            heartObject.transform.localPosition = new Vector3(startX + (i * 0.42f), startY, 0f);

            var heartLabel = heartObject.AddComponent<TextMesh>();
            heartLabel.text = "♡";
            heartLabel.fontSize = 96;
            heartLabel.characterSize = 0.1f;
            heartLabel.anchor = TextAnchor.MiddleCenter;
            heartLabel.alignment = TextAlignment.Center;
            heartLabel.color = new Color(0.96f, 0.4f, 0.48f, 1f);

            var heartRenderer = heartObject.GetComponent<MeshRenderer>();
            heartRenderer.sortingOrder = 10;
            heartLabels[i] = heartLabel;
        }
    }

    void CreateActionPips(int maxActions, float startX, float startY) {
        pipLabels = new TextMesh[maxActions];

        for (int i = 0; i < maxActions; i++) {
            var pipObject = new GameObject($"ActionPip_{i}");
            pipObject.transform.SetParent(transform, false);
            pipObject.transform.localPosition = new Vector3(startX + (i * 0.45f), startY, 0f);

            var pipLabel = pipObject.AddComponent<TextMesh>();
            pipLabel.text = "○";
            pipLabel.fontSize = 96;
            pipLabel.characterSize = 0.1f;
            pipLabel.anchor = TextAnchor.MiddleCenter;
            pipLabel.alignment = TextAlignment.Center;
            pipLabel.color = new Color(0.95f, 0.82f, 0.28f, 1f);

            var pipRenderer = pipObject.GetComponent<MeshRenderer>();
            pipRenderer.sortingOrder = 10;
            pipLabels[i] = pipLabel;
        }

        var bonusPipObject = new GameObject("BonusActionPip");
        bonusPipObject.transform.SetParent(transform, false);
        bonusPipObject.transform.localPosition = new Vector3(startX + (maxActions * 0.45f), startY, 0f);

        bonusPipLabel = bonusPipObject.AddComponent<TextMesh>();
        bonusPipLabel.text = "●";
        bonusPipLabel.fontSize = 96;
        bonusPipLabel.characterSize = 0.1f;
        bonusPipLabel.anchor = TextAnchor.MiddleCenter;
        bonusPipLabel.alignment = TextAlignment.Center;
        bonusPipLabel.color = new Color(0.85f, 0.2f, 0.22f, 1f);
        bonusPipLabel.gameObject.SetActive(false);

        var bonusPipRenderer = bonusPipObject.GetComponent<MeshRenderer>();
        bonusPipRenderer.sortingOrder = 10;
    }

    void CreateStuckLabel(float x, float y) {
        var stuckObject = new GameObject("StuckLabel");
        stuckObject.transform.SetParent(transform, false);
        stuckObject.transform.localPosition = new Vector3(x, y, 0f);

        stuckLabel = stuckObject.AddComponent<TextMesh>();
        stuckLabel.text = "Stuck";
        stuckLabel.fontSize = 48;
        stuckLabel.characterSize = 0.06f;
        stuckLabel.anchor = TextAnchor.MiddleCenter;
        stuckLabel.alignment = TextAlignment.Center;
        stuckLabel.color = new Color(0.92f, 0.92f, 0.95f, 1f);
        stuckLabel.gameObject.SetActive(false);

        var stuckRenderer = stuckObject.GetComponent<MeshRenderer>();
        stuckRenderer.sortingOrder = 10;
    }

    void CreateSkipTurnButton(BoardManager boardManager, Sprite sprite, float x, float y) {
        var buttonObject = new GameObject("SkipTurnButton");
        buttonObject.transform.SetParent(transform, false);
        buttonObject.transform.localPosition = new Vector3(x, y, 0f);
        buttonObject.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        var buttonRenderer = buttonObject.AddComponent<SpriteRenderer>();
        buttonRenderer.sprite = sprite;
        buttonRenderer.color = new Color(0.55f, 0.58f, 0.62f, 1f);
        buttonRenderer.sortingOrder = 10;

        buttonObject.AddComponent<BoxCollider2D>();
        skipTurnButton = buttonObject.AddComponent<SkipTurnButton>();
        skipTurnButton.Init(boardManager);

        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(buttonObject.transform, false);
        labelObject.transform.localPosition = new Vector3(0f, 0f, -0.1f);

        var label = labelObject.AddComponent<TextMesh>();
        label.text = "›";
        label.fontSize = 96;
        label.characterSize = 0.12f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = new Color(0.92f, 0.94f, 0.96f, 1f);

        var labelRenderer = labelObject.GetComponent<MeshRenderer>();
        labelRenderer.sortingOrder = 11;
    }
}
