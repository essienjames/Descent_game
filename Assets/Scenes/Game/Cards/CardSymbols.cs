public static class CardSymbols {
    public static string GetSymbol(MovementCardType cardType) {
        return cardType switch {
            MovementCardType.Rook => "♜",
            MovementCardType.Bishop => "♝",
            MovementCardType.Knight => "♞",
            MovementCardType.Pawn => "♟",
            MovementCardType.Berserker => "♉",
            _ => string.Empty
        };
    }
}
