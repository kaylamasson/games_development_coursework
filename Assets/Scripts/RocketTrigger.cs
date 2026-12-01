using UnityEngine;

using TMPro;

public class RocketTrigger : MonoBehaviour
{
    public GameObject rocket_fixed; 
    public GameObject rocket_broken; 

    public GameObject updatePanel;
    public GameObject pickUpTextPanel;
    public int piecesFound; 


    void Start()
    {
        updatePanel.SetActive(false);

        piecesFound = 0; 
    }

    void Update()
    {
        if (piecesFound == 3)
        {
            FixRocket(); 

        }

    }
    

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Rocket Part")
        {

            piecesFound ++; 

            //updates checklist and scores out item 
            other.gameObject.GetComponent<StrikethroughText>().ScoreOut(); 

            //hide rocket part item
            other.gameObject.SetActive(false); 


            //hide the item pick up panel
            pickUpTextPanel.SetActive(false);

            //trigger feedback update text 
            updatePanel.GetComponent<ShowUpdate>().ShowPanel(); 
            updatePanel.GetComponent<ShowUpdate>().SetUpdateText("Item found!"); 

            
        }
    }

    void FixRocket()
    {
        //hide wreckage and show fixed rocket
        rocket_broken.SetActive(false); 
        rocket_fixed.SetActive(true); 


        //trigger feedback update text
        updatePanel.GetComponent<ShowUpdate>().ShowPanel(); 
        updatePanel.GetComponent<ShowUpdate>().SetUpdateText("You fixed the rocket"); 

        
    }
}
