using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    private float speed = 5f;

    public PizzaBullet pizzaPrefab;
    public Transform pizzaSpawnPoint;
    
    private Animator animator;

    public AudioSource audioSource;
    public AudioClip ThrowSound;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        
    }
    
    void Update()
    {
        if(Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
            animator.SetBool("StrafeLeft", true);
        }
        else
        {
            animator.SetBool("StrafeLeft", false);
        }
        if(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector3.right * Time.deltaTime * speed);
            animator.SetBool("StrafeRight", true);
        }
        else
        {
            animator.SetBool("StrafeRight", false);
        }
        if(Input.GetMouseButtonDown(0)||Input.GetKeyDown(KeyCode.Space))
        {
            animator.SetBool("Throw", true);
            audioSource.PlayOneShot(ThrowSound);
            SpawnPizza();
        }
        else
        {
            animator.SetBool("Throw", false);
        }
    }

    void SpawnPizza()
    {
        Vector3 spawnPosition = pizzaSpawnPoint.position;

        PizzaBullet newPizza = Instantiate(
            pizzaPrefab,
            spawnPosition,
            Quaternion.identity
        );

        newPizza.Initialize(this);
    }
}
