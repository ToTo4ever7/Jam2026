using UnityEngine;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    public float speed = 5f;
    public int maxLifes = 3;
    public int actualLifes;
    bool collisionLifeDown;
    bool collisionLifeUp;
    public bool collisionPointsUp;
    public bool collisionPointsDown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        actualLifes = maxLifes;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-speed * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(speed * Time.deltaTime, 0, 0);
        }
        if (collisionLifeDown)
        {
            collisionLifeDown = false;
            LoseLife(1);
        }
        if (collisionLifeUp)
        {
            collisionLifeUp = false;
            GetLife(1);
        }
        if (actualLifes <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }
    public void LoseLife(int quantity)
    {
        actualLifes -= quantity;
        if (actualLifes < 0)
        {
            actualLifes = 0;
        }
    }
    public void GetLife(int quantity)
    {
        actualLifes += quantity;
        if(actualLifes > maxLifes)
        {
            actualLifes = maxLifes;
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("KillsYou"))
        {
            collisionLifeDown = true;
        }
        else
        {
            collisionLifeDown = false;
        }
        if (collision.gameObject.CompareTag("GivesLife"))
        {
            collisionLifeUp = true;        
        }
        else
        {
            collisionLifeUp = false;
        }   
        if (collision.gameObject.CompareTag("Points"))
        {
            collisionPointsUp = true;
        }
        else
        {
            collisionPointsUp = false;
        }
        if (collision.gameObject.CompareTag("PointsDown"))
        {
            collisionPointsDown = true;
        }
        else
        {
            collisionPointsDown = false;
        }
        
    }

}
