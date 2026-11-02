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


    [Header("Settings")]
    [SerializeField] private bool repeatable;

    private bool playerInRange;
    public bool hasTalked;

    public bool IsInDialogue =>
        figglemanager != null && figglemanager.IsInDialogue;

    private void Start()
    {
        figglemanager = FindAnyObjectByType<Figglemanager>();
    }
    public void StartDialogue()
    {
        if (!playerInRange)
            return;

        if (figglemanager == null || figglemanager.IsInDialogue)
            return;

        if (!repeatable && hasTalked)
            return;

        figglemanager.StartDialogue(dialogue);

        hasTalked = true;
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