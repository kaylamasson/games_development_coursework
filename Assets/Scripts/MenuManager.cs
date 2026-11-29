using UnityEngine;
using UnityEngine.SceneManagement;
public class MenuManager : MonoBehaviour
{

    public GameObject settingsPanel; 

    public AudioSource audioSource; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CloseSettings();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void LoadGame()
    {
        SceneManager.LoadScene("Rocky Level");
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true); 
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false); 
    }
}
