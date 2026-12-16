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

    [SerializeField] DeathScreen DeathCanvas;


    void Start()
    {
    DeathCanvas = FindFirstObjectByType<DeathScreen>();
    }

    void Update()
    {  
        //Debug.Log(isAttacking);
        if(Time.timeScale == 0)
        {
            id.SetActive(false);
        }
    }   


    // When the monster collides with the player, it loads the gameover scene
    void OnTriggerEnter(Collider collider){

        // If the collided object has PlayerMovement, it loads the scene
        if(collider.gameObject.GetComponent<PlayerMovement>() != null && isAttacking){
            killer = id.name;
            Debug.Log(MonsterKill.killer);
            //SceneManager.LoadScene("GameOver");
            Debug.Log("death call" + DeathCanvas);
            DeathCanvas.death_screen.SetActive(true);
            Debug.Log("death end" + DeathCanvas.death_screen);
            Time.timeScale = 0f;

        }
    }
}
