using UnityEngine;

public class Animal : MonoBehaviour
{
    private GameManager gameManager;

    public float movSpeed = 2.5f;

    public bool isAlive = true;

    public AudioSource audioSource;
    public AudioClip HitSound;

    public void Initialize(GameManager manager)
    {
        gameManager = manager;
    }

    void Update()
    {
        Vector3 direction = Vector3.back;
        transform.position += direction * Time.deltaTime * movSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Pizza") && isAlive)
        {
            Debug.Log("Hit by Pizza");
            audioSource.PlayOneShot(HitSound);
            gameManager.ShotAnimal(this);
        }
        if(other.CompareTag("Finish") && isAlive)
        {
            Debug.Log("Animal Escaped");
            gameManager.AnimalEscaped(this);
        }
    }
}
