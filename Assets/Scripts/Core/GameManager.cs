using UnityEngine;

/// <summary>
/// Central game controller.
/// Responsible for initializing the game
/// </summary>
/// 

public class GameManager : MonoBehaviour
{
    [Header("Core References")]
    [Tooltip("Dice used in the game")]
    public Dice dice;

    [Tooltip("Pawn controlled by the current player")]
    public PawnController pawn;

    [Header("Game State")]
    public bool gameStarted = false;

    private void Start()
    {
        StartGame();
    }

    /// Initializes the game state.
    public void StartGame()
    {
        gameStarted = true;
        Debug.Log("Game started");
    }

    /// Called when the player wants to roll the dice.
    public void OnRollDiceRequested()
    {
        if (!gameStarted)
        {
            Debug.LogWarning("Game has not started yet");
            return;
        }

        if (dice == null || pawn == null)
        {
            Debug.LogError("GameManager references are missing");
            return;
        }

        int rollValue = dice.Roll();
        pawn.Move(rollValue);
    }
}
