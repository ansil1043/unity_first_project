using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using UnityEngine.UI;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance;

    [Header("JSON File")]
    public TextAsset textJSON;

    [System.Serializable]
    public class Level
    {
        public int id;
        public string scene;
    }

    [System.Serializable]
    public class LevelData
    {
        public Level[] levels;
    }

    public LevelData levelData = new LevelData();

    private List<Level> levels = new List<Level>();


    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadLevels();
    }

    void LoadLevels()
    {
        if (textJSON == null)
        {
            Debug.LogError("SceneLoader: JSON file not assigned!");
            return;
        }

        levelData = JsonUtility.FromJson<LevelData>(textJSON.text);

        if (levelData == null || levelData.levels == null || levelData.levels.Length == 0)
        {
            Debug.LogError("SceneLoader: No levels found in JSON!");
            return;
        }

        levels.Clear();
        levels.AddRange(levelData.levels);

        // Sort levels by ID to ensure correct order
        levels.Sort((a, b) => a.id.CompareTo(b.id));
    }

    public void LoadNextLevel()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        for (int i = 0; i < levels.Count; i++)
        {
            if (levels[i].scene == currentScene)
            {
                if (i + 1 < levels.Count)
                {
                    PlayerPrefs.SetInt("currentLevel", i + 1);
                    SceneManager.LoadScene(levels[i + 1].scene);
                }
                else
                {
                    Debug.Log("All levels completed!");
                }
                return;
            }
        }

        Debug.LogWarning("Current scene not found in level list!");
    }

   
}

