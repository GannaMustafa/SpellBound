using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private PlayerCamera playerLook;

    void Start()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        TogglePause();
    }

    public void TogglePause()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (pauseMenuUI.activeSelf)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }
    }
     
    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        playerLook.enabled = true;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        playerLook.enabled = false;
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        GameManager.Instance.SaveGame();
        GameManager.Instance.LoadScene("MainMenu");
    }

    public void SaveUI()
    {
        GameManager.Instance.SaveGame();
    }
}
