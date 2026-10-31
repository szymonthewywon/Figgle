using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioClip[] AudioClipList;
    [SerializeField] AudioSource SfxSource;
    [SerializeField] AudioSource TalkSource;
    Dictionary<string, Clip> AudioClips = new Dictionary<string, Clip>();
    Clip selectedClip;

    enum Clip
    {
        Wet,
        WHAAT,
        Woah,
        Woohoo,
        Yeah,
        Growl,
        Huh,
        Zombie,
        Grunt
    }

    private void Awake()
    {
        InitAudio();
    }

    void InitAudio()
    {
        AudioClips.Add("Wet", Clip.Wet);
        AudioClips.Add("WHAAT", Clip.WHAAT);
        AudioClips.Add("Woah", Clip.Woah);
        AudioClips.Add("Woohoo", Clip.Woohoo);
        AudioClips.Add("Yeah", Clip.Yeah);
        AudioClips.Add("Growl", Clip.Growl);
        AudioClips.Add("Huh", Clip.Huh);
        AudioClips.Add("Zombie", Clip.Zombie);
        AudioClips.Add("Grunt", Clip.Grunt);
    }

    public AudioClip GetClip(string key)
    {
        Clip thisClip = AudioClips[key];
        return AudioClipList[(int) thisClip];
    }

    public void PlayClip(string key)
    {
        SfxSource.resource = GetClip(key);
        SfxSource.Play();
    }

    public void FiggleTalk()
    {
        TalkSource.Play();
    }

    public void Update()
    {
        if (Input.GetKeyDown("f"))
        {
            FiggleTalk();
        }
    }


}
