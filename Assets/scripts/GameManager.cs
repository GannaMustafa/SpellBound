using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }

    public int inventory = 0;
    public int score = 0;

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
    }
    public void LoadScene(int SceneNo)
    {
        SceneManager.LoadScene(SceneNo);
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


}
