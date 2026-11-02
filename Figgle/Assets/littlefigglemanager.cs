using UnityEngine;

public class littlefigglemanager : MonoBehaviour
{
    public Sprite deadLittleFiggle;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
       
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void killLittleFiggle()
    {
        spriteRenderer.sprite = deadLittleFiggle;
    }
}
