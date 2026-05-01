using UnityEngine;

public class UpgradeOfferButton : MonoBehaviour {
    private RoundAdvanceOverlay overlay;
    private int offerIndex;

    public void Init(RoundAdvanceOverlay owner, int index) {
        overlay = owner;
        offerIndex = index;
    }

    void OnMouseUpAsButton() {
        overlay?.TryPurchaseOffer(offerIndex);
    }
}
