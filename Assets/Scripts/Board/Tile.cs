using UnityEngine;

/// <summary>
/// Represents a single board tile.
/// Holds positional and future rule-related data.
/// </summary>
public class Tile : MonoBehaviour
{
    [Header("Board Position")]
    [Tooltip("Index of this tile in the board path")]
    [SerializeField] private int tileIndex;

    /// Index of this tile within the board path.
      public int TileIndex => tileIndex;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (tileIndex < 0)
        {
            Debug.LogWarning("Tile index should not be negative", this);
            tileIndex = 0;
        }
    }
#endif
}
