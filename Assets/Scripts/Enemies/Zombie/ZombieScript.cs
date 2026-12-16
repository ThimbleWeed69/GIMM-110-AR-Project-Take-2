using UnityEngine;
using UnitEye;

public class ZombieScript : EnemyClass
{
    //Variables
    private bool isAttacking;
    [SerializeField] float speed;


    // Class Variables
    [SerializeField] Animator animator;
    MonsterKill abilityToKill;

    // Sound Variables
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource exitSource;

    //Change a variable shared across all enemies
    protected override void Awake()
    {
        base.Awake();

        territory = 0;
    }

    void Start()
    {
        //Sets abilityToKill to the object's MonsterKill
        abilityToKill = GetComponent<MonsterKill>();

    }

    // Update is called once per frame
    void Update()
    {
        // If the player eyes are open and the player's eyes are open then set isAttacking to true.
        isAttacking = (player.transform.position.z < this.transform.position.z)  && (!UnitEyeAPI.IsBlinking());
        if(isAttacking) Attack();
        
        // Otherwise set the animation to idle
        else {
            animator.SetBool("ZombieIsAttacking", false);
            // Remove the zombie if it's behind the player
            CheckGone();
        }

        // Set the killing potential to the attacking variable
        abilityToKill.isAttacking = isAttacking;
    
        //Check if audio should be played
        AudioCheck();

    }

    // Checks if the monster is gone, and makes him disappear
    void CheckGone(){
        if(this.transform.position.z < player.transform.position.z) {
            //Play the exit sound
            exitSource.Play();
            //disappear
            gameObject.SetActive(false);
        }
    }

    void Attack(){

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
