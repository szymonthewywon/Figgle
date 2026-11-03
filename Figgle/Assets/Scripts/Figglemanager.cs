using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Figglemanager : MonoBehaviour
{
    [Header("Figgle")]
    public Sprite[] figgles;
    public Image figglePic;

    public FiggleMove figgleMove;

    [Header("Mouth")]
    public Sprite[] mouths;
    public Image mouthPic;

    [Header("Dialogue UI")]
    public GameObject textBox;
    public TextMeshProUGUI textBoxText;

    [Header("Settings")]
    [SerializeField] private float talkDelay = 0.1f;

    private bool isInDialogue;
    private bool canChangingMouth = true;

    private List<DialogueEntry> currentDialogue;
    private int dialogueIndex;

    public bool IsInDialogue => isInDialogue;

    public void StartDialogue(List<DialogueEntry> dialogue)
    {
        if (isInDialogue || dialogue == null || dialogue.Count == 0)
            return;
        figgleMove._moveSpeed = 0f;
        currentDialogue = dialogue;
        dialogueIndex = 0;

        isInDialogue = true;

        textBox.SetActive(true);

        DisplayDialogueLine();
    }

    private void DisplayDialogueLine()
    {
        DialogueEntry entry = currentDialogue[dialogueIndex];

        textBoxText.text = entry.text;
        figglePic.sprite = figgles[(int)entry.emotion];

        figglePic.transform.SetAsFirstSibling();
    }

    private void NextDialogueLine()
    {
        dialogueIndex++;

        if (dialogueIndex < currentDialogue.Count)
        {
            DisplayDialogueLine();
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        isInDialogue = false;
        currentDialogue = null;

        textBox.SetActive(false);
        figglePic.sprite = figgles[0];
        figgleMove._moveSpeed = 5f;
    }

    private IEnumerator NextMouth()
    {
        canChangingMouth = false;

        yield return new WaitForSeconds(talkDelay);

        mouthPic.sprite = mouths[Random.Range(0, mouths.Length)];

        canChangingMouth = true;
    }

    private void Update()
    {
        if (!isInDialogue)
            return;

        
        if (Input.GetMouseButtonDown(0))
        {
            NextDialogueLine();
        }

        if (canChangingMouth && isInDialogue)
        {
            StartCoroutine(NextMouth());
        }
    }
}
