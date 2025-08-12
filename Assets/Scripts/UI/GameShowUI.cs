using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameShowUI : MonoBehaviour
{
    public GameShowManager gameShowManager;
    public Image questionImage;

    [Header("Answer Option 1")]
    public Button answerButton1;
    public TMP_Text answerText1;

    [Header("Answer Option 2")]
    public Button answerButton2;
    public TMP_Text answerText2;

    [Header("Answer Option 3")]
    public Button answerButton3;
    public TMP_Text answerText3;

    [Header("Answer Option 4")]
    public Button answerButton4;
    public TMP_Text answerText4;


    void Start()
    {
        answerButton1.onClick.AddListener(() => OnButtonClick(0));
        answerButton2.onClick.AddListener(() => OnButtonClick(1));
        answerButton3.onClick.AddListener(() => OnButtonClick(2));
        answerButton4.onClick.AddListener(() => OnButtonClick(3));
    }

    public void DisplayQuestion(QuestionSO question)
    {
        if (question == null) return;

        questionImage.sprite = question.gameShowSprite;

        answerText1.text = question.options[0];
        answerText2.text = question.options[1];
        answerText3.text = question.options[2];
        answerText4.text = question.options[3];
    }

    private void OnButtonClick(int index)
    {
        gameShowManager.OnAnswerSelected(index);
    }
}
