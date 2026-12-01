using UnityEngine;

using TMPro;

public class RocketTrigger : MonoBehaviour
{

    public GameObject updatePanel;

    //public TMP_Text updateText; 

    private bool itemFound; 

    private double waitTime;

    public GameObject pickUpTextPanel;


    void Start()
    {
        updatePanel.SetActive(false);
    }

    void Update()
    {
        

    }
    

    void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Rocket Part")
        {
            other.gameObject.SetActive(false); 

            Debug.Log("item found");

            //hide the item pick up panel
            pickUpTextPanel.SetActive(false);

            updatePanel.GetComponent<ShowUpdate>().ShowPanel(); 
            updatePanel.GetComponent<ShowUpdate>().SetUpdateText("Item found!"); 

            
        }
    }
}
