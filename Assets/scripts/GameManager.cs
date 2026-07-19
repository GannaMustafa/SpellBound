using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }

    public int inventory = 0;
    public int score = 0;

    private const string InventoryKey = "Inventory";
    private const string ScoreKey = "Score";

    void Start()
    {
        if (Instance != null && Instance!=this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        Application.targetFrameRate = 60;
    }
    public void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
        if (name == "Astronaut") {

             AudioManager.instance.audioSource.volume = 0.4f;
        }
        else if (name == "MainMenu") {
            AudioManager.instance.audioSource.volume = 1.0f;
        }
    }
    public void LoadScene(int SceneNo)
    {
        SceneManager.LoadScene(SceneNo);
        AudioManager.instance.audioSource.volume = 0.4f;
    }
    public void AddScore(int amount)
    {
        score += amount;
    }
    public void AddInv(int amount =1)
    { 
        inventory += amount;
    }

    public void GameOver()
    {
        LoadScene(2);
    }
    public void Quit() 
    {
        Application.Quit();
    }
    public void SaveGame()
    {
        PlayerPrefs.SetInt("Inventory", inventory);
        PlayerPrefs.SetInt("Score", score);
    }

    public void LoadGame()
    {
        inventory = PlayerPrefs.GetInt("Inventory", 0);
        score = PlayerPrefs.GetInt("Score", 0);
    }
}