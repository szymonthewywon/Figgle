using UnityEngine;

public class littlefigglemanager : MonoBehaviour
{
    public Sprite deadLittleFiggle;
    private Sprite originalsprite;

    private void Awake()
    {
        originalsprite = GetComponent<Sprite>();
    }
    public void killLittleFiggle()
    {
        originalsprite = deadLittleFiggle;
    }
}
