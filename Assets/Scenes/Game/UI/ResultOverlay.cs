using UnityEngine;

public class ResultOverlay : MonoBehaviour {
    public void Init(BoardManager boardManager, Sprite sprite, Camera cameraComponent, string title, Color titleColor) {
        var verticalExtent = cameraComponent.orthographicSize;
        var horizontalExtent = verticalExtent * cameraComponent.aspect;
        transform.position = new Vector3(cameraComponent.transform.position.x, cameraComponent.transform.position.y, -4f);

        CreateBackground(sprite, horizontalExtent, verticalExtent);

        CreateTitle(title, titleColor);
        CreateRestartButton(boardManager, sprite);
    }

    void CreateBackground(Sprite sprite, float horizontalExtent, float verticalExtent) {
        var backgroundObject = new GameObject("Background");
        backgroundObject.transform.SetParent(transform, false);
        backgroundObject.transform.localPosition = Vector3.zero;
        backgroundObject.transform.localScale = new Vector3(horizontalExtent * 2.4f, verticalExtent * 2.4f, 1f);

        var overlayRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        overlayRenderer.sprite = sprite;
        overlayRenderer.color = new Color(0.04f, 0.05f, 0.1f, 0.88f);
        overlayRenderer.sortingOrder = 20;
    }

    void CreateTitle(string title, Color titleColor) {
        var titleObject = new GameObject("ResultTitle");
        titleObject.transform.SetParent(transform, false);
        titleObject.transform.localPosition = new Vector3(0f, 0.85f, -0.1f);

        var textMesh = titleObject.AddComponent<TextMesh>();
        textMesh.text = title;
        textMesh.fontSize = 96;
        textMesh.characterSize = 0.09f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = titleColor;

        var textRenderer = titleObject.GetComponent<MeshRenderer>();
        textRenderer.sortingOrder = 21;
    }

    void CreateRestartButton(BoardManager boardManager, Sprite sprite) {
        var buttonObject = new GameObject("RestartButton");
        buttonObject.transform.SetParent(transform, false);
        buttonObject.transform.localPosition = new Vector3(0f, -0.35f, -0.1f);
        buttonObject.transform.localScale = new Vector3(1.8f, 0.55f, 1f);

        var buttonRenderer = buttonObject.AddComponent<SpriteRenderer>();
        buttonRenderer.sprite = sprite;
        buttonRenderer.color = new Color(0.9f, 0.84f, 0.65f, 1f);
        buttonRenderer.sortingOrder = 21;

        buttonObject.AddComponent<BoxCollider2D>();
        var restartButton = buttonObject.AddComponent<RestartButton>();
        restartButton.Init(boardManager);

        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(buttonObject.transform, false);
        labelObject.transform.localPosition = new Vector3(0f, 0f, -0.1f);

        var label = labelObject.AddComponent<TextMesh>();
        label.text = "Restart";
        label.fontSize = 72;
        label.characterSize = 0.09f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = new Color(0.12f, 0.08f, 0.05f, 1f);

        var labelRenderer = labelObject.GetComponent<MeshRenderer>();
        labelRenderer.sortingOrder = 22;
    }
}
