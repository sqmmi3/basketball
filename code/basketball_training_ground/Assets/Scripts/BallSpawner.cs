using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [Header("Required References")]
    public GameObject basketballPrefab;

    public float respawnDelay = 1.5f;

    public GameObject currentBall;

    private Vector3 spawnPosition;

    private float respawnTimer = 0f;
    private bool needsRespawn = false;

    private void Start()
    {
        spawnPosition = transform.position;

        SpawnBall();
    }

    private void Update()
    {
        if (needsRespawn)
        {
            respawnTimer -= Time.deltaTime;

            if (respawnTimer <= 0f)
            {
                SpawnBall();
            }
        }

        if (currentBall != null)
        {
            if (currentBall.transform.position.y < -5f)
            {
                Destroy(currentBall);
                currentBall = null;
                TriggerRespawn();
            }
        }
    }

    void SpawnBall()
    {
        if (basketballPrefab == null)
        {
            needsRespawn = true;
            return;
        }

        currentBall = Instantiate(basketballPrefab, spawnPosition, Quaternion.identity);

        needsRespawn = false;
    }

    public void TriggerRespawn()
    {
        if (!needsRespawn)
        {
            needsRespawn = true;
            respawnTimer = respawnDelay;
        }
    }
}
