using UnityEngine;
using System.Collections;

/// <summary>
/// Controls pawn movement along a predefined board path.
/// The pawn does not know how the board is built,
/// only how to move along the given path.
/// </summary>

public class PawnController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("Movement speed between tiles")]
    [SerializeField] private float moveSpeed = 4f;

    [Tooltip("Delay between each tile movement")]
    [SerializeField] private float stepDelay = 0.1f;

    [Header("Runtime State")]
    [SerializeField] private int currentPathIndex = 0;

    private Transform[] path;

    /// Assigns the board path to this pawn.
    /// Must be called before Move().
    public void SetPath(Transform[] boardPath)
    {
        if (boardPath == null || boardPath.Length == 0)
        {
            Debug.LogError("PawnController received an invalid board path");
            return;
        }

        path = boardPath;
        currentPathIndex = Mathf.Clamp(currentPathIndex, 0, path.Length - 1);

        // Snap pawn to starting tile
        transform.position = path[currentPathIndex].position;
    }

    /// Moves the pawn forward by the given number of steps.
    public void Move(int steps)
    {
        if (path == null)
        {
            Debug.LogError("PawnController has no path assigned");
            return;
        }

        if (steps <= 0)
            return;

        StartCoroutine(MoveRoutine(steps));
    }

    private IEnumerator MoveRoutine(int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            int nextIndex = currentPathIndex + 1;

            if (nextIndex >= path.Length)
            {
                Debug.Log("Pawn reached end of path");
                yield break;
            }

            yield return MoveToTile(path[nextIndex]);
            currentPathIndex = nextIndex;

            yield return new WaitForSeconds(stepDelay);
        }
    }

    private IEnumerator MoveToTile(Transform targetTile)
    {
        while (Vector3.Distance(transform.position, targetTile.position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetTile.position,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }
    }
}
