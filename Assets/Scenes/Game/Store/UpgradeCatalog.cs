public static class UpgradeCatalog {
    public static int GetCost(UpgradeType upgradeType) {
        return upgradeType switch {
            UpgradeType.BloodRush => 3,
            UpgradeType.RecklessLeap => 5,
            UpgradeType.Momentum => 4,
            UpgradeType.Rend => 4,
            UpgradeType.ChainCleave => 5,
            _ => 99
        };
    }

    public static string GetName(UpgradeType upgradeType) {
        return upgradeType switch {
            UpgradeType.BloodRush => "Blood Rush",
            UpgradeType.RecklessLeap => "Reckless Leap",
            UpgradeType.Momentum => "Momentum",
            UpgradeType.Rend => "Rend",
            UpgradeType.ChainCleave => "Chain Cleave",
            _ => "Unknown"
        };
    }

    public static string GetShortDescription(UpgradeType upgradeType) {
        return upgradeType switch {
            UpgradeType.BloodRush => "Pass through foes and wound the first one crossed.",
            UpgradeType.RecklessLeap => "Landing blasts orthogonal foes.",
            UpgradeType.Momentum => "Kills bank a same-piece bonus attack this round.",
            UpgradeType.Rend => "Ignores one defensive trait.",
            UpgradeType.ChainCleave => "Kills spill 1 damage to the next foe in line.",
            _ => string.Empty
        };
    }

    public static bool IsImplemented(UpgradeType upgradeType) {
        return upgradeType == UpgradeType.BloodRush;
    }
}
