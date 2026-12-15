using UnityEngine;

public class EnemyClass : MonoBehaviour
{
    public int territory { get; protected set; } = 1;
    public float spawnOffset {get; protected set; } = 1f;
    
    protected PlayerMovement player;

    virtual protected void Awake()
    {
        player = GameObject.Find("Player").GetComponent<PlayerMovement>();
    }
}