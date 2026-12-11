using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterKill : MonoBehaviour
{
    // Variables
    public bool isAttacking;

    // Class Variables
    [SerializeField] PlayerMovement player;
    CapsuleCollider monsterBody;

    void Start()
    {
        // Sets the monsterBody to the object's CapsuleCollider
        monsterBody = this.GetComponent<CapsuleCollider>();
    }

    void Update()
    {  

    }   


    // When the monster collides with the player, it loads the gameover scene
    void OnTriggerEnter(Collider collider){

        // If the collided object has PlayerMovement, it loads the scene
        if(collider.gameObject.GetComponent<PlayerMovement>() != null){
            SceneManager.LoadScene("GameOver");
        }
    }
}
