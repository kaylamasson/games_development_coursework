using UnityEngine;

using TMPro;

public class ShowUpdate : MonoBehaviour
{
    public GameObject updatePanel;

    public TMP_Text updateText;

    private double waitTime; 

    private bool updateShown; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      updatePanel = this.gameObject;  
    }

    // Update is called once per frame
    void Update()
    {

        if (updateShown)
        {
        waitTime += Time.deltaTime; 

            if (waitTime > 3)
            {
                updatePanel.SetActive(false);
                updateShown = false; 

                waitTime = 0;
            }
        }
    }

    public void ShowPanel()
    {
        updatePanel.SetActive(true);

        updateShown = true;

        
    }

    public void SetUpdateText(string text)
    {
        updateText.SetText(text);
    }
}
