using System.Collections.Generic;
using UnityEngine;

public class RoundAdvanceOverlay : MonoBehaviour {
    private BoardManager boardManager;
    private Sprite panelSprite;
    private readonly List<GameObject> offerObjects = new();
    private TextMesh goldLabel;

    public void Init(BoardManager owner, Sprite sprite, Camera cameraComponent, int nextRound, int totalRounds) {
        boardManager = owner;
        panelSprite = sprite;

        var verticalExtent = cameraComponent.orthographicSize;
        var horizontalExtent = verticalExtent * cameraComponent.aspect;
        transform.position = new Vector3(cameraComponent.transform.position.x, cameraComponent.transform.position.y, -4f);

        CreateBackground(sprite, horizontalExtent, verticalExtent);
        CreateTitle($"Round {nextRound}", new Color(0.9f, 0.95f, 0.55f, 1f));
        CreateSubtitle($"Choose upgrades before round {nextRound} of {totalRounds}", new Color(0.9f, 0.9f, 0.92f, 1f));
        CreateGoldReadout();
        CreateNextButton(boardManager, sprite);
        Refresh();
    }

    public void Refresh() {
        RefreshGoldLabel();
        RebuildOffers();
    }

    public void TryPurchaseOffer(int offerIndex) {
        if (boardManager == null) {
            return;
        }

        if (boardManager.TryPurchaseUpgrade(offerIndex)) {
            Refresh();
        }
    }

    void CreateBackground(Sprite sprite, float horizontalExtent, float verticalExtent) {
        var backgroundObject = new GameObject("Background");
        backgroundObject.transform.SetParent(transform, false);
        backgroundObject.transform.localPosition = Vector3.zero;
        backgroundObject.transform.localScale = new Vector3(horizontalExtent * 2.4f, verticalExtent * 2.4f, 1f);

        var overlayRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        overlayRenderer.sprite = sprite;
        overlayRenderer.color = new Color(0.04f, 0.05f, 0.1f, 0.9f);
        overlayRenderer.sortingOrder = 20;
    }

    void CreateTitle(string title, Color titleColor) {
        var titleObject = new GameObject("RoundTitle");
        titleObject.transform.SetParent(transform, false);
        titleObject.transform.localPosition = new Vector3(0f, 1.65f, -0.1f);

        var textMesh = titleObject.AddComponent<TextMesh>();
        textMesh.text = title;
        textMesh.fontSize = 96;
        textMesh.characterSize = 0.07f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = titleColor;

        var textRenderer = titleObject.GetComponent<MeshRenderer>();
        textRenderer.sortingOrder = 21;
    }

    void CreateSubtitle(string title, Color titleColor) {
        var subtitleObject = new GameObject("RoundSubtitle");
        subtitleObject.transform.SetParent(transform, false);
        subtitleObject.transform.localPosition = new Vector3(0f, 1.2f, -0.1f);

        var textMesh = subtitleObject.AddComponent<TextMesh>();
        textMesh.text = title;
        textMesh.fontSize = 64;
        textMesh.characterSize = 0.038f;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = titleColor;

        var textRenderer = subtitleObject.GetComponent<MeshRenderer>();
        textRenderer.sortingOrder = 21;
    }

    void CreateGoldReadout() {
        var goldObject = new GameObject("OverlayGold");
        goldObject.transform.SetParent(transform, false);
        goldObject.transform.localPosition = new Vector3(0f, 0.8f, -0.1f);

        goldLabel = goldObject.AddComponent<TextMesh>();
        goldLabel.fontSize = 64;
        goldLabel.characterSize = 0.05f;
        goldLabel.anchor = TextAnchor.MiddleCenter;
        goldLabel.alignment = TextAlignment.Center;
        goldLabel.color = new Color(0.95f, 0.9f, 0.6f, 1f);

        var goldRenderer = goldObject.GetComponent<MeshRenderer>();
        goldRenderer.sortingOrder = 21;
    }

    void RefreshGoldLabel() {
        if (goldLabel == null || boardManager == null) {
            return;
        }

        goldLabel.text = $"Gold {boardManager.GetCurrentGold()}";
    }

    void RebuildOffers() {
        for (int i = 0; i < offerObjects.Count; i++) {
            if (offerObjects[i] != null) {
                Destroy(offerObjects[i]);
            }
        }

        offerObjects.Clear();

        if (boardManager == null) {
            return;
        }

        var offers = boardManager.GetCurrentUpgradeOffers();
        var startY = 0.3f;
        var spacingY = 0.55f;

        for (int i = 0; i < offers.Count; i++) {
            var localPosition = new Vector3(0f, startY - (i * spacingY), -0.1f);
            var offerObject = CreateOfferRow(i, offers[i], localPosition);
            offerObjects.Add(offerObject);
        }
    }

