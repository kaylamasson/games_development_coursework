using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PickUpNote : MonoBehaviour
{

    public InputActionReference pickUp;

    private bool trigger = false;
  
    private GameObject note; 

    private bool noteDisplayed = false;

    public GameObject lookPanel; 

    public GameState gsm; 

    public AudioSource paperAudioSource;


    void Start()
    {
        //note.SetActive(false);
    }


    void OnEnable()
    {
        pickUp.action.performed += PickUpPressed;
    }

    void OnDisable()
    {
        pickUp.action.performed -= PickUpPressed;
    }

    void PickUpPressed(InputAction.CallbackContext obj)
    {

        if (trigger)
        {
            if (!noteDisplayed)
            {          
                ShowNote();
            } else
            {
                HideNote();
            }
        }

        
    }

    void OnTriggerEnter(Collider other)
    {
        if ((other.tag == "Note") && (this.gameObject.GetComponent<PickUpItems>().getHoldingItem() == false))
        {

            note = other.gameObject; 

            ShowPanel(); 


            //only pick up item if player is within trigger zone
            trigger = true;
        }
        
    }

    void OnTriggerExit(Collider other)
    {
        HidePanel(); 
        trigger = false;
    }

    void ShowNote()
    {
        HidePanel();

        paperAudioSource.Play();
        
        note.GetComponent<DisplayNote>().ShowNote(); 


        //note.SetActive(true); 

        noteDisplayed = true;

        gsm.LockCameraPosition();
        gsm.PauseGame(); 
        
    }

    void HideNote()
    {
        note.GetComponent<DisplayNote>().HideNote();

        noteDisplayed = false;
        gsm.UnlockCameraPosition(); 
        gsm.ResumeGame(); 
    }

    void ShowPanel()
    {
        lookPanel.SetActive(true);
    }

    void HidePanel()
    {
        lookPanel.SetActive(false);
    }


    public bool getNoteDisplayed()
    {
        return noteDisplayed; 
    }
    


}
