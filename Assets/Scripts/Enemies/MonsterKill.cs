using UnityEngine;
using UnityEngine.SceneManagement;

public class MonsterKill : MonoBehaviour
{
    // Variables
    public bool isAttacking;

    // Variable that marks who kills
    public static string killer;
    [SerializeField] GameObject id;

    // Class Variables
    [SerializeField] PlayerMovement player;


    void Start()
    {

    }

    void Update()
    {  
        //Debug.Log(isAttacking);
    }   


    // When the monster collides with the player, it loads the gameover scene
    void OnTriggerEnter(Collider collider){

        // If the collided object has PlayerMovement, it loads the scene
        if(collider.gameObject.GetComponent<PlayerMovement>() != null && isAttacking){
            killer = id.name;
            Debug.Log(MonsterKill.killer);
            SceneManager.LoadScene("GameOver");
        }
    }
}
