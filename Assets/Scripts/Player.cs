using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody2D playerPhysic;
    public float jump;

    public Animator playerFlap;
    public Animator playerDeath;
    public bool gameOver;

    public GameObject gameOverPanel;
    // Start is called before the first frame update
     private void Start()
    {
        Time.timeScale = 1;
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Space) && gameOver == false)
        {
            playerPhysic.AddForce(Vector2.up * jump, ForceMode2D.Impulse);
            playerFlap.Play("Player_Flap");
        }
        if (gameOver)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0;
        }
    }

    public void Jumping()
    {
        if (gameOver == false)
        {
            playerPhysic.AddForce(Vector2.up * jump, ForceMode2D.Impulse);
            playerFlap.Play("Player_Flap");
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            playerDeath.Play("Player_Death");
            gameOver = true;
        }
    }
}