using UnityEngine;

public class Security : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private float speed = 5f;

 private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void GoToPlayer()
    {
        Vector2 direction = (player.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }
    private void Move(Vector2 direction)
    {
        rb.linearVelocity = direction * speed;
    }

    void Update()
    {
        GoToPlayer();
    }
}
