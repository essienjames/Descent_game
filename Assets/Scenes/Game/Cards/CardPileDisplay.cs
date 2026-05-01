using System.Collections.Generic;
using UnityEngine;

public class CardPileDisplay : MonoBehaviour {
    private readonly List<TextMesh> iconLabels = new();
    private readonly List<SpriteRenderer> upgradeMarkers = new();
    private BoardManager boardManager;
    private Sprite markerSprite;
    private TextMesh titleLabel;

    public void Init(BoardManager owner, string title, Vector3 localPosition, Sprite sprite) {
        boardManager = owner;
        markerSprite = sprite;
        transform.localPosition = localPosition;
        CreateTitle(title);
    }

    public void SetCards(IReadOnlyList<MovementCardType> cards) {
        EnsureIconCount(cards.Count);

        for (int i = 0; i < iconLabels.Count; i++) {
            var isActive = i < cards.Count;
            iconLabels[i].gameObject.SetActive(isActive);
            upgradeMarkers[i].gameObject.SetActive(false);

            if (!isActive) {
                continue;
            }

            var cardType = cards[i];
            iconLabels[i].text = CardSymbols.GetSymbol(cardType);

            if (boardManager != null && boardManager.HasUpgrade(cardType, UpgradeType.BloodRush)) {
                upgradeMarkers[i].gameObject.SetActive(true);
            }
        }
    }

    void CreateTitle(string title) {
        var titleObject = new GameObject("Title");
        titleObject.transform.SetParent(transform, false);
        titleObject.transform.localPosition = new Vector3(0f, 0.18f, 0f);

        titleLabel = titleObject.AddComponent<TextMesh>();
        titleLabel.text = title;
        titleLabel.fontSize = 56;
        titleLabel.characterSize = 0.065f;
        titleLabel.anchor = TextAnchor.MiddleCenter;
        titleLabel.alignment = TextAlignment.Center;
        titleLabel.color = new Color(0.92f, 0.92f, 0.95f, 1f);

        var titleRenderer = titleObject.GetComponent<MeshRenderer>();
        titleRenderer.sortingOrder = 12;
    }

    void EnsureIconCount(int count) {
        while (iconLabels.Count < count) {
            var iconIndex = iconLabels.Count;
            var iconObject = new GameObject($"Card_{iconIndex}");
            iconObject.transform.SetParent(transform, false);

            var column = iconIndex % 12;
            var row = iconIndex / 12;
            iconObject.transform.localPosition = new Vector3((column - 5.5f) * 0.24f, -0.12f - (row * 0.22f), 0f);

            var iconLabel = iconObject.AddComponent<TextMesh>();
            iconLabel.fontSize = 56;
            iconLabel.characterSize = 0.068f;
            iconLabel.anchor = TextAnchor.MiddleCenter;
            iconLabel.alignment = TextAlignment.Center;
            iconLabel.color = new Color(0.9f, 0.82f, 0.56f, 1f);

            var iconRenderer = iconObject.GetComponent<MeshRenderer>();
            iconRenderer.sortingOrder = 12;
            iconLabels.Add(iconLabel);

            var markerObject = new GameObject("UpgradeMarker");
            markerObject.transform.SetParent(iconObject.transform, false);
            markerObject.transform.localPosition = new Vector3(0.07f, 0.07f, -0.05f);
            markerObject.transform.localScale = new Vector3(0.08f, 0.08f, 1f);

            var markerRenderer = markerObject.AddComponent<SpriteRenderer>();
            markerRenderer.sprite = markerSprite;
            markerRenderer.color = new Color(0.86f, 0.18f, 0.22f, 1f);
            markerRenderer.sortingOrder = 13;
            markerRenderer.gameObject.SetActive(false);
            upgradeMarkers.Add(markerRenderer);
        }
    }
}
