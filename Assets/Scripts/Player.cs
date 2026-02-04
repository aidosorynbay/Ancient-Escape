using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    [SerializeField] Rigidbody2D rb;
    [SerializeField] float up_speed = 10f;
    [SerializeField] float down_speed = -6f;
    [SerializeField] Animator anim;
    [SerializeField] SFXmanager sfxManager;
    public Transform raycastOrigin;
    bool isGrounded;
    bool jump;
    bool down;
    float lastYPos;
    public float distanceTraveled;
    public float coinsCollected;
    [SerializeField] UIController ui;
    public bool airJump;
    public bool shieldActive;
    public float shieldTime = 10f;
    [SerializeField] GameObject shieldSphere;
    void Start()
    {
        shieldSphere.SetActive(false);
        lastYPos = transform.position.y;
        anim = GetComponent<Animator>();
    }

    void CheckInput()
    {
        if ((isGrounded == true && Input.GetKeyDown(KeyCode.W)) || airJump == true)
        {
            jump = true;
            anim.SetTrigger("jump");
            sfxManager.PlaySFX("Jump");
            if (airJump == true && isGrounded == false)
            {
                sfxManager.PlaySFX("DoubleJump");
                airJump = false;
            }
        }
        else if (Input.GetKeyDown(KeyCode.S))
            down = true;
    }

    void CheckGroundCast()
    {
        RaycastHit2D hit = Physics2D.Raycast(raycastOrigin.position, Vector2.down);
        if (hit.collider != null && hit.distance < 0.1)
        {
            if (!isGrounded)
            {
                sfxManager.PlaySFX("Land");
            }
            isGrounded = true;
            anim.SetBool("isGrounded", true);
            // Debug.Log(hit.transform.name);
            // Debug.DrawRay(raycastOrigin.position, Vector2.down, Color.green);
        }
        else
        {
            isGrounded = false;
            anim.SetBool("isGrounded", false);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if ((collision.gameObject.CompareTag("Death") && shieldActive == false) || collision.gameObject.CompareTag("Ground"))
        {
            ui.ShowGameOverScreen();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Collectible"))
        {
            coinsCollected++;
            sfxManager.PlaySFX("Coin");
            Destroy(other.gameObject);
        }
        if (other.CompareTag("DoubleJump"))
        {
            airJump = true;
            sfxManager.PlaySFX("DoubleJump");
            Destroy(other.gameObject);
        }
        if (other.CompareTag("Shield"))
        {
            shieldActive = true;
            sfxManager.PlaySFX("PowerupShield");
            Destroy(other.gameObject);
        }
    }

    void Update()
    {
        distanceTraveled += Time.deltaTime;
        CheckInput();
        if (transform.position.y < lastYPos)
        {
            anim.SetBool("isFalling", true);
        }
        else
        {
            anim.SetBool("isFalling", false);
        }
        lastYPos = transform.position.y;
    }

    void FixedUpdate()
    {
        CheckGroundCast();
        if (jump)
        {
            jump = false;
            rb.AddForce(new Vector2(0, up_speed), ForceMode2D.Impulse);
        }
        else if (down)
        {
            down = false;
            rb.AddForce(new Vector2(0, down_speed), ForceMode2D.Impulse);
        }
        if (shieldActive)
        {
            shieldSphere.SetActive(true);
            shieldTime -= Time.deltaTime;
            if (shieldTime <= 0.0f)
            {
                shieldActive = false;
                sfxManager.PlaySFX("ShieldBreak");
                Debug.Log("Shield Disabled");
                shieldTime = 10;
                shieldSphere.SetActive(false);
            }
        }
    }
}
