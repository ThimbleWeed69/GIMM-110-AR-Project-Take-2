using UnityEngine;
using UnitEye;
using JetBrains.Annotations;
using UnityEngine.InputSystem;
using UnityEditor.Rendering;

[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{
    //Variables
    [SerializeField] float moveSpeed = 5f;

    //Movement variables
    bool isMoving = false;
    int movementRegisterDeadzone = 0;

    //Turning around variables
    bool isTurnedAround = false;
    bool isTurning = false;

    //Allocations
    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null)
        {
            //If the eyes are closed or the player presses B (debug) then move the player forward
            if (UnitEyeAPI.IsBlinking())
            {
                //have a small buffer before the game registers that the player is moving forward to avoid jolting forward when the player blinks
                movementRegisterDeadzone++;
                if (movementRegisterDeadzone >= 4) MoveForward();
            }
            //Manual override to move forwards
            else if (Keyboard.current.bKey.isPressed)
            {
                MoveForward();
            }
            else
            {
                isMoving = false;
                movementRegisterDeadzone = 0;
            }

            //Turn around
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Debug.Log("Space key Pressed");
                TurnAround();
            }
        }
    }

    //Moving the player forward
    void MoveForward()
    {
        TurnForwards();

        isMoving = true;
        rb.linearVelocity = Vector3.forward * moveSpeed;
        Debug.Log("The player is moving" + rb.position);
    }

    //Turning around code
    void TurnAround()
    {
        if (!isTurnedAround)
        {
            TurnBackwards();
        }
        else
        {
            TurnForwards();
        }
    }

    void TurnForwards()
    {
        Debug.Log("TurnForwards() Called");
        //if (isTurnedAround == true)
        {
            //rb.rotation = Quaternion.RotateTowards(rb.rotation, rb.rotation, 360);
            isTurnedAround = false;
            Debug.Log("Turned forwards");
        }
    }

    void TurnBackwards()
    {
        Debug.Log("TurnBackwards() Called");
        //if (isTurnedAround == false)
        {
            rb.rotation = Quaternion.RotateTowards(rb.rotation, new Quaternion(0,180,0,0), 360);
            //rb.rotation = new Quaternion(0,180,0,0);
            isTurnedAround = true;
            Debug.Log("Turned backwards");
        }
    }
}
