using UnityEngine;

/// <summary>
/// Handles dice rolling logic.
/// Responsible only for generating a random dice value (1–6)
/// and notifying listeners about the result.
/// </summary>
/// 
public class Dice : MonoBehaviour
{
    [Tooltip("Last rolled dice value")]
    public int LastRoll { get; private set; }

    public int Roll()
    {
        LastRoll = Random.Range(1, 7);
        Debug.Log($"Dice rolled: {LastRoll}");
        return LastRoll;
    }
}
