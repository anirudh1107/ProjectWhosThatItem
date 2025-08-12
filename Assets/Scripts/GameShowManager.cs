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

    void Start()
    {
        // Start with the quiz active and the main game disabled
        if (gameShowCanvas != null) gameShowCanvas.SetActive(true);
        if (player != null) player.SetActive(false);
        if (enemyManager != null) enemyManager.gameObject.SetActive(false);

        ResetAvailableQuestions();
        PresentRandomQuestion();
    }

    private void ResetAvailableQuestions()
    {
        availableQuestions = new List<QuestionSO>(allQuestions);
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
            Debug.Log("Correct Answer!");
            // Present another question
            PresentRandomQuestion();
        }
        else
        {
            Debug.Log("Wrong Answer! Starting enemy game.");
            // Transition to the enemy game
            StartEnemyEncounter();
        }
    }

    private void StartEnemyEncounter()
    {
        // Hide the game show UI and start the main game
        if (gameShowCanvas != null) gameShowCanvas.SetActive(false);
        if (player != null) player.SetActive(true);
        
        // Configure and start the enemy manager
        if (enemyManager != null)
        {
            enemyManager.SetupEncounter(currentQuestion.enemySprite, currentQuestion.numberOfEnemies);
        }
    }
}
