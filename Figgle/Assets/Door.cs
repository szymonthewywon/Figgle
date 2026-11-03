using UnityEngine;

public class Door : MonoBehaviour
{
    public bool open;
    public Collider2D coll;
    public SpriteRenderer sprite;

    
    private void Update()
    {
        if (open)
        {
          coll.enabled = false;
          sprite.enabled = false;
        }
    }
}
