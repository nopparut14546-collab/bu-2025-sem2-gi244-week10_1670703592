using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    public float jumpForce;
    public float gravityModifier;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSfx;
    public AudioClip crashSfx;
    private Rigidbody rb;
    private InputAction jumpAction;
    private bool isOnGround = true;
    private Animator playerAnim;
    private AudioSource playerAudio;
    public bool gameOver = false;

    // เพิ่ม HP
    public int hp = 3;

    // Double Jump
    private int jumpCount = 0;
    public int maxJump = 2;

    private InputAction dashAction;
    public bool isDashing = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
    }
    void Start()
    {
        Physics.gravity *= gravityModifier;
        jumpAction = InputSystem.actions.FindAction("Jump");
        dashAction = InputSystem.actions.FindAction("Sprint");
        gameOver = false;
    }
    void Update()
    {
        if (dashAction.IsPressed() && !gameOver)
        {
            isDashing = true;
        }
        else
        {
            isDashing = false;
        }
        if (jumpAction.triggered && jumpCount < maxJump && !gameOver)
        {
            rb.AddForce(jumpForce * Vector3.up, ForceMode.Impulse);
            jumpCount++;
            isOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
            dirtParticle.Stop();
            playerAudio.PlayOneShot(jumpSfx);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            jumpCount = 0;
            dirtParticle.Play();
        }
        else if (collision.gameObject.CompareTag("Obstacle") && !gameOver)
        {
            hp--;
            Debug.Log("HP: " + hp);
            explosionParticle.Play();
            playerAudio.PlayOneShot(crashSfx);
            Destroy(collision.gameObject);

            if (hp <= 0)
            {
                Debug.Log("Game Over!");
                gameOver = true;
                playerAnim.SetBool("Death_b", true);
                playerAnim.SetInteger("DeathType_int", 1);
                dirtParticle.Stop();
            }
        }
    }
}