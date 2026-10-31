using UnityEngine;

public class DialogueStarter : MonoBehaviour
{
    public SerializableDictionary<string, Emotion> dialogue =
        new SerializableDictionary<string, Emotion>();
    public Figglemanager Figglemanager;

    private bool playerInRange = false;
    public GameObject player;
    private void Awake()
    {
        InitDialogue();
    }

    private void InitDialogue()
    {
        dialogue.Add("EVIL LAUGHTER (MUAHAHAHAHA)", Emotion.Evil);
        dialogue.Add("oh shit did i say that out loud?", Emotion.Idle);
        dialogue.Add("whatever", Emotion.Idle);
    }
}