using UnityEngine;
using UnityEngine.SceneManagement;

public class Buckie : MonoBehaviour
{
    // some code adapted from https://discussions.unity.com/t/mario-style-jumping/614135
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 4f;
    public float force = 4f;
    public float jumpTime;
    public float jumpTimeCounter;
    Animator animator;
    public Rigidbody2D rb2D;

    bool onGround = true;
    public static bool hasWon = false;
    public static Vector3 movedPos = new Vector3(14f, -3.35f, 0f);
    public static Vector3 start;
    public GameObject point, death, jump;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        jumpTimeCounter = jumpTime;
        start = gameObject.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        transform.Translate(Vector2.right * x * speed * Time.deltaTime);

        if (x > 0.05f) // going right
        {
            transform.localScale = new Vector3(-1, 1, 1);
            animator.SetBool("walking", true);
        }
        else if (x < -0.05f) // going left
        {
            transform.localScale = new Vector3(1, 1, 1);
            animator.SetBool("walking", true);
        }
        else
        {
            animator.SetBool("walking", false);
        }


        float y = Input.GetAxis("Vertical");
        if (y >= 0.01f && onGround == true)
        {
            rb2D.linearVelocity = new Vector2(rb2D.linearVelocity.x, force);
            animator.SetBool("jumping", true);
            Instantiate(jump);
        }
        else
        {
            jumpTimeCounter = 0;
            animator.SetBool("jumping", false); 
        }  
        }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // respawning whenever Buckie hits obstacle
        if (collision.CompareTag("Respawn"))
        {
            transform.position = start;
            GameManager.Score -= 10;
            GameManager.Lives -= 1;
            Instantiate(death);
        }
        if (collision.CompareTag("MiniGame"))
        {
            Instantiate(point);
            SceneManager.LoadScene("Mini-game");
        }
        // adds points to player's score when they reach the flag
        if (collision.CompareTag("Finish"))
        {
            hasWon = true;
            Instantiate(point);
        }
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            jumpTimeCounter = jumpTime;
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