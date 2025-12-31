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
    [SerializeField] private bool isStartTile = false;

    private PawnController currentPawn;

    public int TileIndex => tileIndex;
    public bool IsSafeZone => isSafeZone;
    public bool IsStartTile => isStartTile;

    public void Enter(PawnController pawn)
    {
        if (currentPawn != null && currentPawn != pawn)
        {
            if (!isSafeZone)
            {
                currentPawn.ReturnToBase();
            }
        }

        currentPawn = pawn;
    }

    public void Exit(PawnController pawn)
    {
        if (currentPawn == pawn)
            currentPawn = null;
    }
}
