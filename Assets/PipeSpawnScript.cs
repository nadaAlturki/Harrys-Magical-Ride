using UnityEngine;

public class PipeSpawnScript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2;
    private float timer = 0;
    public float heightOffset = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject coinPrefab; // مرجع الـ Prefab الخاص بالعملة

    void Start()
    {
        if (MainMenu.selectedLevel == 1)      // Easy
            spawnRate = 3f;  // وقت أطول بين القلاع (مسافة أوسع)
        else if (MainMenu.selectedLevel == 2) // Hard
            spawnRate = 1.2f; // وقت أقصر (قلاع متقاربة)

        spawnPipe();

    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spawnPipe();
            timer = 0;
        }

    }

    void spawnPipe()
    {
        float lowestPoint = transform.position.y - heightOffset;
        float highestPoint = transform.position.y + heightOffset;

        // 1. توليد الأنبوب عشوائياً
        float randomY = Random.Range(lowestPoint, highestPoint);
        Instantiate(pipe, new Vector3(transform.position.x, randomY, 0), transform.rotation);

        // 2. توليد العملة (Coin) بشكل عشوائي ومستقل تماماً
        if (coinPrefab != null)
        {
            float coinY = Random.Range(lowestPoint, highestPoint); // ارتفاع عشوائي مستقل
            Instantiate(coinPrefab, new Vector3(transform.position.x, coinY, 0), Quaternion.identity);
        }
    }
}