    GameObject CreateOfferRow(int offerIndex, UpgradeOffer offer, Vector3 localPosition) {
        var offerObject = new GameObject($"Offer_{offerIndex}");
        offerObject.transform.SetParent(transform, false);
        offerObject.transform.localPosition = localPosition;

        var backgroundObject = new GameObject("Background");
        backgroundObject.transform.SetParent(offerObject.transform, false);
        backgroundObject.transform.localPosition = Vector3.zero;
        backgroundObject.transform.localScale = new Vector3(3.25f, 0.42f, 1f);

        var buttonRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        buttonRenderer.sprite = panelSprite;
        buttonRenderer.color = GetOfferColor(offer);
        buttonRenderer.sortingOrder = 21;

        if (offer.IsImplemented && !offer.IsPurchased) {
            var collider = offerObject.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(3.25f, 0.42f);
            var button = offerObject.AddComponent<UpgradeOfferButton>();
            button.Init(this, offerIndex);
        }

        CreateOfferText(
            offerObject.transform,
            $"{CardSymbols.GetSymbol(offer.PieceType)}  {offer.PieceType}  {UpgradeCatalog.GetName(offer.UpgradeType)}",
            new Vector3(0f, 0.11f, -0.1f),
            0.035f,
            GetOfferTextColor(offer),
            22);

        var detailText = offer.IsPurchased
            ? "Purchased"
            : offer.IsImplemented
                ? $"{UpgradeCatalog.GetShortDescription(offer.UpgradeType)}  Cost {offer.Cost}"
                : $"Locked for now  Cost {offer.Cost}";

        CreateOfferText(
            offerObject.transform,
            detailText,
            new Vector3(0f, -0.11f, -0.1f),
            0.028f,
            GetOfferDetailColor(offer),
            22);

        return offerObject;
    }

    void CreateOfferText(Transform parent, string text, Vector3 localPosition, float characterSize, Color color, int sortingOrder) {
        var textObject = new GameObject("Text");
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = localPosition;

        var textMesh = textObject.AddComponent<TextMesh>();
        textMesh.text = text;
        textMesh.fontSize = 64;
        textMesh.characterSize = characterSize;
        textMesh.anchor = TextAnchor.MiddleCenter;
        textMesh.alignment = TextAlignment.Center;
        textMesh.color = color;

        var textRenderer = textObject.GetComponent<MeshRenderer>();
        textRenderer.sortingOrder = sortingOrder;
    }

    Color GetOfferColor(UpgradeOffer offer) {
        if (offer.IsPurchased) {
            return new Color(0.2f, 0.32f, 0.22f, 1f);
        }

        if (!offer.IsImplemented) {
            return new Color(0.22f, 0.24f, 0.3f, 1f);
        }

        return new Color(0.9f, 0.84f, 0.65f, 1f);
    }

    Color GetOfferTextColor(UpgradeOffer offer) {
        if (offer.IsPurchased) {
            return new Color(0.82f, 0.95f, 0.75f, 1f);
        }

        if (!offer.IsImplemented) {
            return new Color(0.76f, 0.8f, 0.9f, 1f);
        }

        return new Color(0.12f, 0.08f, 0.05f, 1f);
    }

    Color GetOfferDetailColor(UpgradeOffer offer) {
        if (offer.IsPurchased) {
            return new Color(0.76f, 0.9f, 0.72f, 1f);
        }

        if (!offer.IsImplemented) {
            return new Color(0.82f, 0.84f, 0.92f, 1f);
        }

        return new Color(0.2f, 0.16f, 0.1f, 1f);
    }

    void CreateNextButton(BoardManager owner, Sprite sprite) {
        var buttonObject = new GameObject("NextRoundButton");
        buttonObject.transform.SetParent(transform, false);
        buttonObject.transform.localPosition = new Vector3(0f, -2.75f, -0.1f);

        var backgroundObject = new GameObject("Background");
        backgroundObject.transform.SetParent(buttonObject.transform, false);
        backgroundObject.transform.localPosition = Vector3.zero;
        backgroundObject.transform.localScale = new Vector3(1.9f, 0.5f, 1f);

        var buttonRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        buttonRenderer.sprite = sprite;
        buttonRenderer.color = new Color(0.9f, 0.84f, 0.65f, 1f);
        buttonRenderer.sortingOrder = 21;

        var collider = buttonObject.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1.9f, 0.5f);
        var nextRoundButton = buttonObject.AddComponent<NextRoundButton>();
        nextRoundButton.Init(owner);

        var labelObject = new GameObject("Label");
        labelObject.transform.SetParent(buttonObject.transform, false);
        labelObject.transform.localPosition = new Vector3(0f, 0f, -0.1f);

        var label = labelObject.AddComponent<TextMesh>();
        label.text = "Advance";
        label.fontSize = 72;
        label.characterSize = 0.055f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = new Color(0.12f, 0.08f, 0.05f, 1f);

        var labelRenderer = labelObject.GetComponent<MeshRenderer>();
        labelRenderer.sortingOrder = 22;
    }
}
