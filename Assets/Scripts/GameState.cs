using StarterAssets;
using UnityEngine;
using UnityEngine.UI;

public class GameState : MonoBehaviour
{
    public Camera miniMap;

    public GameObject settingsPanel;

    public Toggle mapToggle; 

    public GameObject player; 





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        miniMap.enabled = false;     
        CloseSettings();

    }

    void Update()
    {
        if (Input.GetKeyDown("tab"))
        {
            if (!settingsPanel.activeSelf)
            {
                OpenSettings();
            } else
            {
                CloseSettings(); 
            }
        } 
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true); 
        PauseGame();
        ShowCursor();
        LockCameraPosition(); 


    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        ResumeGame(); 
        HideCursor(); 
        UnlockCameraPosition();

    }

    public void ToggleMiniMap()
    {
        
        if (mapToggle.isOn)
        {
            miniMap.enabled = true;
        } else
        {
            miniMap.enabled = false;
        }

        //Debug.Log("tab pressed"); 
        // if (miniMap.enabled == true)
        // {
        //     miniMap.enabled = false;
        //     //Debug.Log("map hidden");

        // } else
        // {
        //     miniMap.enabled = true;
        //     //Debug.Log("map shown");

        // }
    }

    public void LockCameraPosition()
    {
        player.GetComponent<ThirdPersonController>().LockCameraPosition = true;

    }

    public void UnlockCameraPosition()
    {
        player.GetComponent<ThirdPersonController>().LockCameraPosition = false;

    }

    public void ShowCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void HideCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void PauseGame()
    {
        Time.timeScale = 0;

    }

    public void ResumeGame()
    {
        Time.timeScale = 1;

    }
}
