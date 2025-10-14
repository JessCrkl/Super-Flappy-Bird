using Unity.VisualScripting;
using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public LogicScript logic;
    public Rigidbody2D myRigidBody;
    public float flapStrength;
    public bool birdIsAlive = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true && birdIsAlive)
        {
            myRigidBody.linearVelocity = Vector2.up * flapStrength;
        }

        if (transform.position.y > 4.5 || transform.position.y < -4.5)
        {
            logic.gameOver();
            birdIsAlive = false;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        logic.gameOver();
        birdIsAlive = false;
    }
}
