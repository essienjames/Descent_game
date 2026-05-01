using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoardManager : MonoBehaviour {
    private const int HandSize = 3;

    [SerializeField] private int width, height;

    [SerializeField] private Tile tilePrefab;

    [SerializeField] private Transform boardCamera;
    
    [SerializeField] private float tileSize = 0.8f;
    [SerializeField] private Color playerColor = new(0.2f, 0.35f, 0.95f, 1f);
    [SerializeField] private float playerScale = 0.55f;
    [SerializeField] private Color enemyColor = new(0.82f, 0.18f, 0.18f, 1f);
    [SerializeField] private float enemyScale = 0.55f;
    [SerializeField] private int startingEnemyCount = 3;
    [SerializeField] private int totalRounds = 6;
    [SerializeField] private int playerMaxHealth = 3;
    [SerializeField] private int playerActionsPerTurn = 2;

    private Tile[,] tiles;
    private PlayerPiece playerPiece;
    private readonly List<EnemyPiece> enemyPieces = new();
    private readonly List<Vector2Int> enemyBoardPositions = new();
    private readonly List<EnemyType> enemyTypes = new();
    private readonly List<bool> heavyShieldBroken = new();
    private readonly List<MovementCardType> drawPile = new();
    private readonly List<MovementCardType> discardPile = new();
    private readonly List<MovementCardType> hand = new();
    private Vector2Int playerBoardPosition;
    private MovementCardType selectedCardType;
    private readonly List<CardView> handCardViews = new();
    private CardView selectedCardView;
    private TurnOwner currentTurn;
    private bool combatResolved;
    private ResultOverlay resultOverlay;
    private RoundAdvanceOverlay roundAdvanceOverlay;
    private int currentPlayerHealth;
    private int currentRound = 1;
    private int currentGold;
    private int remainingPlayerActions;
    private TurnHud turnHud;
    private CardPileDisplay deckDisplay;
    private CardPileDisplay discardDisplay;
    private GoldDisplay goldDisplay;
    private int pendingAttackOnlyActions;
    private bool pendingRoundAdvance;
    private readonly Dictionary<MovementCardType, HashSet<UpgradeType>> ownedUpgrades = new();
    private readonly List<UpgradeOffer> currentUpgradeOffers = new();
        
    void Start() {
        GenerateGrid();
        SpawnPlayerAtBottomCenter();
        SpawnEnemies();
        currentPlayerHealth = playerMaxHealth;
        CreateTurnHud();
        CreateCardPileDisplays();
        CreateGoldDisplay();
        InitializeRoundDeck();
        RefreshTurnHud();
        RefreshCardPileDisplays();
        RefreshGoldDisplay();
        StartEnemyTurn();
    }

    void Update() {
        if (!pendingRoundAdvance) {
            return;
        }

        pendingRoundAdvance = false;
        AdvanceToNextRoundInternal();
    }

    void GenerateGrid() {
        tiles = new Tile[width, height];

        var startX = -((width - 1) * tileSize) / 2f;
        var startY = -((height - 1) * tileSize) / 2f;

        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                var tilePosition = new Vector3(startX + (x * tileSize), startY + (y * tileSize), 0f);
                var spawnedTile = Instantiate(tilePrefab, tilePosition, Quaternion.identity, transform);
                spawnedTile.transform.localScale = new Vector3(tileSize, tileSize, 1f);
                spawnedTile.name = $"Tile_{x}_{y}";
                
                var isOffset = (x % 2 == 0 && y % 2 != 0) || (x % 2 != 0 && y % 2 == 0);
                spawnedTile.Init(this, new Vector2Int(x, y), isOffset);
                tiles[x, y] = spawnedTile;
            }
        }

        CenterCameraOnBoard();
    }

    void SpawnPlayerAtBottomCenter() {
        var playerTileX = width / 2;
        const int playerTileY = 0;
        var tileTransform = transform.Find($"Tile_{playerTileX}_{playerTileY}");

        if (tileTransform == null) {
            Debug.LogWarning($"Could not find spawn tile Tile_{playerTileX}_{playerTileY}.");
            return;
        }

        var pieceSprite = GetPieceSprite();

        if (pieceSprite == null) {
            return;
        }

        var playerObject = new GameObject("PlayerPiece");
        playerObject.transform.SetParent(transform);
        playerObject.transform.position = new Vector3(tileTransform.position.x, tileTransform.position.y, -0.1f);

        var spriteRenderer = playerObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sortingOrder = 1;

        playerPiece = playerObject.AddComponent<PlayerPiece>();
        playerPiece.Init(pieceSprite, playerColor, playerScale);
        playerBoardPosition = new Vector2Int(playerTileX, playerTileY);
    }

    void ResetPlayerToBottomCenter() {
        if (playerPiece == null) {
            return;
        }

        var spawnPosition = new Vector2Int(width / 2, 0);
        playerBoardPosition = spawnPosition;
        playerPiece.MoveTo(tiles[spawnPosition.x, spawnPosition.y].transform.position);
    }

    void SpawnEnemies() {
        enemyPieces.Clear();
        enemyBoardPositions.Clear();
        enemyTypes.Clear();
        heavyShieldBroken.Clear();

        var pieceSprite = GetPieceSprite();
        if (pieceSprite == null) {
            return;
        }

        var spawnCount = Mathf.Clamp(GetEnemyCountForCurrentRound(), 0, width);
        var startX = Mathf.Max(0, (width - spawnCount) / 2);
        var spawnY = height - 1;

        for (int i = 0; i < spawnCount; i++) {
            var enemyTileX = startX + i;
            var enemyPosition = new Vector2Int(enemyTileX, spawnY);
            var enemyType = GetEnemyTypeForSpawnIndex(i, spawnCount);
            var tileTransform = transform.Find($"Tile_{enemyTileX}_{spawnY}");

            if (tileTransform == null) {
                Debug.LogWarning($"Could not find spawn tile Tile_{enemyTileX}_{spawnY}.");
                continue;
            }

            var enemyObject = new GameObject($"EnemyPiece_{i}");
            enemyObject.transform.SetParent(transform);
            enemyObject.transform.position = new Vector3(tileTransform.position.x, tileTransform.position.y, -0.1f);

            var spriteRenderer = enemyObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sortingOrder = 1;

            var enemyPiece = enemyObject.AddComponent<EnemyPiece>();
            enemyPiece.Init(pieceSprite, enemyColor, enemyScale);
            enemyPiece.SetEnemyType(enemyType);

            enemyPieces.Add(enemyPiece);
            enemyBoardPositions.Add(enemyPosition);
            enemyTypes.Add(enemyType);
            heavyShieldBroken.Add(false);
        }
    }

    public void SelectCard(CardView cardView) {
        if (combatResolved || currentTurn != TurnOwner.Player) {
            return;
        }

        var toggledCardView = selectedCardView == cardView ? null : cardView;
        ApplyCardSelection(toggledCardView);
    }

    void ApplyCardSelection(CardView cardView) {
        selectedCardView = cardView;
        selectedCardType = cardView != null ? cardView.CardType : MovementCardType.None;

        foreach (var handCardView in handCardViews) {
            handCardView.SetSelected(handCardView == cardView);
        }

        RefreshMoveHighlights();
    }

    public void TryMovePlayerTo(Vector2Int targetPosition) {
        if (combatResolved || currentTurn != TurnOwner.Player || selectedCardType == MovementCardType.None || playerPiece == null) {
            return;
        }

        if (!IsInBounds(targetPosition) || !IsValidMove(targetPosition)) {
            return;
        }

        var usedCardType = selectedCardType;
        var bloodRushEnemyPosition = GetFirstPassedOverEnemyPosition(usedCardType, playerBoardPosition, targetPosition);
        var usedAttackOnlyAction = ShouldConsumeAttackOnlyAction(usedCardType, targetPosition, bloodRushEnemyPosition);
        var attackOriginPosition = playerBoardPosition;

        playerBoardPosition = targetPosition;
        playerPiece.MoveTo(tiles[targetPosition.x, targetPosition.y].transform.position);
        ConsumeSelectedCard();
        remainingPlayerActions--;

        if (usedAttackOnlyAction) {
            pendingAttackOnlyActions = Mathf.Max(0, pendingAttackOnlyActions - 1);
        }

        if (usedCardType == MovementCardType.Berserker && hand.Count == 0) {
            DrawCardsIntoHand(1);
            RebuildHandViews();
        }

        if (bloodRushEnemyPosition.HasValue) {
            ResolvePlayerAttackAtPosition(bloodRushEnemyPosition.Value, usedCardType, attackOriginPosition, playerBoardPosition);

            if (combatResolved) {
                return;
            }
        }

        var enemyIndex = GetEnemyIndexAtPosition(playerBoardPosition);

        if (enemyIndex >= 0) {
            ResolvePlayerAttack(enemyIndex, usedCardType, attackOriginPosition, playerBoardPosition, false);

            if (combatResolved) {
                return;
            }
        }

        RefreshTurnHud();

        if (remainingPlayerActions <= 0) {
            StartEnemyTurn();
            return;
        }

        RefreshMoveHighlights();
    }

    bool IsInBounds(Vector2Int position) {
        return position.x >= 0 && position.x < width && position.y >= 0 && position.y < height;
    }

    bool IsValidMove(Vector2Int targetPosition) {
        var delta = targetPosition - playerBoardPosition;
        var absDeltaX = Mathf.Abs(delta.x);
        var absDeltaY = Mathf.Abs(delta.y);
        var hasEnemyOnTarget = GetEnemyIndexAtPosition(targetPosition) >= 0;

        if (absDeltaX == 0 && absDeltaY == 0) {
            return false;
        }

        if (remainingPlayerActions <= 0) {
            return false;
        }

        var bloodRushEnemyPosition = GetFirstPassedOverEnemyPosition(selectedCardType, playerBoardPosition, targetPosition);
        var hasAttackTarget = hasEnemyOnTarget || bloodRushEnemyPosition.HasValue;

        if (remainingPlayerActions <= pendingAttackOnlyActions && !hasAttackTarget) {
            return false;
        }

        return selectedCardType switch {
            MovementCardType.Rook => (delta.x == 0 || delta.y == 0) && IsPathClearForCard(selectedCardType, playerBoardPosition, targetPosition),
            MovementCardType.Bishop => absDeltaX == absDeltaY && IsPathClearForCard(selectedCardType, playerBoardPosition, targetPosition),
            MovementCardType.Knight => (absDeltaX == 2 && absDeltaY == 1) || (absDeltaX == 1 && absDeltaY == 2),
            MovementCardType.Pawn => IsValidPawnMove(selectedCardType, targetPosition, delta),
            MovementCardType.Berserker => IsValidBerserkerMove(delta),
            _ => false
        };
    }

    bool IsAttackOnlyActionRequired() {
        return pendingAttackOnlyActions > 0;
    }

    bool ShouldConsumeAttackOnlyAction(MovementCardType cardType, Vector2Int targetPosition, Vector2Int? bloodRushEnemyPosition) {
        return pendingAttackOnlyActions > 0 &&
               remainingPlayerActions <= pendingAttackOnlyActions &&
               (GetEnemyIndexAtPosition(targetPosition) >= 0 || bloodRushEnemyPosition.HasValue);
    }

    bool IsPathClearForCard(MovementCardType cardType, Vector2Int fromPosition, Vector2Int targetPosition) {
        if (HasUpgrade(cardType, UpgradeType.BloodRush)) {
            return true;
        }

        return IsPathClear(fromPosition, targetPosition);
    }

    bool IsPathClear(Vector2Int fromPosition, Vector2Int targetPosition) {
        var directionX = targetPosition.x.CompareTo(fromPosition.x);
        var directionY = targetPosition.y.CompareTo(fromPosition.y);
        var checkPosition = fromPosition + new Vector2Int(directionX, directionY);

        while (checkPosition != targetPosition) {
            if (GetEnemyIndexAtPosition(checkPosition) >= 0) {
                return false;
            }

            checkPosition += new Vector2Int(directionX, directionY);
        }

        return true;
    }

    bool IsValidPawnMove(MovementCardType cardType, Vector2Int targetPosition, Vector2Int delta) {
        var hasEnemyOnTarget = GetEnemyIndexAtPosition(targetPosition) >= 0;
        var isForwardOne = delta.x == 0 && delta.y == 1 && !hasEnemyOnTarget;
        var isForwardTwo =
            playerBoardPosition.y == 0 &&
            delta.x == 0 &&
            delta.y == 2 &&
            !hasEnemyOnTarget &&
            (HasUpgrade(cardType, UpgradeType.BloodRush) || GetEnemyIndexAtPosition(playerBoardPosition + Vector2Int.up) < 0);
        var isDiagonalCapture = Mathf.Abs(delta.x) == 1 && delta.y == 1 && hasEnemyOnTarget;

        return isForwardOne || isForwardTwo || isDiagonalCapture;
    }

    bool IsValidBerserkerMove(Vector2Int delta) {
        return Mathf.Abs(delta.x) <= 1 && Mathf.Abs(delta.y) <= 1;
    }

    bool HasAnyLegalMoveInHand() {
        for (int i = 0; i < hand.Count; i++) {
            if (HasAnyLegalMoveForCard(hand[i])) {
                return true;
            }
        }

        return false;
    }

    bool HasAnyLegalMoveForCard(MovementCardType cardType) {
        if (cardType == MovementCardType.None) {
            return false;
        }

        var previousSelectedCardType = selectedCardType;
        selectedCardType = cardType;

        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                var position = new Vector2Int(x, y);

                if (position == playerBoardPosition) {
                    continue;
                }

                if (IsValidMove(position)) {
                    selectedCardType = previousSelectedCardType;
                    return true;
                }
            }
        }

        selectedCardType = previousSelectedCardType;
        return false;
    }

    void RefreshMoveHighlights() {
        if (tiles == null) {
            return;
        }

        for (int x = 0; x < width; x++) {
            for (int y = 0; y < height; y++) {
                var position = new Vector2Int(x, y);
                var shouldHighlight =
                    !combatResolved &&
                    currentTurn == TurnOwner.Player &&
                    selectedCardType != MovementCardType.None &&
                    position != playerBoardPosition &&
                    IsValidMove(position);
                var threatLevel =
                    !combatResolved && GetEnemyIndexAtPosition(position) < 0
                        ? GetThreatLevel(position)
                        : 0;

                tiles[x, y].SetHighlighted(shouldHighlight);
                tiles[x, y].SetThreatLevel(threatLevel);
            }
        }
    }

    void StartEnemyTurn() {
        if (combatResolved || enemyPieces.Count == 0) {
            return;
        }

        DiscardRemainingHand();
        pendingAttackOnlyActions = 0;
        currentTurn = TurnOwner.Enemy;
        ApplyCardSelection(null);
        RefreshTurnHud();
        MoveEnemiesOneSquare();

        if (combatResolved) {
            return;
        }

        currentTurn = TurnOwner.Player;
        remainingPlayerActions = playerActionsPerTurn;
        ResetHeavyShields();
        DrawNewHand();
        RefreshTurnHud();
        RefreshMoveHighlights();
    }

    void MoveEnemiesOneSquare() {
        var occupiedPositions = new HashSet<Vector2Int>(enemyBoardPositions);

        for (int i = 0; i < enemyPieces.Count; i++) {
            var currentPosition = enemyBoardPositions[i];
            occupiedPositions.Remove(currentPosition);

            var bestPosition = FindBestEnemyMove(currentPosition, occupiedPositions);

            if (bestPosition == currentPosition) {
                occupiedPositions.Add(currentPosition);
                continue;
            }

            if (bestPosition == playerBoardPosition) {
                ResolveEnemyAttack(i);

                if (combatResolved) {
                    return;
                }

                occupiedPositions.Add(currentPosition);
                continue;
            }

            enemyBoardPositions[i] = bestPosition;
            enemyPieces[i].MoveTo(tiles[bestPosition.x, bestPosition.y].transform.position);
            occupiedPositions.Add(bestPosition);
        }
    }

    Vector2Int FindBestEnemyMove(Vector2Int currentPosition, HashSet<Vector2Int> occupiedPositions) {
        var bestPosition = currentPosition;
        var bestDistance = Vector2Int.Distance(currentPosition, playerBoardPosition);

        for (int deltaX = -1; deltaX <= 1; deltaX++) {
            for (int deltaY = -1; deltaY <= 1; deltaY++) {
                if (deltaX == 0 && deltaY == 0) {
                    continue;
                }

                var candidate = currentPosition + new Vector2Int(deltaX, deltaY);

                if (!IsInBounds(candidate) || occupiedPositions.Contains(candidate)) {
                    continue;
                }

                var distanceToPlayer = Vector2Int.Distance(candidate, playerBoardPosition);

                if (distanceToPlayer < bestDistance) {
                    bestDistance = distanceToPlayer;
                    bestPosition = candidate;
                }
            }
        }

        return bestPosition;
    }

    int GetEnemyIndexAtPosition(Vector2Int position) {
        for (int i = 0; i < enemyBoardPositions.Count; i++) {
            if (enemyBoardPositions[i] == position) {
                return i;
            }
        }

        return -1;
    }

    int GetThreatLevel(Vector2Int position) {
        var threatLevel = 0;

        for (int i = 0; i < enemyBoardPositions.Count; i++) {
            var enemyPosition = enemyBoardPositions[i];
            var deltaX = Mathf.Abs(enemyPosition.x - position.x);
            var deltaY = Mathf.Abs(enemyPosition.y - position.y);

            if (deltaX <= 1 && deltaY <= 1 && (deltaX != 0 || deltaY != 0)) {
                threatLevel++;
            }
        }

        return threatLevel;
    }

    EnemyType GetEnemyTypeForSpawnIndex(int spawnIndex, int spawnCount) {
        if (currentRound >= 2 && spawnCount > 0 && spawnIndex == spawnCount / 2) {
            return EnemyType.Heavy;
        }

        return EnemyType.Basic;
    }

    void ResetHeavyShields() {
        for (int i = 0; i < enemyPieces.Count; i++) {
            if (enemyTypes[i] != EnemyType.Heavy) {
                continue;
            }

            heavyShieldBroken[i] = false;
            enemyPieces[i].SetShieldBroken(false);
        }
    }

    Vector2Int? GetFirstPassedOverEnemyPosition(MovementCardType cardType, Vector2Int fromPosition, Vector2Int targetPosition) {
        if (!HasUpgrade(cardType, UpgradeType.BloodRush)) {
            return null;
        }

        if (cardType == MovementCardType.Berserker) {
            return null;
        }

        if (cardType == MovementCardType.Knight) {
            return GetFirstPassedOverEnemyForKnight(fromPosition, targetPosition);
        }

        var directionX = targetPosition.x.CompareTo(fromPosition.x);
        var directionY = targetPosition.y.CompareTo(fromPosition.y);

        if (directionX == 0 && directionY == 0) {
            return null;
        }

        var checkPosition = fromPosition + new Vector2Int(directionX, directionY);

        while (checkPosition != targetPosition) {
            if (GetEnemyIndexAtPosition(checkPosition) >= 0) {
                return checkPosition;
            }

            checkPosition += new Vector2Int(directionX, directionY);
        }

        return null;
    }

    Vector2Int? GetFirstPassedOverEnemyForKnight(Vector2Int fromPosition, Vector2Int targetPosition) {
        var delta = targetPosition - fromPosition;
        var absDeltaX = Mathf.Abs(delta.x);
        var absDeltaY = Mathf.Abs(delta.y);

        if (!((absDeltaX == 2 && absDeltaY == 1) || (absDeltaX == 1 && absDeltaY == 2))) {
            return null;
        }

        var directionX = delta.x == 0 ? 0 : delta.x / absDeltaX;
        var directionY = delta.y == 0 ? 0 : delta.y / absDeltaY;
        var candidateRoutes = new List<List<Vector2Int>>();

        if (absDeltaX == 2) {
            candidateRoutes.Add(new List<Vector2Int> {
                fromPosition + new Vector2Int(directionX, 0),
                fromPosition + new Vector2Int(directionX * 2, 0)
            });
            candidateRoutes.Add(new List<Vector2Int> {
                fromPosition + new Vector2Int(0, directionY),
                fromPosition + new Vector2Int(directionX, directionY)
            });
        } else {
            candidateRoutes.Add(new List<Vector2Int> {
                fromPosition + new Vector2Int(0, directionY),
                fromPosition + new Vector2Int(0, directionY * 2)
            });
            candidateRoutes.Add(new List<Vector2Int> {
                fromPosition + new Vector2Int(directionX, 0),
                fromPosition + new Vector2Int(directionX, directionY)
            });
        }

        Vector2Int? bestEnemyPosition = null;
        var bestHitStep = int.MaxValue;

        for (int routeIndex = 0; routeIndex < candidateRoutes.Count; routeIndex++) {
            var route = candidateRoutes[routeIndex];

            for (int positionIndex = 0; positionIndex < route.Count; positionIndex++) {
                if (GetEnemyIndexAtPosition(route[positionIndex]) < 0) {
                    continue;
                }

                var hitStep = positionIndex;

                if (hitStep < bestHitStep) {
                    bestHitStep = hitStep;
                    bestEnemyPosition = route[positionIndex];
                }

                break;
            }
        }

        return bestEnemyPosition;
    }

    void ResolvePlayerAttackAtPosition(Vector2Int enemyPosition, MovementCardType usedCardType, Vector2Int attackOriginPosition, Vector2Int playerFinalPosition) {
        var enemyIndex = GetEnemyIndexAtPosition(enemyPosition);

        if (enemyIndex < 0) {
            return;
        }

        ResolvePlayerAttack(enemyIndex, usedCardType, attackOriginPosition, playerFinalPosition, true);
    }

    void ResolvePlayerAttack(int enemyIndex, MovementCardType usedCardType, Vector2Int attackTargetPosition, Vector2Int playerFinalPosition, bool isBloodRushHit) {
        if (enemyTypes[enemyIndex] == EnemyType.Heavy && !heavyShieldBroken[enemyIndex]) {
            ResolveHeavyHit(enemyIndex, usedCardType, attackTargetPosition, playerFinalPosition, isBloodRushHit);
            return;
        }

        var enemyPiece = enemyPieces[enemyIndex];
        Destroy(enemyPiece.gameObject);
        enemyPieces.RemoveAt(enemyIndex);
        enemyBoardPositions.RemoveAt(enemyIndex);
        enemyTypes.RemoveAt(enemyIndex);
        heavyShieldBroken.RemoveAt(enemyIndex);
        AwardGold(1);

        if (usedCardType == MovementCardType.Berserker) {
            remainingPlayerActions++;
            pendingAttackOnlyActions++;
        }

        if (enemyPieces.Count > 0) {
            RefreshTurnHud();
            RefreshMoveHighlights();
            return;
        }

        combatResolved = true;
        AwardGold(2);

        currentTurn = TurnOwner.Player;
        RefreshTurnHud();
        Debug.Log($"Player cleared round {currentRound}.");

        if (currentRound >= totalRounds) {
            ShowResultOverlay("Victory", new Color(0.9f, 0.95f, 0.55f, 1f));
            return;
        }

        ShowRoundAdvanceOverlay();
    }

    void ResolveHeavyHit(int enemyIndex, MovementCardType usedCardType, Vector2Int attackTargetPosition, Vector2Int playerFinalPosition, bool isBloodRushHit) {
        heavyShieldBroken[enemyIndex] = true;
        enemyPieces[enemyIndex].SetShieldBroken(true);

        var currentPosition = enemyBoardPositions[enemyIndex];
        var knockbackDirection = GetHeavyKnockbackDirection(usedCardType, attackTargetPosition, currentPosition);
        var knockbackPosition = currentPosition + knockbackDirection;
        var playerBlocksKnockback =
            isBloodRushHit &&
            playerFinalPosition == knockbackPosition;

        if (!playerBlocksKnockback && CanMoveEnemyTo(knockbackPosition, enemyIndex, playerFinalPosition)) {
            enemyBoardPositions[enemyIndex] = knockbackPosition;
            enemyPieces[enemyIndex].MoveTo(tiles[knockbackPosition.x, knockbackPosition.y].transform.position);
        } else if (playerFinalPosition == currentPosition) {
            playerBoardPosition = attackTargetPosition;
            playerPiece?.MoveTo(tiles[attackTargetPosition.x, attackTargetPosition.y].transform.position);
        }

        RefreshTurnHud();
        RefreshMoveHighlights();
    }

    Vector2Int GetHeavyKnockbackDirection(MovementCardType usedCardType, Vector2Int attackTargetPosition, Vector2Int enemyPosition) {
        if (usedCardType == MovementCardType.Knight) {
            var knightDelta = enemyPosition - attackTargetPosition;
            return new Vector2Int(
                knightDelta.x == 0 ? 0 : knightDelta.x / Mathf.Abs(knightDelta.x),
                knightDelta.y == 0 ? 0 : knightDelta.y / Mathf.Abs(knightDelta.y));
        }

        var delta = enemyPosition - attackTargetPosition;
        return new Vector2Int(
            delta.x == 0 ? 0 : delta.x / Mathf.Abs(delta.x),
            delta.y == 0 ? 0 : delta.y / Mathf.Abs(delta.y));
    }

    bool CanMoveEnemyTo(Vector2Int targetPosition, int movingEnemyIndex, Vector2Int playerFinalPosition) {
        if (!IsInBounds(targetPosition) || targetPosition == playerFinalPosition) {
            return false;
        }

        for (int i = 0; i < enemyBoardPositions.Count; i++) {
            if (i != movingEnemyIndex && enemyBoardPositions[i] == targetPosition) {
                return false;
            }
        }

        return true;
    }

    void ResolveEnemyAttack(int enemyIndex) {
        currentPlayerHealth--;

        if (currentPlayerHealth > 0) {
            RefreshTurnHud();
            Debug.Log("Enemy hit the player for 1 damage.");
            return;
        }

        combatResolved = true;

        if (playerPiece != null) {
            Destroy(playerPiece.gameObject);
            playerPiece = null;
        }

        enemyBoardPositions[enemyIndex] = playerBoardPosition;
        enemyPieces[enemyIndex].MoveTo(tiles[playerBoardPosition.x, playerBoardPosition.y].transform.position);

        currentTurn = TurnOwner.Enemy;
        RefreshTurnHud();
        Debug.Log("Enemies defeated the player.");
        ShowResultOverlay("Defeat", new Color(1f, 0.55f, 0.55f, 1f));
    }

    void DrawNewHand() {
        ClearHandViews();
        hand.Clear();
        DrawCardsIntoHand(HandSize);
        RebuildHandViews();
    }

    void DiscardRemainingHand() {
        if (hand.Count == 0) {
            return;
        }

        for (int i = 0; i < hand.Count; i++) {
            discardPile.Add(hand[i]);
        }

        hand.Clear();
        ClearHandViews();
        RefreshCardPileDisplays();
        ApplyCardSelection(null);
    }

    void ConsumeSelectedCard() {
        if (selectedCardView == null) {
            return;
        }

        var handIndex = selectedCardView.HandIndex;

        if (handIndex < 0 || handIndex >= hand.Count) {
            ApplyCardSelection(null);
            return;
        }

        discardPile.Add(hand[handIndex]);
        hand.RemoveAt(handIndex);
        RebuildHandViews();
    }

    void CreateCard(int index, MovementCardType cardType, string label, Vector3 position, Sprite sprite) {
        var cardObject = new GameObject($"{cardType}Card_{index}");
        cardObject.transform.SetParent(transform);
        cardObject.transform.position = position;
        cardObject.transform.localScale = new Vector3(0.62f, 0.82f, 1f);

        var cardView = cardObject.AddComponent<CardView>();
        cardView.Init(this, cardType, sprite, label, index);
        handCardViews.Add(cardView);
    }

    void ClearHandViews() {
        for (int i = 0; i < handCardViews.Count; i++) {
            if (handCardViews[i] != null) {
                Destroy(handCardViews[i].gameObject);
            }
        }

        handCardViews.Clear();
    }

    void DrawCardsIntoHand(int count) {
        if (count <= 0) {
            return;
        }

        for (int i = 0; i < count; i++) {
            if (drawPile.Count == 0) {
                ReshuffleDiscardIntoDeck();
            }

            if (drawPile.Count == 0) {
                break;
            }

            hand.Add(drawPile[0]);
            drawPile.RemoveAt(0);
        }
    }

    void RebuildHandViews() {
        ClearHandViews();

        var cardSprite = GetPieceSprite();

        if (cardSprite == null) {
            ApplyCardSelection(null);
            return;
        }

        var cameraComponent = boardCamera != null ? boardCamera.GetComponent<Camera>() : Camera.main;

        if (cameraComponent == null) {
            Debug.LogWarning("Could not find a camera to position movement cards.");
            ApplyCardSelection(null);
            return;
        }

        var verticalExtent = cameraComponent.orthographicSize;
        var bottomY = cameraComponent.transform.position.y - verticalExtent + 1f;
        var centerX = cameraComponent.transform.position.x;
        var cardSpacing = 0.82f;
        var startX = centerX - (((HandSize - 1) * cardSpacing) / 2f);

        for (int i = 0; i < hand.Count; i++) {
            CreateCard(i, hand[i], CardSymbols.GetSymbol(hand[i]), new Vector3(startX + (i * cardSpacing), bottomY, -0.2f), cardSprite);
        }

        RefreshCardPileDisplays();
        ApplyCardSelection(null);
    }

    void InitializeRoundDeck() {
        drawPile.Clear();
        discardPile.Clear();
        hand.Clear();
        ClearHandViews();
        pendingAttackOnlyActions = 0;

        AddCardsToPile(MovementCardType.Bishop, 3);
        AddCardsToPile(MovementCardType.Rook, 3);
        AddCardsToPile(MovementCardType.Knight, 3);
        AddCardsToPile(MovementCardType.Berserker, 3);
        Shuffle(drawPile);
    }

    void EnsureUpgradeState() {
        var cardTypes = GetUpgradeableCardTypes();

        for (int i = 0; i < cardTypes.Count; i++) {
            if (!ownedUpgrades.ContainsKey(cardTypes[i])) {
                ownedUpgrades[cardTypes[i]] = new HashSet<UpgradeType>();
            }
        }
    }

    List<MovementCardType> GetUpgradeableCardTypes() {
        return new List<MovementCardType> {
            MovementCardType.Rook,
            MovementCardType.Bishop,
            MovementCardType.Knight,
            MovementCardType.Berserker
        };
    }

    void GenerateUpgradeOffers() {
        EnsureUpgradeState();
        currentUpgradeOffers.Clear();

        var possibleOffers = new List<UpgradeOffer>();
        var implementedOffers = new List<UpgradeOffer>();
        var cardTypes = GetUpgradeableCardTypes();
        var upgradeTypes = new[] {
            UpgradeType.BloodRush,
            UpgradeType.RecklessLeap,
            UpgradeType.Momentum,
            UpgradeType.Rend,
            UpgradeType.ChainCleave
        };

        for (int i = 0; i < cardTypes.Count; i++) {
            for (int j = 0; j < upgradeTypes.Length; j++) {
                var cardType = cardTypes[i];
                var upgradeType = upgradeTypes[j];

                if (HasUpgrade(cardType, upgradeType) || !CanOfferUpgrade(cardType, upgradeType)) {
                    continue;
                }

                var offer = new UpgradeOffer(
                    cardType,
                    upgradeType,
                    UpgradeCatalog.GetCost(upgradeType),
                    UpgradeCatalog.IsImplemented(upgradeType));

                possibleOffers.Add(offer);

                if (offer.IsImplemented) {
                    implementedOffers.Add(offer);
                }
            }
        }

        Shuffle(possibleOffers);
        Shuffle(implementedOffers);

        if (implementedOffers.Count > 0) {
            currentUpgradeOffers.Add(implementedOffers[0]);
        }

        for (int i = 0; i < possibleOffers.Count && currentUpgradeOffers.Count < 5; i++) {
            if (currentUpgradeOffers.Contains(possibleOffers[i])) {
                continue;
            }

            currentUpgradeOffers.Add(possibleOffers[i]);
        }
    }

    bool CanOfferUpgrade(MovementCardType cardType, UpgradeType upgradeType) {
        if (cardType == MovementCardType.Berserker && upgradeType == UpgradeType.BloodRush) {
            return false;
        }

        return true;
    }

    void AddCardsToPile(MovementCardType cardType, int count) {
        for (int i = 0; i < count; i++) {
            drawPile.Add(cardType);
        }
    }

    void ReshuffleDiscardIntoDeck() {
        if (discardPile.Count == 0) {
            return;
        }

        for (int i = 0; i < discardPile.Count; i++) {
            drawPile.Add(discardPile[i]);
        }

        discardPile.Clear();
        Shuffle(drawPile);
        RefreshCardPileDisplays();
    }

    void Shuffle<T>(List<T> cards) {
        for (int i = cards.Count - 1; i > 0; i--) {
            var swapIndex = Random.Range(0, i + 1);
            (cards[i], cards[swapIndex]) = (cards[swapIndex], cards[i]);
        }
    }

    void CreateTurnHud() {
        var sprite = GetPieceSprite();
        var cameraComponent = boardCamera != null ? boardCamera.GetComponent<Camera>() : Camera.main;

        if (sprite == null || cameraComponent == null) {
            return;
        }

        var hudObject = new GameObject("TurnHud");
        hudObject.transform.SetParent(transform);

        turnHud = hudObject.AddComponent<TurnHud>();
        turnHud.Init(this, sprite, cameraComponent, playerMaxHealth, playerActionsPerTurn);
        RefreshTurnHud();
    }

    void CreateCardPileDisplays() {
        var sprite = GetPieceSprite();

        if (sprite == null) {
            return;
        }

        var deckObject = new GameObject("DeckDisplay");
        deckObject.transform.SetParent(transform);
        deckDisplay = deckObject.AddComponent<CardPileDisplay>();
        deckDisplay.Init(this, "Deck", new Vector3(0f, 3.9f, -0.2f), sprite);

        var discardObject = new GameObject("DiscardDisplay");
        discardObject.transform.SetParent(transform);
        discardDisplay = discardObject.AddComponent<CardPileDisplay>();
        discardDisplay.Init(this, "Discard", new Vector3(0f, 3.15f, -0.2f), sprite);
    }

    void CreateGoldDisplay() {
        var goldObject = new GameObject("GoldDisplay");
        goldObject.transform.SetParent(transform);
        goldDisplay = goldObject.AddComponent<GoldDisplay>();
        goldDisplay.Init(new Vector3(-1.75f, 2.55f, -0.2f));
    }

    int GetEnemyCountForCurrentRound() {
        return startingEnemyCount + (currentRound - 1);
    }

    Sprite GetPieceSprite() {
        var tileSpriteRenderer = tilePrefab.GetComponent<SpriteRenderer>();

        if (tileSpriteRenderer == null || tileSpriteRenderer.sprite == null) {
            Debug.LogWarning("Tile prefab needs a SpriteRenderer with a sprite to create board pieces.");
            return null;
        }

        return tileSpriteRenderer.sprite;
    }

    void ShowResultOverlay(string title, Color titleColor) {
        if (resultOverlay != null) {
            return;
        }

        var sprite = GetPieceSprite();
        var cameraComponent = boardCamera != null ? boardCamera.GetComponent<Camera>() : Camera.main;

        if (sprite == null || cameraComponent == null) {
            return;
        }

        var overlayObject = new GameObject("ResultOverlay");
        overlayObject.transform.SetParent(transform);

        resultOverlay = overlayObject.AddComponent<ResultOverlay>();
        resultOverlay.Init(this, sprite, cameraComponent, title, titleColor);
    }

    void ShowRoundAdvanceOverlay() {
        if (roundAdvanceOverlay != null) {
            return;
        }

        GenerateUpgradeOffers();

        var sprite = GetPieceSprite();
        var cameraComponent = boardCamera != null ? boardCamera.GetComponent<Camera>() : Camera.main;

        if (sprite == null || cameraComponent == null) {
            return;
        }

        var overlayObject = new GameObject("RoundAdvanceOverlay");
        overlayObject.transform.SetParent(transform);

        roundAdvanceOverlay = overlayObject.AddComponent<RoundAdvanceOverlay>();
        roundAdvanceOverlay.Init(this, sprite, cameraComponent, currentRound + 1, totalRounds);
    }

    void RefreshCardPileDisplays() {
        deckDisplay?.SetCards(drawPile);
        discardDisplay?.SetCards(discardPile);
    }

    void RefreshGoldDisplay() {
        goldDisplay?.SetGold(currentGold);
        roundAdvanceOverlay?.Refresh();
    }

    void AwardGold(int amount) {
        if (amount <= 0) {
            return;
        }

        currentGold += amount;
        RefreshGoldDisplay();
    }

    public bool HasUpgrade(MovementCardType cardType, UpgradeType upgradeType) {
        if (!CanOfferUpgrade(cardType, upgradeType)) {
            return false;
        }

        return ownedUpgrades.TryGetValue(cardType, out var upgrades) && upgrades.Contains(upgradeType);
    }

    public int GetCurrentGold() {
        return currentGold;
    }

    public List<UpgradeOffer> GetCurrentUpgradeOffers() {
        return currentUpgradeOffers;
    }

    public bool TryPurchaseUpgrade(int offerIndex) {
        if (offerIndex < 0 || offerIndex >= currentUpgradeOffers.Count) {
            return false;
        }

        var offer = currentUpgradeOffers[offerIndex];

        if (offer.IsPurchased || !offer.IsImplemented || currentGold < offer.Cost || !CanOfferUpgrade(offer.PieceType, offer.UpgradeType)) {
            return false;
        }

        EnsureUpgradeState();
        ownedUpgrades[offer.PieceType].Add(offer.UpgradeType);
        offer.IsPurchased = true;
        currentGold -= offer.Cost;
        RefreshGoldDisplay();
        return true;
    }

    void RefreshTurnHud() {
        if (turnHud == null) {
            return;
        }

        turnHud.UpdateHearts(currentPlayerHealth);
        var displayedActions = currentTurn == TurnOwner.Player && !combatResolved ? Mathf.Max(0, remainingPlayerActions - pendingAttackOnlyActions) : 0;
        var displayedBonusActions = currentTurn == TurnOwner.Player && !combatResolved ? pendingAttackOnlyActions : 0;
        turnHud.UpdateActionPips(displayedActions, displayedBonusActions);
        turnHud.SetSkipTurnVisible(currentTurn == TurnOwner.Player && !combatResolved && remainingPlayerActions > 0);
        turnHud.SetStuckVisible(
            currentTurn == TurnOwner.Player &&
            !combatResolved &&
            remainingPlayerActions > 0 &&
            !HasAnyLegalMoveInHand());
    }

    public void SkipPlayerTurn() {
        if (combatResolved || currentTurn != TurnOwner.Player) {
            return;
        }

        remainingPlayerActions = 0;
        pendingAttackOnlyActions = 0;
        ApplyCardSelection(null);
        RefreshTurnHud();
        StartEnemyTurn();
    }

    public void RestartGame() {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AdvanceToNextRound() {
        if (roundAdvanceOverlay == null || currentRound >= totalRounds) {
            return;
        }

        pendingRoundAdvance = true;
    }

    void AdvanceToNextRoundInternal() {
        Destroy(roundAdvanceOverlay.gameObject);
        roundAdvanceOverlay = null;

        currentRound++;
        combatResolved = false;
        currentTurn = TurnOwner.Enemy;
        remainingPlayerActions = 0;
        currentPlayerHealth = Mathf.Min(currentPlayerHealth + 1, playerMaxHealth);
        InitializeRoundDeck();
        RefreshCardPileDisplays();
        ApplyCardSelection(null);

        ResetPlayerToBottomCenter();
        SpawnEnemies();
        RefreshTurnHud();
        RefreshMoveHighlights();
        StartEnemyTurn();
    }

    void CenterCameraOnBoard() {
        if (boardCamera == null) {
            return;
        }

        var currentZ = boardCamera.position.z;

        boardCamera.position = new Vector3(transform.position.x, transform.position.y, currentZ);
    }

    void OnEnable() {
        EnsureUpgradeState();
    }
}
