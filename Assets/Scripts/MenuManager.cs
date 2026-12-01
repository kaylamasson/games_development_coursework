using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class MenuManager : MonoBehaviour
{

    public GameObject settingsPanel; 

    public AudioSource audioSource; 

    public Slider textSizeSlider; 
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CloseSettings();

        textSizeSlider.value = 40; 
        
    }

    // Update is called once per frame
    void Update()
    {
        //check for key press
        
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

    public void ScaleText(TMP_Text text)
    {
        //set text size to slider value
        text.fontSize = textSizeSlider.value; 
    }


}
