using UnityEngine;
using UnitEye;
using JetBrains.Annotations;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]

public class PlayerMovement : MonoBehaviour
{
    //Variables
    [SerializeField] float moveSpeed = 5f;

    bool moving = false;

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
            if (UnitEyeAPI.IsBlinking() || Keyboard.current.bKey.isPressed)
            {
                MoveForward();
            }
            else
            {
                moving = false;
            }
        }
    }

    //Moving the player forward
    void MoveForward()
    {
        moving = true;
        rb.linearVelocity = Vector3.forward * moveSpeed;
        Debug.Log("The player is moving" + rb.position);
    }
}
