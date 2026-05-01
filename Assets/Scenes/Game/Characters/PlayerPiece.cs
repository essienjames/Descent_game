using UnityEngine;

public class PlayerPiece : MonoBehaviour {
    [SerializeField] private SpriteRenderer pieceRenderer;

    public void Init(Sprite sprite, Color color, float scale) {
        if (pieceRenderer == null) {
            pieceRenderer = GetComponent<SpriteRenderer>();
        }

        pieceRenderer.sprite = sprite;
        pieceRenderer.color = color;
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    public void MoveTo(Vector3 worldPosition) {
        transform.position = new Vector3(worldPosition.x, worldPosition.y, transform.position.z);
    }
}
