using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages board tiles and provides an ordered movement path.
/// BoardManager is the single source of truth for the board path.
/// </summary>
public class BoardManager : MonoBehaviour
{
    [Header("Board Tiles")]
    [Tooltip("Tiles must be assigned in correct movement order")]
    [SerializeField] private List<Transform> tiles = new List<Transform>();

    /// Returns the board path as an array of transforms.
    public Transform[] GetPath()
    {
        if (tiles == null || tiles.Count == 0)
        {
            Debug.LogError("BoardManager has no tiles assigned");
            return null;
        }

        return tiles.ToArray();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Safety check in editor
        for (int i = 0; i < tiles.Count; i++)
        {
            if (tiles[i] == null)
            {
                Debug.LogWarning($"Board tile at index {i} is null", this);
            }
        }
    }
#endif
}
