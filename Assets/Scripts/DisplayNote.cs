using UnityEngine;

public class DisplayNote : MonoBehaviour
{
    public GameObject note;

    void Start()
    {
        note.SetActive(false);
    }
    


    public void ShowNote()
    {
        note.SetActive(true); 
    }

    public void HideNote()
    {
        note.SetActive(false); 
    }
}
