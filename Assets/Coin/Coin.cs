using UnityEngine;

public class Coin : MonoBehaviour
{
    public GameObject point;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Instantiate(point);
            Destroy(gameObject);
            GameManager.Score += 10;
        }
    }
}
