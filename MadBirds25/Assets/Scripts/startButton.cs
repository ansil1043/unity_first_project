using UnityEngine;
using UnityEngine.SceneManagement;

public class startButton : MonoBehaviour
{
    public void startGame()
    {
        if (PlayerPrefs.HasKey("CurrentLevel"))
        {
            string levelName = PlayerPrefs.GetString("CurrentLevel");
            Debug.Log(levelName);
            SceneManager.LoadScene(levelName);
        }
        else
        {
            SceneManager.LoadScene("Level1");
        }
    }
    public void restartGame()
    {
        PlayerPrefs.DeleteKey("CurrentLevel");
        SceneManager.LoadScene("level 1");
    }
}
