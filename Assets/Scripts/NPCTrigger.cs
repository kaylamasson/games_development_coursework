using UnityEngine;
using UnityEngine.InputSystem;
using TMPro; 

public class NPCTrigger : MonoBehaviour
{

    public InputActionReference talk;

    private bool trigger = false;
  
    public GameObject dialoguePanel; 

    private bool dialogueDisplayed = false;

    public GameObject talkPanel; 

    private int dialogueCounter;

    public TMP_Text dialogueText; 

    // public string [] welcomeDialogue = new string[]{"Oh, finally, you're awake!",
    //                                                 "Your ship took some damage...",
    //                                                 "Here, I made a list of the missing parts",
    //                                                 "You can view them by pressing <u>tab</u>"} ;

    string[] welcomeDialogue = new string[] {"Oh, finally, you're awake!", 
    "Your ship took some damage...", 
    "Here, I made a list of the missing parts",
    "You can view them by pressing <u>TAB</u>"};

    void Start()
    {

        talkPanel.SetActive(false);

        dialoguePanel.SetActive(false);

        dialogueCounter = 0; 
        

    }


    void OnEnable()
    {
        talk.action.performed += TalkPressed;
    }

    void OnDisable()
    {
        talk.action.performed -= TalkPressed;
    }

    void TalkPressed(InputAction.CallbackContext obj)
    {

        if (trigger)
        {
            //if player is in trigger zone and presses E
            Debug.Log(" E PRESSED "); 
            DisplayDialogue(); 

            // if (!dialogueDisplayed)
            // {          
            //     ShowDialogue();
            // } 
            // else
            // {
            //     HideDialogue();
            // }
        }

        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            ShowPanel(); 

            //only pick up item if player is within trigger zone
            trigger = true;

            //Debug.Log("Talk? \n");
        }
        
    }

    void DisplayDialogue()
    {
        
        if (dialogueCounter < welcomeDialogue.Length)
        {
            HidePanel();

            //show dialogue panel
            dialoguePanel.SetActive(true); 

            //set text to dialogue in array
            dialogueText.SetText(welcomeDialogue[dialogueCounter]); 

            //increase counter for array
            dialogueCounter ++;
        } else
        {
            //hide dialogue panel
            HideDialogue();

            //reset dialogue counter 
            dialogueCounter = 0; 
        }
         
    }

    void ShowDialogue()
    {
        HidePanel();

        dialoguePanel.SetActive(true);

        dialogueText.SetText(welcomeDialogue[dialogueCounter]); 

        dialogueDisplayed = true;
    }

    void HideDialogue()
    {
        //ShowPanel();
        dialoguePanel.SetActive(false);
        dialogueDisplayed = false;
    }


    void OnTriggerExit(Collider other)
    {
        HidePanel(); 
        HideDialogue();

        trigger = false;
    }


    void ShowPanel()
    {
        talkPanel.SetActive(true);
    }

    void HidePanel()
    {
        talkPanel.SetActive(false);
    }

    


}
