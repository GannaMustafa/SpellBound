using UnityEngine;

public class MainMenuButtons : MonoBehaviour
{
    public void StartGame()
    {
        GameManager.Instance.LoadScene("Astronaut");
    }

    public void QuitGame()
    {
        GameManager.Instance.Quit();
    }

}
