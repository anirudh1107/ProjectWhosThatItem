using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;

public enum PositionType
{
    None,
    Left,
    Right,
    Top,
    Bottom
}

public class Positions : MonoBehaviour
{
    public Transform[] leftPosition;
    public Transform[] rightPosition;
    public Transform[] topPosition;
    public Transform[] bottomPosition;
    public Transform[] buttonPositions;

    public Dictionary<Transform, bool> availablePosition = new Dictionary<Transform, bool>();

    void Start()
    {
        InitializePositions(leftPosition);
        InitializePositions(rightPosition);
        InitializePositions(topPosition);
        InitializePositions(bottomPosition);
    }

    private void InitializePositions(Transform[] positions)
    {
        foreach (Transform pos in positions)
        {
            if (pos != null)
            {
                availablePosition[pos] = true;
            }
        }
    }

    public Transform GetAvailablePosition(PositionType type)
    {
        Transform[] positionArray;
        switch (type)
        {
            case PositionType.Left:
                positionArray = leftPosition;
                break;
            case PositionType.Right:
                positionArray = rightPosition;
                break;
            case PositionType.Top:
                positionArray = topPosition;
                break;
            case PositionType.Bottom:
                positionArray = bottomPosition;
                break;
            default:
                return null;
        }

        List<Transform> available = positionArray.Where(p => p != null && availablePosition.ContainsKey(p) && availablePosition[p]).ToList();

        if (available.Count == 0)
        {
            return null;
        }

        int index = UnityEngine.Random.Range(0, available.Count);
        Transform selectedPosition = available[index];
        availablePosition[selectedPosition] = false;
        return selectedPosition;
    }

    public void ReleasePosition(Transform position)
    {
        if (position != null && availablePosition.ContainsKey(position))
        {
            availablePosition[position] = true;
        }
    }

    public Transform GetRandomAvailablePosition()
    {
        List<Transform> allAvailable = availablePosition.Where(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();
        if (allAvailable.Count == 0)
        {
            return null;
        }

        int index = UnityEngine.Random.Range(0, allAvailable.Count);
        Transform selectedPosition = allAvailable[index];
        availablePosition[selectedPosition] = false;
        return selectedPosition;
    }

    public PositionType GetPositionType(Transform pos)
    {
        if (leftPosition.Contains(pos)) return PositionType.Left;
        if (rightPosition.Contains(pos)) return PositionType.Right;
        if (topPosition.Contains(pos)) return PositionType.Top;
        if (bottomPosition.Contains(pos)) return PositionType.Bottom;
        return PositionType.None;
    }

    public Transform GetNewAvailablePosition(PositionType currentSide)
    {
        List<PositionType> possibleSides = new List<PositionType> { PositionType.Left, PositionType.Right, PositionType.Top, PositionType.Bottom };
        possibleSides.Remove(currentSide);

        while (possibleSides.Count > 0)
        {
            int index = UnityEngine.Random.Range(0, possibleSides.Count);
            PositionType newSide = possibleSides[index];
            Transform newPosition = GetAvailablePosition(newSide);
            if (newPosition != null)
            {
                return newPosition;
            }
            possibleSides.RemoveAt(index);
        }

        return null; // No available positions on other sides
    }

    // Separate method for button positions - doesn't affect enemy position dictionary
    public Transform GetRandomButtonPosition()
    {
        if (buttonPositions == null || buttonPositions.Length == 0)
        {
            Debug.LogWarning("No button positions available! Make sure buttonPositions array is populated.");
            return null;
        }

        // Filter out null positions
        List<Transform> validPositions = buttonPositions.Where(p => p != null).ToList();
        
        if (validPositions.Count == 0)
        {
            Debug.LogWarning("All button positions are null!");
            return null;
        }

        int randomIndex = UnityEngine.Random.Range(0, validPositions.Count);
        return validPositions[randomIndex];
    }

    // Get multiple random button positions (for spawning 3 buttons)
    public List<Transform> GetRandomButtonPositions(int count)
    {
        List<Transform> selectedPositions = new List<Transform>();
        
        if (buttonPositions == null || buttonPositions.Length == 0)
        {
            Debug.LogWarning("No button positions available!");
            return selectedPositions;
        }

        List<Transform> availablePositions = buttonPositions.Where(p => p != null).ToList();
        
        if (availablePositions.Count < count)
        {
            Debug.LogWarning($"Not enough button positions! Need {count}, but only {availablePositions.Count} available.");
            count = availablePositions.Count;
        }

        // Select random positions without repeats
        for (int i = 0; i < count; i++)
        {
            int randomIndex = UnityEngine.Random.Range(0, availablePositions.Count);
            selectedPositions.Add(availablePositions[randomIndex]);
            availablePositions.RemoveAt(randomIndex);
        }

        return selectedPositions;
    }
}
