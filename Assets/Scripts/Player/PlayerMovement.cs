using UnityEngine;
using UnitEye;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.Experimental.GlobalIllumination;
using System;

[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{
    //Variables
    public float moveSpeed {get; private set;} = 5f;
    [SerializeField] GameObject flashlight;

    [SerializeField] GameObject ZombiePrefab;
    [SerializeField] GameObject HoodPrefab;

    GameObject[] prefabs;

    //Movement variables
    bool isMoving = false;
    int movementRegisterDeadzone = 0;

    //Turning around variables
    public bool isTurnedAround { get; private set; } = false;
    public bool isTurning { get; private set; } = false;

    [SerializeField] float turnAroundDuration = 0.3f;

    //Flashlight raising variables
    [SerializeField] float flashlightRaiseDuration = 0.1f;
    [SerializeField] float flashlightLowerDuration = 0.2f;

    //Allocations
    Rigidbody rb;

    //Audio Variables
    AudioSource audioSource;
    [SerializeField] AudioClip metalFloor;
    [SerializeField] AudioClip bloodyFloor;
    [SerializeField] AudioClip TurningBack;
    [SerializeField] AudioClip TurningForward;
    bool onBlood;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        audioSource = GetComponent<AudioSource>();

        prefabs = new GameObject[] {ZombiePrefab, HoodPrefab};
    }

    #region Movement
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null)
        {
            //If the eyes are closed or the player presses B (debug) then move the player forward
            if (UnitEyeAPI.IsBlinking())
            {
                //have a small buffer before the game registers that the player is moving forward to avoid jolting forward when the player blinks
                //movementRegisterDeadzone++;
                /*if (movementRegisterDeadzone >= 4)*/ MoveForward();
            }
            else
            {
                //movementRegisterDeadzone = 0;
            }
            //Manual override to move forwards
            if (Keyboard.current.bKey.isPressed)
            {
                MoveForward();
            }
            else if (!Keyboard.current.bKey.isPressed && !UnitEyeAPI.IsBlinking()) isMoving = false;

            //Turn around
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log("Space key Pressed");
                TurnAround();
            }

            AudioCheck();

        }
    }

    //Moving the player forward
    void MoveForward()
    {
        if (!isTurnedAround)
        {
            isMoving = true;
            rb.linearVelocity = Vector3.forward * moveSpeed;
            //Debug.Log("The player is moving" + rb.position);

        }
    }

    #endregion
    #region Turning Around

    //Turning direction toggle
    void TurnAround()
    {
        if (isTurning) return;

        if (!isTurnedAround)
        {
            Debug.Log("Attempting to turn backwards");
            if (!isTurning) StartCoroutine(TurnAround(0));
        }
        else
        {
            Debug.Log("Attempting to turn forwards");
            if (!isTurning) StartCoroutine(TurnAround(1));
        }
        StartCoroutine(LowerFlashLight());
    }

    //Turn a specific direction
    IEnumerator TurnAround(int direction)
    {
        if (!isTurning)
        {
            Quaternion targetRotation = Quaternion.Euler(90,90,90);

            //Turn forwards
            if (direction == 1 && isTurnedAround)
            {
                isTurnedAround = false;
                targetRotation = Quaternion.Euler(0,0,0);
                Debug.Log("Player is turning forwards");
            }

            //Turn backwards
            else if (direction == 0 && !isTurnedAround)
            {
                isTurnedAround = true;
                targetRotation = Quaternion.Euler(0,179.9f,0);
                Debug.Log("Player is turning backwards");
            }

            //Catch invalid entries
            else if (direction != 0 && direction != 1)
            {
                Debug.LogError("Invalid turn direction given; expected 0 or 1 and recieved " + direction);
                yield break;
            }
            else
            {
                yield break;
            }

            //Make it so the player rotate in the middle of a rotation
            isTurning = true;
            Quaternion startRotation = rb.rotation;

            float duration = turnAroundDuration;
            float timeElapsed = 0;

            while (timeElapsed < duration)
            {
                float t = timeElapsed / duration;

                rb.MoveRotation(Quaternion.Slerp(startRotation, targetRotation, t));

                timeElapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            isTurning = false;
            rb.MoveRotation(targetRotation);

            if (!isTurnedAround)
            {
            StartCoroutine(RaiseFlashLight());    
            }
        }
    }
    #endregion
    #region Flashlight Raising

    IEnumerator RaiseFlashLight()
    {
        Quaternion targetRotation = Quaternion.Euler(0,0,0);
        Quaternion startRotation = flashlight.transform.rotation;

        //TurnAroundAudio();

        float duration = flashlightRaiseDuration;
        float timeElapsed = 0;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            flashlight.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            timeElapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }
    IEnumerator LowerFlashLight()
    {
        Quaternion targetRotation = Quaternion.Euler(90,179.9f,0);
        Quaternion startRotation = flashlight.transform.rotation;

        float duration = flashlightLowerDuration;
        float timeElapsed = 0;

        while (timeElapsed < duration)
        {
            float t = timeElapsed / duration;

            flashlight.transform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            timeElapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }

    #endregion
    #region Audio Controls
    private void AudioCheck(){

        //If it's moving it plays the sound. Otherwise, it stops it
        if(isMoving){
            //If the Walking SFX isn't on, it turns it on
            if(!audioSource.isPlaying) audioSource.Play();
        } else audioSource.Stop();
        
    }

    private void OnCollisionEnter(Collision collision){
        // Sets the walking sound to whatever type of floor you're touching
        Debug.Log("Touched something");
        if(isMoving){
            if(collision.gameObject.CompareTag("Blood")) {
                Debug.Log("Touched Blood");
                audioSource.clip = bloodyFloor;}
            else {
                Debug.Log("Touched Metal");
                audioSource.clip = metalFloor;}
        }
        int choose = UnityEngine.Random.Range(0, prefabs.Length);


        GameObject newEnemy = Instantiate(prefabs[choose]);
        newEnemy.transform.position = new Vector3(this.transform.position.x,this.transform.position.y,this.transform.position.z + 8);
        
    }

    private void TurnAroundAudio(){

        //Stops the audio playing and replaces it with
        // the audio for turning around.
        audioSource.Stop();
        if(!isTurnedAround){
            audioSource.PlayOneShot(TurningBack);
        } else audioSource.PlayOneShot(TurningForward);
    }
    #endregion
}