using UnityEngine;

public class plunger : MonoBehaviour
{
    public bool entered;
    private bool buttonInstantiated = false;
    public GameObject button;
    public GameObject securtiy;
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("edaeodaskdpsadsa");
        if (other.CompareTag("Player"))
        {
            entered = true;
            if (!buttonInstantiated)
            {
                Instantiate(button, transform.position, transform.rotation);
                Instantiate(securtiy, transform.position - new Vector3(0, 30, 0), transform.rotation);
                buttonInstantiated = true;
            }
        }
    }
}
