using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

using TMPro;

public class PickUpItems : MonoBehaviour
{

    public InputActionReference pickUp;

    private bool trigger = false;

    private Transform item; 

    public GameObject pickUpTextPanel;

    public GrabObject grabObject; 

    public Transform objectGrabPointTransform; 

    private bool holdingItem;

    public TMP_Text grabText; 



    



    void Start()
    {
        pickUpTextPanel.SetActive(false); 

        holdingItem = false; 

        grabText.SetText("Q - Pick Up");


    }

    void Update()
    {
        //Debug.Log(holdingItem);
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
        //run when Q is pressed - key for picking up items

        
        

        if (!holdingItem)
        {

            if (trigger)
            {
                grabObject = item.GetComponent<GrabObject>(); 
                grabObject.Grab(objectGrabPointTransform);
                holdingItem = true;
                grabText.SetText("Q - Drop");

            }
 
        } else
        {
            grabObject.Drop();
            holdingItem = false; 
            grabText.SetText("Q - Pick Up");

             
        }
        

            //hide item if player is within range
            //HideItem(); 

        
    
        
    }

    void OnTriggerEnter(Collider other)
    {
        if ((other.tag == "Item") && (this.gameObject.GetComponent<PickUpNote>().getNoteDisplayed() == false))
        {
            ShowPanel(); 

            //get the parent object of the trigger zone - the game object
            item = other.gameObject.transform.parent;

            //only pick up item if player is within trigger zone
            trigger = true;

            

        }
        
    }

    void OnTriggerExit(Collider other)
    {
        HidePanel();

        trigger = false;
    }

    void HideItem()
    {

        Debug.Log("You picked up an item.");

        item.gameObject.SetActive(false);

        trigger = false;

        HidePanel(); 

    }

    void ShowPanel()
    {
        pickUpTextPanel.SetActive(true);
    }

    void HidePanel()
    {
        pickUpTextPanel.SetActive(false);
    }

    public bool getHoldingItem()
    {
        return holdingItem; 
    }

}
