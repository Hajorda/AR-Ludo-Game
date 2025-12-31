using UnityEngine;

/// <summary>
/// Central game coordinator.
/// Connects Dice, Board and Pawn together.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Core References")]
    [SerializeField] private Dice dice;
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private PawnController pawn;
    [SerializeField] private TurnManager turnManager;

    private bool gameStarted = false;

    private void Start()
    {
        InitializeGame();
    }

    /// Initializes game state and assigns board path to pawn.
    private void InitializeGame()
    {
        if (dice == null || boardManager == null || pawn == null)
        {
            Debug.LogError("GameManager references are missing");
            return;
        }

        Transform[] path = boardManager.GetPath();
        if (path == null)
            return;

        pawn.SetPath(path);
        gameStarted = true;
        turnManager.StartTurn();

        Debug.Log("Game initialized successfully");
    }

    /// <summary>
    /// Called by UI when player rolls the dice.
    /// </summary>
    public void OnRollDiceRequested()
    {
        if (!gameStarted)
            return;

        if (!turnManager.CanRollDice())
            return;

        int rollValue = dice.Roll();
        pawn.Move(rollValue);

        turnManager.ProcessRollResult(rollValue);
    }
}
