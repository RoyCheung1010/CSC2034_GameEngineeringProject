using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fellow : MonoBehaviour
{
    Vector3 startPosition;
    int lifeCount = 3;
    private YellowFellowGame yellowFellowGame;
    private Vector3 direction = Vector3.zero;



    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position;
        yellowFellowGame = FindObjectOfType<YellowFellowGame>();

    }

    public void ResetPosition()
    {
        transform.position = startPosition;
        gameObject.SetActive(true);
    }

    [SerializeField]
    float speed = 0.05f;

    void FixedUpdate()
    {
        Rigidbody b = GetComponent<Rigidbody>();
        Vector3 velocity = Vector3.zero;
        direction = Vector3.zero;

        if (Input.GetKey(KeyCode.A))
        {
            velocity.x = -speed;
            direction = Vector3.left;
        }
        if (Input.GetKey(KeyCode.D))
        {
            velocity.x = speed;
            direction = Vector3.right;
        }
        if (Input.GetKey(KeyCode.W))
        {
            velocity.z = speed;
            direction = Vector3.forward;
        }
        if (Input.GetKey(KeyCode.S))
        {
            velocity.z = -speed;
            direction = Vector3.back;
        }

        b.velocity = velocity;

        powerupTime = Mathf.Max(0.0f, powerupTime - Time.deltaTime);
    }


    int score = 0;
    int pelletsEaten = 0;
    [SerializeField]
    int pointsPerPellet = 100;

    [SerializeField]
    float powerupDuration = 10.0f;

    float powerupTime = 0.0f;

    [SerializeField] private UIManager uIManager;   

    private void OnTriggerEnter(Collider other)
    {
        if (other != null && other.gameObject != null)
        {
            if (other.gameObject.CompareTag("Pellet"))
        {
            pelletsEaten++;
            score += pointsPerPellet;
            Debug.Log("Score is " + score);
            uIManager.UpdateScore(score);
        }

        if (other.gameObject.CompareTag("Powerup"))
        {
            powerupTime = powerupDuration;
        }
        }
        
    }

    public int PelletsEaten()
    {
        return pelletsEaten;
    }

    public bool PowerupActive()
    {
        return powerupTime > 0.0f;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ghost"))
        {
            Ghost ghost = collision.gameObject.GetComponent<Ghost>();
            if (PowerupActive())
            {
                ghost.ResetGhost();
            }
            else
            {
                Debug.Log("You died!");
                lifeCount--;

                uIManager.UpdateLifeCount(lifeCount);

                if (lifeCount <= 0)
                {
                    Debug.Log("Game Over!");
                    yellowFellowGame.OnPlayerDeath(); 
                }
                else
                {
                    GameManager.Instance.ResetGame();
                }
            }
        }
    }

    public Vector3 GetDirection()
    {
        return direction.normalized; 
    }

    public void ResetPlayerState()
    {
        score = 0;
        lifeCount = 3;
        pelletsEaten = 0;
        powerupTime = 0.0f;

        uIManager.UpdateScore(score);
        uIManager.UpdateLifeCount(lifeCount);

        ResetPosition();
    }




    public int Score => score;
    public int LifeCount => lifeCount;
}  
