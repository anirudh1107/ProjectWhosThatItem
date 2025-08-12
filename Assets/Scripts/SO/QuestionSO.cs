using UnityEngine;

[CreateAssetMenu(fileName = "Question", menuName = "GameShow/Question")]
public class QuestionSO : ScriptableObject
{
    [Header("Question Data")]
    public Sprite gameShowSprite;
    public string[] options = new string[4];
    [Range(0, 3)]
    public int correctAnswerIndex;

    [Header("Consequence Data")]
    public Sprite enemySprite;
    public int numberOfEnemies;
}
