using UnityEngine;

public class FiggleMove : MonoBehaviour
{
    Rigidbody2D _rb;
    private Vector2 _moveInput;
    [SerializeField]private float _moveSpeed;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        _moveInput.x = Input.GetAxisRaw("Horizontal");
        _moveInput.y = Input.GetAxisRaw("Vertical");

        _moveInput.Normalize();

    }
    private void FixedUpdate()
    {
        Move(_moveSpeed, _moveInput);
    }
    private void Move(float speed, Vector2 direction)
    {
        _rb.linearVelocity = direction * speed;
    }
}
