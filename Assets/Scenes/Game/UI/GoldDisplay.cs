using UnityEngine;

public class GoldDisplay : MonoBehaviour {
    private TextMesh iconLabel;
    private TextMesh valueLabel;

    public void Init(Vector3 localPosition) {
        transform.localPosition = localPosition;
        CreateIcon();
        CreateValueLabel();
    }

    public void SetGold(int goldAmount) {
        if (valueLabel == null) {
            return;
        }

        valueLabel.text = goldAmount.ToString();
    }

    void CreateIcon() {
        var iconObject = new GameObject("GoldIcon");
        iconObject.transform.SetParent(transform, false);
        iconObject.transform.localPosition = new Vector3(-0.16f, 0f, 0f);

        iconLabel = iconObject.AddComponent<TextMesh>();
        iconLabel.text = "$";
        iconLabel.fontSize = 84;
        iconLabel.characterSize = 0.09f;
        iconLabel.anchor = TextAnchor.MiddleCenter;
        iconLabel.alignment = TextAlignment.Center;
        iconLabel.color = new Color(0.95f, 0.82f, 0.28f, 1f);

        var iconRenderer = iconObject.GetComponent<MeshRenderer>();
        iconRenderer.sortingOrder = 12;
    }

    void CreateValueLabel() {
        var valueObject = new GameObject("GoldValue");
        valueObject.transform.SetParent(transform, false);
        valueObject.transform.localPosition = new Vector3(0.22f, 0f, 0f);

        valueLabel = valueObject.AddComponent<TextMesh>();
        valueLabel.text = "0";
        valueLabel.fontSize = 64;
        valueLabel.characterSize = 0.085f;
        valueLabel.anchor = TextAnchor.MiddleCenter;
        valueLabel.alignment = TextAlignment.Center;
        valueLabel.color = new Color(0.92f, 0.92f, 0.95f, 1f);

        var valueRenderer = valueObject.GetComponent<MeshRenderer>();
        valueRenderer.sortingOrder = 12;
    }
}
