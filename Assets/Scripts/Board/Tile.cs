using UnityEngine;

/// <summary>
/// Represents a single board tile.
/// Can hold pawns and apply tile rules.
/// </summary>
public class Tile : MonoBehaviour
{
    [Header("Board Position")]
    [SerializeField] private int tileIndex;

    [Header("Tile Rules")]
    [SerializeField] private bool isSafeZone = false;

    private PawnController currentPawn;

    public int TileIndex => tileIndex;
    public bool IsSafeZone => isSafeZone;

    /// Called when a pawn lands on this tile.
    public void Enter(PawnController pawn)
    {
        if (currentPawn != null && currentPawn != pawn)
        {
            if (!isSafeZone)
            {
                currentPawn.ReturnToStart();
            }
        }

        currentPawn = pawn;
    }

    /// Called when a pawn leaves this tile.
    public void Exit(PawnController pawn)
    {
        if (currentPawn == pawn)
            currentPawn = null;
    }
}
