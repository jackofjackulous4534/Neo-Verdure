using UnityEngine;

[CreateAssetMenu(fileName = "GameDialogue", menuName = "Scriptable Objects/GameDialogue")]
public class GameDialogue : ScriptableObject
{
    [TextArea] public string[] Sentances;
}
