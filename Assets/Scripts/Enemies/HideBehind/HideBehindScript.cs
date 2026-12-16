using UnityEngine;
using UnitEye;
using System;
using Unity.AppUI.UI;

public class HideBehindScript : EnemyClass
{
    //Variables
    private bool isAttacking;
    [SerializeField] float baseSpeed;
    private float speed;


    // Class Variables
    [SerializeField] PlayerMovement player;
    MonsterKill abilityToKill;
    SpriteRenderer sprite;

    // Sound Variables
    private AudioSource audioSource;

    //Change a variable shared across all enemies
    protected override void Awake()
    {
        base.Awake();

        territory = 2;
        spawnOffset = -1.5f;
    }

    void Start()
    {
        //Sets abilityToKill to the object's MonsterKill
        abilityToKill = GetComponent<MonsterKill>();

        audioSource = GetComponent<AudioSource>();

        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // If the player is turned around with eyes open, the monster retreats. Otherwise, it moves forward
        isAttacking = !player.isTurnedAround || (UnitEyeAPI.IsBlinking());
        // Monster retreating is faster than approaching
        speed = isAttacking ? Math.Abs(baseSpeed) : -Math.Abs(baseSpeed)*2;

        // Set the killing potential to the attacking variable
        abilityToKill.isAttacking = isAttacking;

        // Move the monster closer to the player.
        this.transform.position = this.transform.position + new Vector3(0, 0, speed * Time.deltaTime);

        //Check if audio should be played
        AudioCheck();

        //Make the monster invisible if it's too far away
        // The 10 at the end is how far the enemy has to be to be invisible
        sprite.enabled = (player.transform.position.z - this.transform.position.z < 10);

    }


    private void AudioCheck(){

        //If it's moving and right next to you it plays the sound. Otherwise, it stops it
        if(isAttacking && (player.transform.position.z - this.transform.position.z < 5)){
            //If the Walking SFX isn't on, it turns it on
            if(!audioSource.isPlaying) audioSource.Play();
        } else audioSource.Stop();
        
    }
}

