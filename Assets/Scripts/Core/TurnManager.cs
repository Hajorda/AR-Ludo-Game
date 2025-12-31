using UnityEngine;

/// <summary>
/// Manages turn flow and dice roll permissions.
/// Handles rules such as rolling again on six.
/// </summary>
public class TurnManager : MonoBehaviour
{
    private bool canRollDice = false;
    private bool extraTurnGranted = false;

    /// Starts a new turn.
    public void StartTurn()
    {
        canRollDice = true;
        extraTurnGranted = false;

        Debug.Log("Turn started");
    }

    /// Checks whether the player can roll the dice.
    public bool CanRollDice()
    {
        return canRollDice;
    }

    /// Processes dice roll result and applies turn rules.
    public void ProcessRollResult(int rollValue)
    {
        if (!canRollDice)
            return;

        canRollDice = false;

        if (rollValue == 6)
        {
            extraTurnGranted = true;
            canRollDice = true;

            Debug.Log("Rolled a 6! Extra turn granted.");
        }
        else
        {
            EndTurn();
        }
    }

    /// Ends the current turn.
    private void EndTurn()
    {
        extraTurnGranted = false;
        canRollDice = false;

        Debug.Log("Turn ended");
    }
}
