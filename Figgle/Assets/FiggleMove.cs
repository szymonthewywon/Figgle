using UnityEngine;

public class FiggleMove : MonoBehaviour
{
    Rigidbody2D _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        
    }

    private void Move(int speed, Vector3 Direction)
    {

    }
}
