using UnityEngine;
using UnityEngine.UI;

public class PlayerInteraction : MonoBehaviour
{
    public Animator animator;
    public enum InteractionType
    {
        Talk,
        Inspect,
        PickUp,
        Die,
        Explode,
        ItchHead,
        CallSecurity,
        Dance,
        Eat,
        Place,
        Press


    }

    [Header("UI")]
    [SerializeField] private GameObject dropdown;

    [Header("Interaction")]
    [SerializeField] private InteractionType selectedInteraction;
    [SerializeField] private GameObject player;
    [SerializeField] private GameObject securityPrefab;
    [SerializeField] private GameObject explosion;
    [SerializeField] private GameObject button;
    private bool dropdownOpen;

    private DialogueStarter currentDialogueStarter;
    private Figglemanager figglemanager;
    private ANNOYINGBUTTONANDDOORMANAGER doorManager;

    private void Start()
    {
        
        figglemanager = FindAnyObjectByType<Figglemanager>();
        doorManager = FindAnyObjectByType<ANNOYINGBUTTONANDDOORMANAGER>();
        dropdown.SetActive(false);
    }

    public void ToggleInteraction()
    {
        // Don't allow interactions during dialogue.
        if (currentDialogueStarter != null &&
            currentDialogueStarter.IsInDialogue)
        {
            return;
        }

        // Open dropdown.
        if (!dropdownOpen)
        {
            dropdown.SetActive(true);
            dropdownOpen = true;
        }
        else
        {
            // Execute selected interaction.
            ExecuteInteraction();

            dropdown.SetActive(false);
            dropdownOpen = false;
        }
    }

    public void SelectInteraction(int index)
    {
        selectedInteraction = (InteractionType)index;
    }

    private void ExecuteInteraction()
    {
        switch (selectedInteraction)
        {
            case InteractionType.Talk:
                if (currentDialogueStarter != null && currentDialogueStarter.gameObject.tag != "Dance")
                {
                    currentDialogueStarter.StartDialogue();
                }
                break;

            case InteractionType.Inspect:
                Inspect();
                break;

            case InteractionType.PickUp:
                PickUp();
                break;
            case InteractionType.Die:
                Die();
                break;
            case InteractionType.Explode:
                Die();
                break;
            case InteractionType.ItchHead:
                Die();
                break;
            case InteractionType.CallSecurity:
                Instantiate(securityPrefab, transform.position + new Vector3(0, 30,0), Quaternion.identity);
                break;
            case InteractionType.Dance:
                if (currentDialogueStarter != null && currentDialogueStarter.gameObject.tag == "Dance")
                {
                    animator.SetBool("isdancing", true);
                    currentDialogueStarter.StartDialogue();
                    Instantiate(securityPrefab, transform.position + new Vector3(0, 30, 0), Quaternion.identity);
                }
                break;
            case InteractionType.Eat:
                if (currentDialogueStarter.gameObject.tag == "Dance")
                {
                    currentDialogueStarter.gameObject.SetActive(false); 
                    Instantiate(button, transform.position, Quaternion.identity);
                }
                
                break;
            case InteractionType.Place:
                Debug.Log("Placing");
                break;
            case InteractionType.Press:
                if (currentDialogueStarter.gameObject.tag == "Button")
                {
                    currentDialogueStarter.StartDialogue();
                    doorManager.ButtonPressed();
                    currentDialogueStarter.gameObject.SetActive(false);

                }
                break;
        }
    }

    private void Inspect()
    {
        Debug.Log("Inspecting");
    }

    private void PickUp()
    {
        Debug.Log("Picking up");
    }

    private void Die()
    {
        Instantiate(explosion, transform.position, Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        DialogueStarter starter = other.GetComponent<DialogueStarter>();

        if (starter != null)
        {
            currentDialogueStarter = starter;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        DialogueStarter starter = other.GetComponent<DialogueStarter>();

        if (starter != null && currentDialogueStarter == starter)
        {
            currentDialogueStarter = null;
        }
    }
}