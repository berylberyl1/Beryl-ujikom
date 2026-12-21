using UnityEngine;

public class Animal : MonoBehaviour
{
    private GameManager gameManager;
    private Vector2 mapHalfSize;

    public float movSpeed = 2.5f;

    public void Initialize(GameManager gameManager, Vector2 mapHalfSize)
    {
        this.gameManager = gameManager;
        this.mapHalfSize = mapHalfSize;

    }

    void Update()
    {
        Vector3 direction = Vector3.back;
        transform.position += direction * Time.deltaTime * movSpeed;
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Pizza"))
        {
            Debug.Log("Hit by Pizza");
            gameManager.ShotAnimal(this);
        }
        if(other.CompareTag("Finish"))
        {
            Debug.Log("Animal Escaped");
            gameManager.AnimalEscaped(this);
        }
    }
}
