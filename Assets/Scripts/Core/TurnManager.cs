using UnityEngine;

/// <summary>
/// Manages turn logic and dice roll rules.
/// Responsible for deciding whether the player
/// can roll again or the turn should end.
/// </summary>
public class TurnManager : MonoBehaviour
{
    [Header("Turn Rules")]
    [Tooltip("Allow another dice roll when a 6 is rolled")]
    [SerializeField] private bool allowExtraRollOnSix = true;

    private bool isTurnActive = true;

    /// Checks whether the player is allowed to roll the dice.
    public bool CanRollDice()
    {
        return isTurnActive;
    }

    /// Processes the result of a dice roll
    /// and updates turn state accordingly.
    public void ProcessRollResult(int diceValue)
    {
        if (!allowExtraRollOnSix || diceValue != 6)
        {
            EndTurn();
        }
        else
        {
            Debug.Log("Rolled a 6 — extra roll granted");
        }
    }

    /// Ends the current turn.
    private void EndTurn()
    {
        isTurnActive = false;
        Debug.Log("Turn ended");
    }

    /// Starts a new turn.
    public void StartTurn()
    {
        isTurnActive = true;
        Debug.Log("New turn started");
    }
}
