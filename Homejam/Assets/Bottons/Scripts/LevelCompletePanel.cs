using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompletePanel : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button nextLevelButton;
    [SerializeField] private Button menuButton;

    [Header("Settings")]
    [SerializeField] private string menuSceneName = "MainMenu";
    [SerializeField] private string[] levelScenes; 
    [Header("UI Elements")]
    [SerializeField] private Text levelCompleteText;
    [SerializeField] private string levelCompleteMessage = "Level Complete!";

    private int currentLevelIndex;

    void Start()
    {
        currentLevelIndex = GetCurrentLevelIndex();

        if (levelCompleteText != null)
            levelCompleteText.text = levelCompleteMessage;

        if (nextLevelButton != null)
            nextLevelButton.onClick.AddListener(LoadNextLevel);

        if (menuButton != null)
            menuButton.onClick.AddListener(GoToMenu);

        if (currentLevelIndex >= levelScenes.Length - 1)
        {
            if (nextLevelButton != null)
                nextLevelButton.interactable = false;
        }
    }

    int GetCurrentLevelIndex()
    {
        string currentScene = SceneManager.GetActiveScene().name;
        for (int i = 0; i < levelScenes.Length; i++)
        {
            if (levelScenes[i] == currentScene)
                return i;
        }
        return 0;
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;
        int nextLevelIndex = currentLevelIndex + 1;

        if (nextLevelIndex < levelScenes.Length)
        {
            SceneManager.LoadScene(levelScenes[nextLevelIndex]);
        }
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }
}