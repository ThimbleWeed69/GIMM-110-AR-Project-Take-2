using System;
using System.Collections;
using UnityEngine;

public class ChunkManager : MonoBehaviour
{
    [SerializeField] GameObject Player;
    [SerializeField] GameObject ChunkPrefab;
    Queue loadedChunks = new Queue();

    //int chunkLength = 20;
    //int lengthOffset = 0;
    float verticalOffset = 1.7f;

    int maxRearLength = 50;
    //int maxFrontLength = 50;

    int rollingIdNumber = 0;

    void Awake()
    {
        CreateFirstChunk();
    }

    void Update()
    {
        GameObject premiereChunk = (GameObject)loadedChunks.Peek();

        if (premiereChunk.transform.position.z < Player.transform.position.z - maxRearLength)
        {
            RecycleChunk();
        }
    }

    void CreateFirstChunk()
    {
        GameObject createdChunk = Instantiate(ChunkPrefab, new Vector3(0, verticalOffset, -maxRearLength), Quaternion.Euler(0,0,0));
        IndividualChunkManager chunk = createdChunk.GetComponent<IndividualChunkManager>();

        loadedChunks.Enqueue(createdChunk);
        InitializeChunk(chunk);
    }

    void RecycleChunk()
    {
        LoadChunk();
        UnloadChunk();
    }

    void UnloadChunk()
    {
        loadedChunks.Dequeue();
    }
    
    void LoadChunk()
    {
        GameObject premierChunk = (GameObject)loadedChunks.Peek();
        GameObject createdChunk = Instantiate(ChunkPrefab, new Vector3(0, verticalOffset, premierChunk.transform.position.z), Quaternion.Euler(0,0,0));
        IndividualChunkManager chunk = createdChunk.GetComponent<IndividualChunkManager>();

        loadedChunks.Enqueue(createdChunk);
        InitializeChunk(chunk);
    }

    void InitializeChunk(IndividualChunkManager InstantiatedChunk)
    {
        InstantiatedChunk.Initialize(rollingIdNumber);
        rollingIdNumber++;
    }
}