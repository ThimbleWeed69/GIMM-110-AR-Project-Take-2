 
using UnityEngine;

public class InfiniteFloorV4 : MonoBehaviour
{
    private int lastChunk = 0; // Keeps track of which chunk should be replaced next.

    public GameObject[] chunkPrefab;

    public Transform player;
    [SerializeField] Transform chunkParent; //There will be number of floors in inspector put as many as needed
    public float chunkLength = 10f; //You will need to drag default floor inside too
    public int chunksOnScreen = 10;

    private GameObject[] activeChunks;

    private float spawnZ; // Keeps track of where the next hallway piece will spawn.
    private float nextRecycleZ; // Keeps track of when the next chunk should be replaced.

    void Start()
    {
        activeChunks = new GameObject[chunksOnScreen];

        Debug.Log(chunkPrefab);

        // Starts spawning hallway pieces behind and in front of the player.
        spawnZ = player.position.z - ((chunksOnScreen - 1) * chunkLength / 2f); // This helps put the player in the middle of the hallway.

        for (int i = 0; i < chunksOnScreen; i++)
        {
            activeChunks[i] = SpawnChunk();
        }

        // The first chunk gets replaced after the player moves forward one chunk.
        nextRecycleZ = player.position.z + chunkLength;
    }

    void Update()
    {
        // Checks if the player has moved far enough forward.
        if (player.position.z >= nextRecycleZ)
        {
            // Replaces the oldest hallway piece with a new one.
            RecycleChunk();

            // Sets the next replacement point farther forward.
            nextRecycleZ += chunkLength;
        }
    }

    GameObject SpawnChunk()
    {
        // Randomly chooses a hallway prefab from the array.
        int randomChunk = Random.Range(0, chunkPrefab.Length);

        // Creates the selected hallway chunk.
        GameObject chunk = Instantiate(chunkPrefab[randomChunk], new Vector3(0f, 1.7f, spawnZ), chunkPrefab[randomChunk].transform.rotation, chunkParent);

        // Moves the next spawn position forward by one chunk length.
        spawnZ += chunkLength;

        return chunk;
    }


    // Removes the oldest hallway piece and replaces it.
    void RecycleChunk()
    {
        Destroy(activeChunks[lastChunk]);
        activeChunks[lastChunk] = SpawnChunk();

        // Moves to the next hallway piece in the array.
        lastChunk++;

        // Starts back at the beginning after reaching the end of the array.
        if (lastChunk >= chunksOnScreen)
        {
            lastChunk = 0;
        }
    }
}
