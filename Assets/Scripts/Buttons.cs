using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void Pause(GameObject pauseScreen)
    {
        if(Time.timeScale == 1f)
        {
            //Pause if game is playing
            Time.timeScale = 0f;
            pauseScreen.SetActive(true);
        }else if(Time.timeScale == 0f)
        {
            //Play if game is paused
            pauseScreen.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    //TODO: Use these function in first scene too if possible
    public void Exit()
    {
        Debug.Log("Game quits");
        Application.Quit();
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene(0);
        Destroy(GameObject.FindGameObjectWithTag("PlayerGameObject"));
    }

    public void Restart()
    {
        SceneManager.LoadScene(1); //Room-1
        //Restore health bar and canvas
        GameObject.FindGameObjectWithTag("Player").GetComponent<Player>().ResetPlayer();
    }
}
