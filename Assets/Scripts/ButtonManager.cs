using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    [SerializeField] private GameObject buttonPrefab;
    [SerializeField] private int buttonsPerLevel = 3;
    [SerializeField] private Positions positionManager;
    [SerializeField] private GameShowManager gameShowManager;
    
    private List<InteractiveButton> currentLevelButtons = new List<InteractiveButton>();
    private int currentLevel = 1;
    private int activatedButtonsCount = 0;
    
    void Start()
    {
        if (positionManager == null)
            positionManager = FindAnyObjectByType<Positions>();
            
        if (gameShowManager == null)
            gameShowManager = FindAnyObjectByType<GameShowManager>();
    }
    
    public void StartButtonLevel()
    {
        Debug.Log($"Starting Button Collection Level {currentLevel}");
        ClearCurrentButtons();
        SpawnButtonsForLevel();
        activatedButtonsCount = 0;
    }
    
    private void ClearCurrentButtons()
    {
        foreach (InteractiveButton button in currentLevelButtons)
        {
            if (button != null)
            {
                Destroy(button.gameObject);
            }
        }
        currentLevelButtons.Clear();
    }
    
    private void SpawnButtonsForLevel()
    {
        if (positionManager == null || buttonPrefab == null)
        {
            Debug.LogError("ButtonManager: Missing positionManager or buttonPrefab reference!");
            return;
        }
        
        // Use the new button position method
        List<Transform> buttonPositions = positionManager.GetRandomButtonPositions(buttonsPerLevel);
        
        for (int i = 0; i < buttonPositions.Count; i++)
        {
            Transform spawnPosition = buttonPositions[i];
            GameObject newButton = Instantiate(buttonPrefab, spawnPosition.position, spawnPosition.rotation);
            InteractiveButton buttonScript = newButton.GetComponent<InteractiveButton>();
            
            if (buttonScript != null)
            {
                currentLevelButtons.Add(buttonScript);
                Debug.Log($"Button {i + 1} spawned at position: {spawnPosition.name}");
            }
            else
            {
                Debug.LogError("ButtonManager: Button prefab doesn't have InteractiveButton component!");
                Destroy(newButton);
            }
        }
        
        if (buttonPositions.Count < buttonsPerLevel)
        {
            Debug.LogWarning($"ButtonManager: Could only spawn {buttonPositions.Count} buttons out of {buttonsPerLevel} requested.");
        }
    }
    
    public void OnButtonStateChanged()
    {
        // Count currently activated buttons
        int newActivatedCount = 0;
        foreach (InteractiveButton button in currentLevelButtons)
        {
            if (button != null && button.isActivated)
            {
                newActivatedCount++;
            }
        }
        
        activatedButtonsCount = newActivatedCount;
        
        Debug.Log($"Activated buttons: {activatedButtonsCount}/{buttonsPerLevel}");
        
        // Check if level is complete
        if (activatedButtonsCount >= buttonsPerLevel)
        {
            CompleteLevel();
        }
    }
    
    private void CompleteLevel()
    {
        Debug.Log($"Level {currentLevel} Complete!");
        
        // Clear current buttons
        ClearCurrentButtons();
        
        // Show game show question
        if (gameShowManager != null)
        {
            gameShowManager.StartNewQuestion();
        }
        
        currentLevel++;
    }
    
    public void OnQuestionAnsweredCorrectly()
    {
        // Called by GameShowManager when player answers correctly
        StartButtonLevel();
    }
    
    public void OnQuestionAnsweredWrong()
    {
        // Called by GameShowManager when player answers wrong
        // Keep same level, just restart it
        StartButtonLevel();
    }
    
    public int GetCurrentLevel()
    {
        return currentLevel;
    }
    
    public int GetActivatedButtonsCount()
    {
        return activatedButtonsCount;
    }
    
    public int GetTotalButtonsInLevel()
    {
        return buttonsPerLevel;
    }
}
