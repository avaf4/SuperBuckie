using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Balloon : MonoBehaviour
{

    public float upSpeed = 2f;
    
    AudioSource audioSource;
    Animator animator;


    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) )
        {
            GameManager.Score += 10;
            audioSource.Play();
            animator.SetTrigger("isPopped");

            Invoke("destroyBalloon", 0.5f);
        }
        if(transform.position.y > 5f)
        {
            destroyBalloon();
        }
        transform.Translate(0, upSpeed * Time.deltaTime, 0);
    }


    // private void BalloonReset()
    // {
    //     float randomX = Random.Range(-7.35f, 7.5f);
    //     transform.position = new Vector2(randomX, -7f);
    // }
    
    private void destroyBalloon()
    {
        Destroy(gameObject);
    }

}