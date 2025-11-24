using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelComplete : MonoBehaviour
{
    public int completeLevelIndex;
    public void OnLevelFinished()
    { 
        QuizLevelSelector.LevelIndex = completeLevelIndex;
        SceneManager.LoadScene("QuizScene");
    }
}
