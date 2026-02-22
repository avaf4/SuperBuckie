using UnityEngine;

public class deletion : MonoBehaviour
{
    public float time = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("delete", time);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void delete()
    {
        Destroy(gameObject);
    }
}
