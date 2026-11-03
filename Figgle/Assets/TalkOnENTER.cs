using UnityEngine;

public class TalkOnENTER : MonoBehaviour
{
    [SerializeField]private DialogueStarter dialogueStarter;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (dialogueStarter != null)
        {
            dialogueStarter.StartDialogue();
            dialogueStarter.hasTalked = true; // Set hasTalked to true after starting the dialogue
        }
    }
}
