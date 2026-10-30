using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Figglemanager : MonoBehaviour
{
    public Sprite[] figgles;
    public Image figglePic;
    public Sprite[] mouths;
    public Image mouthPic;

    public GameObject textBox;

    [SerializeField] private float talkDelay = 0.1f;
    public bool isTalking;
    private bool isChangingMouth = true;

    enum Emotion
    {
        Idle,
        Happy,
        Sad,
        Angry,
        Evil
    }
    // each enum corresponds to the value of the emotion in the array of sprites, so Idle = 0, Happy = 1, Sad = 2, Angry = 3, Evil = 4

    //DIALOGUE

    Dictionary<string, Emotion> introDialogue = new Dictionary<string, Emotion>();

    private void Awake()
    {
        InitDialogue();
    }

    void InitDialogue()
    {
        introDialogue.Add("EVIL LAUGHTER (MUAHAHAHAHA)", Emotion.Evil);
        introDialogue.Add("oh shit did i say that out loud?", Emotion.Idle);
        introDialogue.Add("whatever", Emotion.Idle);
        introDialogue.Add("OKAY you know what to do", Emotion.Idle);
        introDialogue.Add("...", Emotion.Idle);
        introDialogue.Add("What are you standing around for? Were you born yesterday or something?", Emotion.Angry);
        introDialogue.Add("ohhhhhh yeah you were lol i forgot i JUST homunculised you", Emotion.Happy);
        introDialogue.Add("i should create a homunculus for explaining things to homunculi", Emotion.Idle);
        introDialogue.Add("shit okay uhhhhhh i have this somethere", Emotion.Idle);
    }


    IEnumerator NextMouth()
    {
        isChangingMouth = false;
        yield return new WaitForSeconds(talkDelay);
        mouthPic.sprite = mouths[Random.Range(0, mouths.Length)];
        isChangingMouth = true;
    }

    private void ChangeEmotion(Emotion emotion)
    {
        mouthPic.sprite = mouths[(int)emotion];
    }

    private void ToggleTextBox()
    {

    }

    private void Update()
    {
        if (isChangingMouth && isTalking)
        {
            StartCoroutine(NextMouth());
        }
    }
    

}
