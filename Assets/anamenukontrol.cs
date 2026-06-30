using UnityEngine;
using UnityEngine.SceneManagement;

public class anamenukontrol : MonoBehaviour
{
    public GameObject EminmisinPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

   public void OyunaBasla()
    {
        SceneManager.LoadScene(2);
    }

    public void cikis()
    {
        EminmisinPanel.SetActive(true);
        //Application.Quit();
    }
    public void cikisCevap(string cevap)
    {
        switch (cevap)
        {
            case "evet":
                Application.Quit();
                break;
            case "hayir":
                EminmisinPanel.SetActive(false);
                break;
        }
    }
}
