using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class GameShowManager : MonoBehaviour
{
    public List<QuestionSO> allQuestions;
    public GameShowUI gameShowUI;
    public GameObject gameShowCanvas;
    public GameObject player;
    public EnemyManager enemyManager;

    private List<QuestionSO> availableQuestions;
    private QuestionSO currentQuestion;
    private bool isInButtonPhase = true; // Track if we're in button collection phase

    void Start()
    {
        // Start with the quiz active - this is the beginning of the game flow
        if (gameShowCanvas != null) gameShowCanvas.SetActive(true);
        if (player != null) player.SetActive(false);
        if (enemyManager != null) enemyManager.gameObject.SetActive(false);

        ResetAvailableQuestions();
        isInButtonPhase = false; // Start with quiz phase
        PresentRandomQuestion(); // Show first question immediately
    }

    private void ResetAvailableQuestions()
    {
        availableQuestions = new List<QuestionSO>(allQuestions);
    }

    public void StartNewQuestion()
    {
        // Called by ButtonManager when level is complete
        if (gameShowCanvas != null) gameShowCanvas.SetActive(true);
        if (player != null) player.SetActive(false);
        
        isInButtonPhase = false;
        PresentRandomQuestion();
    }

    private void PresentRandomQuestion()
    {
        if (availableQuestions.Count == 0)
        {
            Debug.Log("All questions answered! Resetting.");
            ResetAvailableQuestions();
        }

        int randomIndex = Random.Range(0, availableQuestions.Count);
        currentQuestion = availableQuestions[randomIndex];
        availableQuestions.RemoveAt(randomIndex);

        gameShowUI.DisplayQuestion(currentQuestion);
    }

    public void OnAnswerSelected(int answerIndex)
    {
        if (answerIndex == currentQuestion.correctAnswerIndex)
        {
            Debug.Log("Correct Answer! Presenting another question.");
            // Present another random question (not the current one)
            PresentRandomQuestion();
        }
        else
        {
            Debug.Log("Wrong Answer! Starting enemy encounter and button collection.");
            // Start enemy encounter with button collection phase
            StartEnemyEncounterWithButtons();
        }
    }

    private void ReturnToButtonPhase()
    {
        // Hide the game show UI and return to main game
        if (gameShowCanvas != null) gameShowCanvas.SetActive(false);
        if (player != null) player.SetActive(true);
        if (enemyManager != null) enemyManager.gameObject.SetActive(false);
        
        isInButtonPhase = true;
    }

    private void StartEnemyEncounter()
    {
        // Hide the game show UI and start the enemy encounter
        if (gameShowCanvas != null) gameShowCanvas.SetActive(false);
        if (player != null) player.SetActive(true);
        
        // Configure and start the enemy manager
        if (enemyManager != null)
        {
            enemyManager.SetupEncounter(currentQuestion.enemySprite, currentQuestion.numberOfEnemies);
        }
        
        isInButtonPhase = false;
    }

    private void StartEnemyEncounterWithButtons()
    {
        // Hide the game show UI and start the main game with enemy encounter
        if (gameShowCanvas != null) gameShowCanvas.SetActive(false);
        if (player != null) player.SetActive(true);
        
        // Configure and start the enemy manager with sprites from current question
        if (enemyManager != null)
        {
            enemyManager.SetupEncounter(currentQuestion.enemySprite, currentQuestion.numberOfEnemies);
        }
        
        // Start button collection phase - notify button manager to spawn buttons
        GameObject buttonManagerObj = GameObject.Find("ButtonManager");
        if (buttonManagerObj != null)
            buttonManagerObj.SendMessage("StartButtonLevel", SendMessageOptions.DontRequireReceiver);
        
        isInButtonPhase = true;
    }

    public void OnEnemyEncounterComplete()
    {
        // Called when player defeats all enemies
        // Return to button collection phase with same level
        ReturnToButtonPhase();
        
        // Notify button manager to restart current level
        GameObject buttonManagerObj = GameObject.Find("ButtonManager");
        if (buttonManagerObj != null)
            buttonManagerObj.SendMessage("OnQuestionAnsweredWrong", SendMessageOptions.DontRequireReceiver);
    }

    public bool IsInButtonPhase()
    {
        return isInButtonPhase;
    }
}
