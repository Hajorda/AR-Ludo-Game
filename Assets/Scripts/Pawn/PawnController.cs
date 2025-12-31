using UnityEngine;

/// <summary>
/// Controls pawn movement and tile interaction.
/// </summary>
public class PawnController : MonoBehaviour
{
    private Transform[] path;
    private int currentPathIndex = 0;

    private Tile currentTile;

    /// Assigns board path to pawn.
    public void SetPath(Transform[] boardPath)
    {
        path = boardPath;
        currentPathIndex = 0;

        UpdateTile();
    }

    /// Moves pawn forward by given steps.
    public void Move(int steps)
    {
        if (path == null || path.Length == 0)
            return;

        LeaveCurrentTile();

        currentPathIndex += steps;
        currentPathIndex = Mathf.Min(currentPathIndex, path.Length - 1);

        transform.position = path[currentPathIndex].position;

        UpdateTile();
    }

    private void UpdateTile()
    {
        Tile tile = path[currentPathIndex].GetComponent<Tile>();
        if (tile == null)
            return;

        currentTile = tile;
        currentTile.Enter(this);
    }

    private void LeaveCurrentTile()
    {
        if (currentTile != null)
        {
            currentTile.Exit(this);
            currentTile = null;
        }
    }

    /// Sends pawn back to starting tile.
    public void ReturnToStart()
    {
        LeaveCurrentTile();

        currentPathIndex = 0;
        transform.position = path[0].position;

        UpdateTile();
    }
}
