using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MiniGameManager : MonoBehaviour
{
    public TMP_Text TxtScore, time;
    public GameObject BalloonPrefab;

    public float MaxX = 6f;
    public float MaxY = 5f;

    float xSpawn;
    float futureTime;
    float randomTime;
    float playTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Invoke("spawnBalloons", 1);

        float xSpawn = Random.Range(-MaxX, MaxX);

        futureTime = Time.time + 1f;
        
        playTime = 30f;
    }

    // Update is called once per frame
    void Update()
    {
        randomTime = Random.Range(1f, 4f);
        if (Time.time > futureTime)
        {
            spawnBalloons();
            futureTime = Time.time + randomTime;
        }
        // currentScore = Score;
        TxtScore.text = "Score:" + GameManager.Score;
        playTime -= Time.deltaTime;
        time.text = "Time Left: " + Mathf.Round(playTime);

        if (playTime <= 0)
        {
            SceneManager.LoadScene("MainGame");
            Buckie.start = Buckie.movedPos;
        }
    }
    private void spawnBalloons()
    {
        float xSpawn = Random.Range(-MaxX, MaxX);
        transform.position = new Vector3(xSpawn, -5f, 0f);
        Instantiate(BalloonPrefab, transform.position, Quaternion.identity);
    }
}