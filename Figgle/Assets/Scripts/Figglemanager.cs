using NUnit.Framework;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Figglemanager : MonoBehaviour
{
    public Sprite[] figgles;
    public Image figglePic;
    public Sprite[] mouths;
    public Image mouthPic;

    [SerializeField] private float talkDelay = 0.1f;
    public bool isTalking;
    private bool isChangingMouth = true;

    enum Emotion
    {

        Happy,
        Sad,
        Angry,
        Surprised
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
        
    }


    private void Update()
    {
        if (isChangingMouth && isTalking)
        {
            StartCoroutine(NextMouth());
        }
    }
    

}
