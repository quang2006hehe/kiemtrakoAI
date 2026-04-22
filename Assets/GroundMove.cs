using UnityEngine;

public class Spawner : MonoBehaviour
{
    // Kéo các Prefab chướng ngại vật (xương rồng, chim) vào mảng này trong Inspector
    public GameObject[] obstacles;

    public float spawnRate = 1.5f; // Thời gian giãn cách giữa mỗi lần sinh
    private float timer;

    void Update()
    {
        if (GameManager.instance.speed > 0)
        {
            timer += Time.deltaTime;

            if (timer >= spawnRate)
            {
                Spawn();
                timer = 0;
            }
        }
    }

    void Spawn()
    {
        int randomIndex = Random.Range(0, obstacles.Length);
        GameObject obstacle = Instantiate(obstacles[randomIndex], transform.position, Quaternion.identity);

        
        Destroy(obstacle, 10f);
    }
}