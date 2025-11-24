using UnityEngine;
using UnityEngine.SceneManagement;

public class GameComplete : MonoBehaviour
{   
    public void PlayAgain()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadSceneAsync(0);
    }
}
