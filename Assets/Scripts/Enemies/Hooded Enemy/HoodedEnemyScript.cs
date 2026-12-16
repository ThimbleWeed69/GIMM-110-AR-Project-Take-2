using UnityEngine;
using UnitEye;
using System.Collections;

public class HoodedEnemyScript : EnemyClass
{
    //Variables
    private bool isAttacking;
    [SerializeField] float distanceFromPlayer;
    [SerializeField] float LeftandRightPosition;
    [SerializeField] float hoodedEnemyMoveSpeed;


    // Class Variables
    [SerializeField] PlayerMovement player;
    [SerializeField] Animator animator;
    MonsterKill abilityToKill;

    // Sound Variables
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource exitSource;

    //Coroutine Variables
    [SerializeField] float deathTimerTime;
    [SerializeField] float stareDownTime;
    [SerializeField] float stareDownDisappearTime;

    // These variables let me reliably stop these coroutines.
    private Coroutine DeathTimerCoroutine;
    private Coroutine StareDownCoroutine;

    //Change a variable shared across all enemies
    protected override void Awake()
    {
        base.Awake();

        territory = 1;
    }

    void Start()
    {
        //Sets abilityToKill to the object's MonsterKill
        abilityToKill = GetComponent<MonsterKill>();

    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("Updating");
        // If the player eyes are open and facing the monster and the monster's in front of the player, set attacking to true.
        isAttacking = ((player.transform.position.z < this.transform.position.z)  && (UnitEyeAPI.IsBlinking() || player.isTurnedAround));
        if(isAttacking) Attack();
        
        // Otherwise set the animation to idle and start the timer to remove the enemy
        else { 
            //Debug.Log("Trying to start Staredown");
        
            if(StareDownCoroutine == null) StareDownCoroutine = StartCoroutine(StareDown());
            //Debug.Log("StareDownCoroutine: " + StareDownCoroutine);
        }
    
        //Check if audio should be played
        AudioCheck();

        // NOTE: DELETE THIS!!!
        //Debug.Log("Attacking" + isAttacking);

        //The monster's update does not process as quickly as the player's. Therefore, we've moved it here so it always moves last.
        LateUpdate();

    }

    void LateUpdate()
    {
        // It doesn't move if it's not attacking
        if (!isAttacking) return;

        // Calculates the position relative to the player
        Vector3 targetPosition = player.transform.position +
            new Vector3(LeftandRightPosition, 0, distanceFromPlayer);

        // Moves to the position
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            hoodedEnemyMoveSpeed * Time.deltaTime
        );
    }

    void Attack(){
        // Stops and resets the staredown coroutine
        if(StareDownCoroutine != null){
            StopCoroutine(StareDownCoroutine);
            StareDownCoroutine = null; 
        }

        //If the death timer isn't going, start it
        if(DeathTimerCoroutine == null) DeathTimerCoroutine = StartCoroutine(DeathTimer());


        // Change the animation
        animator.SetBool("HoodEnemyIsAttacking", true);
        

    }

    private void AudioCheck(){

        //If it's moving it plays the sound. Otherwise, it stops it
        if(isAttacking){
            //If the Walking SFX isn't on, it turns it on
            if(!audioSource.isPlaying) audioSource.Play();
        } else audioSource.Stop();
        
    }

    #region Coroutines

    private IEnumerator DeathTimer(){
        // After 3 seconds, the monster teleports to the player and kills it
        yield return new WaitForSeconds(deathTimerTime);
        abilityToKill.isAttacking = true;
        this.transform.position = player.transform.position;

        //resets the coroutine
        DeathTimerCoroutine = null;
    }

    private IEnumerator StareDown(){
        Debug.Log("StareDown started");
        // Wait a second and then stops and resets the death timer
        yield return new WaitForSeconds(stareDownTime);
        if(DeathTimerCoroutine != null){
            StopCoroutine(DeathTimerCoroutine);
            DeathTimerCoroutine = null;
        }

        //Makes enemy unable to kill
        abilityToKill.isAttacking = false;

        // Turns off the animator to show you're fine
        animator.SetBool("HoodEnemyIsAttacking" , false);

        // If you wait longer, the enemy goes away
        yield return new WaitForSeconds(stareDownDisappearTime);
        // Play the exit track
        exitSource.Play();

        gameObject.SetActive(false);
    }
    #endregion

}

