using UnityEngine;

public class EnemyPiece : MonoBehaviour {
    [SerializeField] private SpriteRenderer pieceRenderer;
    [SerializeField] private SpriteRenderer shieldBadgeRenderer;
    [SerializeField] private TextMesh shieldStateLabel;

    public void Init(Sprite sprite, Color color, float scale) {
        if (pieceRenderer == null) {
            pieceRenderer = GetComponent<SpriteRenderer>();
        }

        pieceRenderer.sprite = sprite;
        pieceRenderer.color = color;
        transform.localScale = new Vector3(scale, scale, 1f);
        EnsureShieldVisual(sprite);
        SetEnemyType(EnemyType.Basic);
        SetShieldBroken(false);
    }

    public void MoveTo(Vector3 worldPosition) {
        transform.position = new Vector3(worldPosition.x, worldPosition.y, transform.position.z);
    }

    public void SetEnemyType(EnemyType enemyType) {
        var isHeavy = enemyType == EnemyType.Heavy;

        if (shieldBadgeRenderer != null) {
            shieldBadgeRenderer.gameObject.SetActive(isHeavy);
        }

        if (shieldStateLabel != null) {
            shieldStateLabel.gameObject.SetActive(isHeavy);
            shieldStateLabel.text = "S";
        }
    }

    public void SetShieldBroken(bool isBroken) {
        if (shieldBadgeRenderer == null || shieldStateLabel == null || !shieldBadgeRenderer.gameObject.activeSelf) {
            return;
        }

        shieldBadgeRenderer.color = isBroken
            ? new Color(0.42f, 0.42f, 0.48f, 1f)
            : new Color(0.74f, 0.78f, 0.88f, 1f);
        shieldStateLabel.text = isBroken ? "X" : "S";
        shieldStateLabel.color = isBroken
            ? new Color(0.95f, 0.82f, 0.82f, 1f)
            : new Color(0.12f, 0.16f, 0.24f, 1f);
    }

    void EnsureShieldVisual(Sprite sprite) {
        if (shieldBadgeRenderer != null && shieldStateLabel != null) {
            return;
        }

        var badgeObject = new GameObject("ShieldBadge");
        badgeObject.transform.SetParent(transform, false);
        badgeObject.transform.localPosition = new Vector3(0.32f, -0.32f, -0.1f);
        badgeObject.transform.localScale = new Vector3(0.26f, 0.26f, 1f);

        shieldBadgeRenderer = badgeObject.AddComponent<SpriteRenderer>();
        shieldBadgeRenderer.sprite = sprite;
        shieldBadgeRenderer.sortingOrder = 2;

        var labelObject = new GameObject("ShieldState");
        labelObject.transform.SetParent(badgeObject.transform, false);
        labelObject.transform.localPosition = new Vector3(0f, 0f, -0.1f);

        shieldStateLabel = labelObject.AddComponent<TextMesh>();
        shieldStateLabel.fontSize = 72;
        shieldStateLabel.characterSize = 0.18f;
        shieldStateLabel.anchor = TextAnchor.MiddleCenter;
        shieldStateLabel.alignment = TextAlignment.Center;

        var labelRenderer = labelObject.GetComponent<MeshRenderer>();
        labelRenderer.sortingOrder = 3;
    }
}
