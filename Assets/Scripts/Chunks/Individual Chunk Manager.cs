using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;

public class IndividualChunkManager : MonoBehaviour
{
    GameObject enemyToSpawn = null;
    InfiniteFloorV4 ChunkManager;

    public int idNumber;

    void Awake()
    {
        ChunkManager = GameObject.Find("Game Manager").GetComponent<InfiniteFloorV4>();
    }

    public void Initialize(int chunkIdNumber)
    {
        idNumber = chunkIdNumber;
        if (enemyToSpawn != null)
        {
            Debug.Log("Chunk number " + chunkIdNumber + " has enemy: " + enemyToSpawn.name);
        }
        else
        {
            Debug.Log("Chunk number " + chunkIdNumber + " has NO ENEMY");
        }
    }

    public void SpawnEnemy(GameObject enemy)
    {
        enemyToSpawn = enemy;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && enemyToSpawn != null)
        {
            EnemyClass enemyScript = enemyToSpawn.GetComponent<EnemyClass>();

            Instantiate(enemyToSpawn, new Vector3(0,gameObject.transform.localScale.y/2,(enemyScript.spawnOffset + idNumber) * ChunkManager.chunkLength), new Quaternion(0,0,0,0));
        }
    }
}