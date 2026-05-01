public class UpgradeOffer {
    public UpgradeOffer(MovementCardType pieceType, UpgradeType upgradeType, int cost, bool isImplemented) {
        PieceType = pieceType;
        UpgradeType = upgradeType;
        Cost = cost;
        IsImplemented = isImplemented;
    }

    public MovementCardType PieceType { get; }
    public UpgradeType UpgradeType { get; }
    public int Cost { get; }
    public bool IsImplemented { get; }
    public bool IsPurchased { get; set; }
}
