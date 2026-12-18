using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //AK BOILERPLATE (This code was originally from game programming year 1 and its been modified since then by me) 

    private float horizontal;
    public float speed = 8f;

    [SerializeField] private Rigidbody2D rb;

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * speed, rb.linearVelocity.y);
    }

}
