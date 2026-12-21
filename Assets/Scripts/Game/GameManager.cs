using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text finalScoreText;
    public TMP_Text timeText;

    public Vector2 mapHalfSize = new Vector2(10f, 10f);

    [SerializeField] private int score = 0;

    public Animal animalPrefab;
    public int maxAnimal = 5;    

    private int currentAnimalCount = 0;

    public float countdownTime = 30f;
    private float currentTime;
    private bool isCountingDown = false;
    private bool isGameOver = false;

    public GameObject ingameMenu;
    public GameObject endMenu;
    
    public GameObject camera1;
    public GameObject camera2;

    public AudioSource audioSourceEnd;
    public AudioSource audioSourceHit;
    public AudioClip EndSound;
    public AudioClip HitSound;

    void Start()
    {
        camera1.SetActive(true);
        camera2.SetActive(false);
        ingameMenu.SetActive(false);
        endMenu.SetActive(false);
        UpdateScoreText();
        currentTime = countdownTime;
        UpdateTimeText();
        isCountingDown = true;
        for (int i = 0; i < maxAnimal; i++)
        {
            SpawnAnimal();
        }
    }

    void Update()
    {
        if (isCountingDown && !isGameOver)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0f)
            {
                currentTime = 0f;
                isCountingDown = false;
                isGameOver = true;
                UpdateFinalScoreText();
                ToggleEndMenu();
            }
            UpdateTimeText();
        }

        if(Input.GetKey(KeyCode.Escape))
        {
            if(ingameMenu.activeSelf)
            {
                ingameMenu.SetActive(false);
                Time.timeScale = 1f;
            }
            else
            {
                ingameMenu.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }

    public void ToggleMenu()
    {
        ingameMenu.SetActive(!ingameMenu.activeSelf);
        Time.timeScale = ingameMenu.activeSelf ? 0f : 1f;
    }

    public void ToggleEndMenu()
    {
        endMenu.SetActive(!endMenu.activeSelf);
        Time.timeScale = endMenu.activeSelf ? 0.1f : 1f;
        camera1.SetActive(!camera1.activeSelf);
        camera2.SetActive(!camera2.activeSelf);
        audioSourceEnd.PlayOneShot(EndSound);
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

        newAnimal.Initialize(this);
        currentAnimalCount++;
    }

    public void ShotAnimal(Animal animal)
    {
        animal.isAlive = false;
        Destroy(animal.gameObject);
        currentAnimalCount--;
        score = score + 1;
        Debug.Log("Score: " + score);
        UpdateScoreText();
        SpawnAnimal();
    }

    public void AnimalEscaped(Animal animal)
    {
        animal.isAlive = false;
        Destroy(animal.gameObject);
        currentAnimalCount--;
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
        audioSourceHit.PlayOneShot(HitSound);
    }

    void UpdateFinalScoreText()
    {
        finalScoreText.text = "Score: " + score;
    }

    void UpdateTimeText()
    {
        timeText.text = "Timer: " + Mathf.CeilToInt(currentTime).ToString();
    }
}
