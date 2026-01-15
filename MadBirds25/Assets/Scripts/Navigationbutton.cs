using UnityEngine;
using UnityEngine.SceneManagement;
public class Navigationbutton : MonoBehaviour
{
     public void StartGame()
    {
        if (PlayerPrefs.HasKey("currentLevel"))
        {
            int levelReached = PlayerPrefs.GetInt("currentLevel");
            SceneManager.LoadScene(levelReached);
            return;
        }
        else
        { 
            SceneManager.LoadScene(1);
        }
    }
       
        public void NextLevel()
    {
        int nextScene = SceneManager.GetActiveScene().buildIndex+1;
        PlayerPrefs.SetInt("currentLevel", nextScene);
        SceneManager.LoadScene(nextScene);
                
    }
    public void Backward()
    {
        int prevScene = SceneManager.GetActiveScene().buildIndex-1;
        PlayerPrefs.SetInt("currentLevel", prevScene);
        SceneManager.LoadScene(prevScene);
    }

    public void Home()
    {
            SceneManager.LoadScene(0);
    }

    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void Restart()
    {
        PlayerPrefs.SetInt("currentLevel", 1);
        SceneManager.LoadScene(1);
    }
}
