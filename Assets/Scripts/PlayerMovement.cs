using UnityEngine;//to use 

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D Rb;
    private float speed = 5f;
    private float jumpforce = 8f;
    private bool isDead = false;

    
    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        
    }

    
    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        Rb.linearVelocity = new Vector2(x*speed,Rb.linearVelocity.y);

        if(Input.GetKeyDown(KeyCode.Space))
        {
            Rb.linearVelocity = new Vector2(Rb.linearVelocity.x,0f);
            Rb.AddForce(Vector2.up*jumpforce,ForceMode2D.Impulse);
        }
        
        
    }
    void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Enemy"))
    {
        Debug.Log("Game Over");
        Time.timeScale = 0f; 
    }
}

    [System.Obsolete]
    void OnCollisionEnter2D(Collision2D collision)
    {
if (!isDead && collision.gameObject.CompareTag("Enemy"))
{
    isDead = true;

    CameraShake cam = Camera.main.GetComponent<CameraShake>();
    if (cam != null)
        cam.Shake();

    FindObjectOfType<ScoreManager>().ResetScore();
    Invoke(nameof(Respawn), 0.3f);
}



    }

    void Respawn()
{
    transform.position = new Vector3(0, 2, 0);
    isDead = false;
}

}
