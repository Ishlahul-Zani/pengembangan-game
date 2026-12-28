using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{   
    public GameObject ButtonDisable;
    public GameObject pauseMenuUI;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseMenuUI.SetActive(true);
            ButtonDisable.SetActive(false);
            Time.timeScale = 0f;
        }
    }
    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        ButtonDisable.SetActive(false);
        Time.timeScale = 0f;
    }
    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        ButtonDisable.SetActive(true);
        Time.timeScale = 1f;
    }
    public void Menu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
