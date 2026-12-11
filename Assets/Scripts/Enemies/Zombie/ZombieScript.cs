using UnityEngine;
using UnitEye;

public class ZombieScript : MonoBehaviour
{
    //Variables
    private bool isAttacking;
    [SerializeField] float speed;


    // Class Variables
    [SerializeField] PlayerMovement player;
    [SerializeField] Animator animator;
    MonsterKill abilityToKill;

    // Sound Variables
    private AudioSource audioSource;

    void Start()
    {
        //Sets abilityToKill to the object's MonsterKill
        abilityToKill = GetComponent<MonsterKill>();

        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // If the player eyes are open and the player's eyes are open then set isAttacking to true.
        isAttacking = (player.transform.position.z < this.transform.position.z)  && (!UnitEyeAPI.IsBlinking());
        if(isAttacking) Attack();
        
        // Otherwise set the animation to idle
        else {animator.SetBool("ZombieIsAttacking", false);
        
        // Deactivate the Collision Detection
        abilityToKill.isAttacking = false;
        }

        //Check if audio should be played
        AudioCheck();


    }

    void Attack(){

        // Activate the Collision Detection.
        abilityToKill.isAttacking = true;

        // Move the monster closer to the player.
        this.transform.position = this.transform.position - new Vector3(0, 0, speed * Time.deltaTime);

        // Change the animation
        animator.SetBool("ZombieIsAttacking", true);
        

    }

    private void AudioCheck(){

        //If it's moving it plays the sound. Otherwise, it stops it
        if(isAttacking){
            //If the Walking SFX isn't on, it turns it on
            if(!audioSource.isPlaying) audioSource.Play();
        } else audioSource.Stop();
        
    }
}
