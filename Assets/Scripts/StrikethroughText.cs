using UnityEngine;
using TMPro; 
public class StrikethroughText : MonoBehaviour
{
    public TMP_Text text; 

    public void ScoreOut()
    {

    string STRIKE_START = "<s>";
    string STRIKE_END = "</s>";
    string output = STRIKE_START + text.text + STRIKE_END; 

    text.SetText(output); 

    }

}