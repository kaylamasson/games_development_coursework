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

        if (!PlayerPrefs.HasKey("fontSize"))
        {
            PlayerPrefs.SetFloat("fontSize", 40f); 
            Load();
        } else
        {
            Load(); 
        }

    }

    // Update is called once per frame
    void Update()
    {
        //check for key press
        
    }

    public void LoadMenu()
    {
        SceneManager.LoadScene("Menu");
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
        Save(); 
    }

    void Load()
    {
        textSizeSlider.value = PlayerPrefs.GetFloat("fontSize");
    }

    void Save()
    {
        PlayerPrefs.SetFloat("fontSize", textSizeSlider.value);
    }


}
