using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class TextBox : MonoBehaviour
{
    [SerializeField] GameObject _continueTextIcon;
    [Required] [SerializeField] TMP_Text _textDisplay;

    [MinValue(0f)] [SerializeField] float _textAnimateSpeed = 20f;
    [TextArea] [SerializeField] string[] _sentances;
    private int _currentSentance = -1;

    private bool _loopText = false;

    private bool _isAnimating = false;
    private Coroutine _currentAnimatingCoroutine;

    public event Action FinalSentanceFinished;

    private Dictionary<char, float> _charTimeMultipliers = new()
    {
        {'.', 6f},
        {'?', 7f},
        {'!', 7f},
        {',', 4f},
    };

    private void Start()
    {
        if (_continueTextIcon) _continueTextIcon.SetActive(false);
    }

    //[Button("TEST NEXT LINE", enabledMode: EButtonEnableMode.Playmode)]
    public void NextSentance()
    {
        if (!gameObject.activeSelf) return;

        // If currently animating, skip animating.
        if (_isAnimating)
        {
            StopAnimatingText();
            _textDisplay.text = _sentances[_currentSentance];
            return;
        }

        // Loop Sentances if enabled and send message that we reached the final sentance.
        if (_currentSentance + 1 > _sentances.Count() - 1)
        {
            FinalSentanceFinished?.Invoke();
            if (!_loopText) return;
            _currentSentance = -1;
        }

        // Start animating new sentance.
        _currentSentance++;
        _textDisplay.text = "";
        StopAnimatingText();
        _currentAnimatingCoroutine = StartCoroutine(AnimateText());
    }
    public void SetupTextBox(GameDialogue dialogue)
    {
        if (!gameObject.activeSelf) return;
        ResetTextBox();
        _sentances = dialogue.Sentances;
        NextSentance();
    }

    private void ResetTextBox()
    {
        StopAnimatingText();
        _currentSentance = -1;
        _textDisplay.text = "";
    }

    private void StopAnimatingText()
    {
        if (_currentAnimatingCoroutine != null)
        {
            StopCoroutine(_currentAnimatingCoroutine);
            _currentAnimatingCoroutine = null;
        }
        _isAnimating = false;

        if (_continueTextIcon) _continueTextIcon.SetActive(true);
    }

    private IEnumerator AnimateText()
    {
        _isAnimating = true;
        if (_continueTextIcon) _continueTextIcon.SetActive(false);

        foreach (char character in _sentances[_currentSentance].ToCharArray())
        {
            _textDisplay.text += character;
            float charTimeMult = 1f;
            if (_charTimeMultipliers.ContainsKey(character)) charTimeMult = _charTimeMultipliers[character];
            yield return new WaitForSecondsRealtime((1f/_textAnimateSpeed) * charTimeMult);
        }

        _currentAnimatingCoroutine = null;
        StopAnimatingText();
    }
}
