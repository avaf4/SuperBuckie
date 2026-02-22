using UnityEngine;

public class Buckie : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 4f;
    public float force = 4f;
    Animator animator;
    public Rigidbody2D rb2D;

    bool onGround = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.right * x * speed * Time.deltaTime);

        if (x > 0.05f) // going right
        {
            transform.localScale = new Vector3(1, 1, 1);
            animator.SetBool("walking", true);
        }
        else if (x < -0.05f) // going left
        {
            transform.localScale = new Vector3(-1, 1, 1);
            animator.SetBool("walking", true);
        }
        else
        {
            animator.SetBool("walking", false);
        }


        float y = Input.GetAxis("Vertical");
        if (y > 0.01f && onGround == true)
        {
            rb2D.AddForce(force * Vector2.up);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = false;
        }
    }
}