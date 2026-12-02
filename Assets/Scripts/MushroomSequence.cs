using System;
using JetBrains.Annotations;
using UnityEngine;

public class MushroomSequence : MonoBehaviour
{
    private bool sequenceComplete; 

    public GameObject rocketPart;
 
    private int mushroomCounter = 1; 

    public GameObject updatePanel;

    public AudioSource revealAudioSource;

    void Start()
    {
        sequenceComplete = false;

        rocketPart.SetActive(false); 

        
    }

    void Update()
    {
        if (!sequenceComplete)
        {
            if (mushroomCounter > 5)
            {
                SequenceComplete(); 
                sequenceComplete = true; 

            }
        }
        
    }


    void OnControllerColliderHit(ControllerColliderHit collision)
    {
        
        

        if (collision.gameObject.tag == "Mushroom")
        {
            if (collision.gameObject.name.Contains(mushroomCounter.ToString()))
            {
            
                mushroomCounter ++; 

            }
            
        }    
            
    }

    

    void SequenceComplete()
    {

        //Debug.Log("Oh! Looks like that did something...");
        revealAudioSource.Play(); 

        updatePanel.GetComponent<ShowUpdate>().ShowPanel();

        updatePanel.GetComponent<ShowUpdate>().SetUpdateText("Oh, looks like that did something...");


        rocketPart.SetActive(true); 
        
        //sequenceComplete = true;


        
    }
}
