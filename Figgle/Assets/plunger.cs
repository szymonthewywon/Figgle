using UnityEngine;

public class plunger : MonoBehaviour
{
    public bool entered;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("edaeodaskdpsadsa");
        if (other.CompareTag("Player"))
        {
            entered = true;
        }
    }
}
