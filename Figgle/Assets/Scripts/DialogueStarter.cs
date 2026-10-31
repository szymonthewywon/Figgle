using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueEntry
{
    [TextArea(2, 5)]
    public string text;
    public Emotion emotion;
}

public class DialogueStarter : MonoBehaviour
{
    [Header("Dialogue")]
    [SerializeField] private List<DialogueEntry> dialogue = new List<DialogueEntry>();

    [Header("References")]
    [SerializeField] private Figglemanager figglemanager;

    private bool playerInRange;

    private void Update()
    {
        if (!playerInRange)
            return;
        if (figglemanager == null || figglemanager.IsInDialogue)
            return;
        
        if (Input.GetKeyDown(KeyCode.E))
        {
            figglemanager.StartDialogue(dialogue);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
}