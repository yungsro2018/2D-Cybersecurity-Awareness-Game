using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public QuizDatabase quizDB;

    public TextMeshProUGUI questionText;
    public Button[] answerButtons;  // 4 buttons
    public TextMeshProUGUI[] answerTexts; // text inside buttons
    public Button continueButton;
    public TextMeshProUGUI feedbackText;
    public TextMeshProUGUI scoreText;

    public Button nextButton;

    int currentQuestionIndex = 0;
    Question currentQuestion;

    int score = 0;

    void Start()
    {

        nextButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);
        LoadQuestion();
        UpdateScoreUI();
    }

    void LoadQuestion()
    {
        currentQuestion = quizDB.questions[currentQuestionIndex];

        questionText.text = currentQuestion.questionText;

        for (int i = 0; i < 4; i++)
        {
            answerTexts[i].text = currentQuestion.answers[i];
            int index = i; // local copy
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }
        feedbackText.alpha = 0;
    }

    void OnAnswerSelected(int selectedIndex)
    {
        bool isCorrect = selectedIndex == currentQuestion.correctAnswerIndex;

        if (isCorrect)
        {
            feedbackText.text = "Correct!";
            feedbackText.color = Color.green;
            score++;
            UpdateScoreUI();
        }
        else
        {
            feedbackText.text = "Wrong!";
            feedbackText.color = Color.red;
        }

        // Show the text
        feedbackText.alpha = 1;

        if (isCorrect)
        {
            score++;
        }

        // disable all buttons
        foreach (Button btn in answerButtons)
            btn.interactable = false;

        nextButton.gameObject.SetActive(true);
        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(NextQuestion);
    }

    void UpdateScoreUI()
    {
        scoreText.text = "Correct: " + score + " / " + quizDB.questions.Count;
    }

    void NextQuestion()
    {
        currentQuestionIndex++;

        if (currentQuestionIndex >= quizDB.questions.Count)
        {
            EndQuiz();
            return;
        }

        foreach (Button btn in answerButtons)
            btn.interactable = true;

        nextButton.gameObject.SetActive(false);
        LoadQuestion();
    }

    void EndQuiz()
    {
        nextButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(true);
        continueButton.onClick.RemoveAllListeners();
        continueButton.onClick.AddListener(() =>
        {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
        });
    }
}