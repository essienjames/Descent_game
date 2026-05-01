using UnityEngine;

public class CardView : MonoBehaviour {
    [SerializeField] private SpriteRenderer cardRenderer;
    [SerializeField] private TextMesh label;
    [SerializeField] private SpriteRenderer upgradeMarker;

    public MovementCardType CardType => cardType;
    public int HandIndex { get; private set; }

    private BoardManager boardManager;
    private MovementCardType cardType;
    private Color baseColor;
    private Color selectedColor;

    public void Init(BoardManager owner, MovementCardType type, Sprite sprite, string labelText, int handIndex) {
        boardManager = owner;
        cardType = type;
        HandIndex = handIndex;

        cardRenderer = gameObject.AddComponent<SpriteRenderer>();
        cardRenderer.sprite = sprite;
        cardRenderer.sortingOrder = 5;

        var collider = gameObject.AddComponent<BoxCollider2D>();
        collider.size = Vector2.one;

        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(transform, false);
        labelObject.transform.localPosition = new Vector3(0f, 0f, -0.1f);

        label = labelObject.AddComponent<TextMesh>();
        label.text = labelText;
        label.fontSize = 96;
        label.characterSize = 0.16f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = new Color(0.12f, 0.08f, 0.05f, 1f);

        var labelRenderer = label.GetComponent<MeshRenderer>();
        labelRenderer.sortingOrder = 6;

        CreateUpgradeMarker();
        SetBloodRushMarkerVisible(boardManager != null && boardManager.HasUpgrade(cardType, UpgradeType.BloodRush));

        baseColor = new Color(0.92f, 0.82f, 0.56f, 1f);
        selectedColor = new Color(1f, 0.93f, 0.68f, 1f);

        SetSelected(false);
    }

    public void SetSelected(bool isSelected) {
        if (cardRenderer == null) {
            return;
        }

        cardRenderer.color = isSelected ? selectedColor : baseColor;
    }

    void CreateUpgradeMarker() {
        var markerObject = new GameObject("UpgradeMarker");
        markerObject.transform.SetParent(transform, false);
        markerObject.transform.localPosition = new Vector3(0.23f, 0.29f, -0.15f);
        markerObject.transform.localScale = new Vector3(0.18f, 0.18f, 1f);

        upgradeMarker = markerObject.AddComponent<SpriteRenderer>();
        upgradeMarker.sprite = cardRenderer.sprite;
        upgradeMarker.color = new Color(0.86f, 0.18f, 0.22f, 1f);
        upgradeMarker.sortingOrder = 7;
        upgradeMarker.gameObject.SetActive(false);
    }

    void SetBloodRushMarkerVisible(bool isVisible) {
        if (upgradeMarker == null) {
            return;
        }

        upgradeMarker.gameObject.SetActive(isVisible);
    }

    void OnMouseUpAsButton() {
        boardManager?.SelectCard(this);
    }
}
