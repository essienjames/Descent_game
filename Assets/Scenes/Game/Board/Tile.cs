using UnityEngine;

public class Tile : MonoBehaviour {
    [SerializeField] private Color baseColor, offsetColor;
    [SerializeField] private SpriteRenderer renderer;
    
    public Vector2Int BoardPosition { get; private set; }

    private BoardManager boardManager;
    private BoxCollider2D tileCollider;
    private Color currentBaseColor;
    private TextMesh threatLabel;

    public void Init(BoardManager owner, Vector2Int boardPosition, bool isOffset) {
        boardManager = owner;
        BoardPosition = boardPosition;
        currentBaseColor = isOffset ? offsetColor : baseColor;
        renderer.color = currentBaseColor;

        tileCollider = GetComponent<BoxCollider2D>();

        if (tileCollider == null) {
            tileCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        CreateThreatLabel();
    }

    public void SetHighlighted(bool isHighlighted) {
        if (renderer == null) {
            return;
        }

        renderer.color = isHighlighted
            ? Color.Lerp(currentBaseColor, Color.white, 0.2f)
            : currentBaseColor;
    }

    public void SetThreatLevel(int threatLevel) {
        if (threatLabel == null) {
            return;
        }

        if (threatLevel <= 0) {
            threatLabel.text = string.Empty;
            return;
        }

        threatLabel.text = threatLevel > 4 ? "☠" : new string('†', threatLevel);
    }

    void CreateThreatLabel() {
        var threatObject = new GameObject("ThreatLabel");
        threatObject.transform.SetParent(transform, false);
        threatObject.transform.localPosition = new Vector3(0f, -0.22f, -0.1f);

        threatLabel = threatObject.AddComponent<TextMesh>();
        threatLabel.text = string.Empty;
        threatLabel.fontSize = 64;
        threatLabel.characterSize = 0.085f;
        threatLabel.anchor = TextAnchor.MiddleCenter;
        threatLabel.alignment = TextAlignment.Center;
        threatLabel.color = new Color(0.9f, 0.12f, 0.12f, 1f);

        var labelRenderer = threatObject.GetComponent<MeshRenderer>();
        labelRenderer.sortingOrder = 4;
    }

    void OnMouseUpAsButton() {
        boardManager?.TryMovePlayerTo(BoardPosition);
    }
}
