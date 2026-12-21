using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timeText;

    public Vector2 mapHalfSize = new Vector2(10f, 10f);

    [SerializeField] private int score = 0;

    public Animal animalPrefab;
    public int maxAnimal = 5;    

    void Start()
    {
        UpdateScoreText();
        for (int i = 0; i < maxAnimal; i++)
        {
            SpawnAnimal();
        }
    }

    void SpawnAnimal()
    {
        float randomX = Random.Range(-mapHalfSize.x, mapHalfSize.x);
        float fixedZ = mapHalfSize.y;

        Vector3 spawnPosition = new Vector3(randomX, 0f, fixedZ);

        Animal newAnimal = Instantiate(
            animalPrefab,
            spawnPosition,
            Quaternion.identity
        );

        newAnimal.Initialize(this, mapHalfSize);
    }

    public void ShotAnimal(Animal animal)
    {
        Destroy(animal.gameObject);
        score = score + 1;
        Debug.Log("Score: " + score);
        UpdateScoreText();
        SpawnAnimal();
    }

    public void AnimalEscaped(Animal animal)
    {
        Destroy(animal.gameObject);
        score = score - 3;
        if(score < 0)
        {
            score = 0;
        }
        Debug.Log("Score: " + score);
        UpdateScoreText();
        SpawnAnimal();
    }


    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }

    // void UpdateTimeText(float time)
    // {
    //     timeText.text = "Time: " + time.ToString("F1");
    // }
}
