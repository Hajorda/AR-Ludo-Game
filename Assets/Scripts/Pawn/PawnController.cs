using UnityEngine;

/// <summary>
/// Controls pawn movement and tile interaction.
/// </summary>
public class PawnController : MonoBehaviour
{
    private Transform[] path;
    private int currentPathIndex = 0;

    private Tile currentTile;
    private bool isInBase = true;

    public void SetPath(Transform[] boardPath)
    {
        path = boardPath;
        currentPathIndex = 0;
        isInBase = true;
    }

    public void Move(int steps)
    {
        if (path == null || path.Length == 0)
            return;

        // 6 gelmeden çıkamaz
        if (isInBase)
        {
            if (steps != 6)
            {
                Debug.Log("Pawn is in base. Need 6 to enter board.");
                return;
            }

            // 6 geldi -> board'a çık
            isInBase = false;
            currentPathIndex = 0;
            transform.position = path[0].position;
            UpdateTile();
            return;
        }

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

    public void ReturnToBase()
    {
        LeaveCurrentTile();
        isInBase = true;
        currentPathIndex = 0;
        Debug.Log("Pawn returned to base");
    }
}
