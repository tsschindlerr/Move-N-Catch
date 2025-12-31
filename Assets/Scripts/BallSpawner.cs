using UnityEngine;

public class BallSpawner : MonoBehaviour
{

    public GameObject[] ballPrefabs;
    [SerializeField] private float spawnLimitZLeft;
    [SerializeField] private float spawnLimitZRight;
    [SerializeField] private float spawnPosY;
    [SerializeField] private float spawnPosX;
    [SerializeField] private float startDelay;
    void Start()
    {
        int spawnInterval = Random.Range(2, 4);
        InvokeRepeating("SpawnRandomBall", startDelay, spawnInterval);
    }

    void SpawnRandomBall()
    {
        int ballIndex = Random.Range(0, ballPrefabs.Length);
        Vector3 spawnPos = new Vector3(spawnPosX, spawnPosY, Random.Range(spawnLimitZLeft, spawnLimitZRight));
        Instantiate(ballPrefabs[ballIndex], spawnPos, ballPrefabs[ballIndex].transform.rotation);
    }
}
