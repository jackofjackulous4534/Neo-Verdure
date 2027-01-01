using TMPro;
using UnityEngine;

public class TextBox : MonoBehaviour
{
    [SerializeField] TMP_Text _textDisplay;
    [TextArea]
    [SerializeField] string[] _sentances;

    private bool _isAnimating = false;

    private void Start()
    {
        _textDisplay.text = "RUNTIME TEXT DISPLAY TEXT";
    }

    
}
