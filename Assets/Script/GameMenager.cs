using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMenager : MonoBehaviour
{
    public GameObject GameOverPanel;
    public GameObject WinPanel;
    public GameObject Patron;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Kazandin()
    {
       Patron.GetComponent<Animator>().Play("Patron_kaybetme");
        Cursor.lockState = CursorLockMode.None;
        WinPanel.SetActive(true);
        Time.timeScale = 0;


    }
    public void Kaybettin()
    {
        Cursor.lockState = CursorLockMode.None;
       GameOverPanel.SetActive(true);
       Time.timeScale = 0;
    }
    public void yenidenoyna()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(2);
    }
    public void Anamenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(1);
    }
}
