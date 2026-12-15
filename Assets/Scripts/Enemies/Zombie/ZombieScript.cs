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

<<<<<<< Updated upstream
=======
    // Sound Variables
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioSource exitSource;

    //Change a variable shared across all enemies
    protected override void Awake()
    {
        base.Awake();

        territory = 0;
    }

>>>>>>> Stashed changes
    void Start()
    {
        //Sets abilityToKill to the object's MonsterKill
        abilityToKill = GetComponent<MonsterKill>();
    }

    // Update is called once per frame
    void Update()
    {
        // If the player eyes are open and the player's eyes are open then set isAttacking to true.
        if((player.transform.position.z < this.transform.position.z)  && (!UnitEyeAPI.IsBlinking())) Attack();
        
        // Otherwise set the animation to idle
        else {animator.SetBool("ZombieIsAttacking", false);
        
        // Deactivate the Collision Detection
        abilityToKill.isAttacking = false;
        }


    }

    void Attack(){

        // Activate the Collision Detection.
        abilityToKill.isAttacking = true;

        // Move the monster closer to the player.
        this.transform.position = this.transform.position - new Vector3(0, 0, speed * Time.deltaTime);

        // Change the animation
        animator.SetBool("ZombieIsAttacking", true);
        

    }
}
