using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    private Transform cam;
    private CharacterController charCon;

    [Header("PLAYER VALUES")]
    public float speed;
    private float tempSpeed;
    public float turnSpeed;
    private float gravity = -120.0f;

    private Vector3 finalDirection;

    [Header("INPUT ACTIONS")]
    public InputAction moveAction;
    public InputAction batAction;

    private bool batSwinging = false;

    private Vector2 moveInput;

    [Header("OBJECT REFERENCES")]
    public GameObject bat;

    void Start()
    {
        //Activate Input Actions
        moveAction.Enable();
        batAction.Enable();
        charCon = GetComponent<CharacterController>();
        cam = Camera.main.transform; //Cam now equals camera's position and rotation

        tempSpeed = speed; //so we know what to set speed back to after a bat swing
    }

    void Update()
    {
        //Check Player Inputs
        CheckMoveInput();
        CheckBatInput();
    }

    void CheckMoveInput()
    {
        Vector3 camDirection = CalculateCameraDirection(); //grab cam direction
        finalDirection = CalculatePlayerDirection(camDirection); //grab player direction

        if (finalDirection != Vector3.zero) //if != 0, then must be trying to move...
        {
            RotatePlayer(finalDirection); //so rotate accordingly
        }
        MoveWithGravity(finalDirection);
        
    }

    Vector3 CalculateCameraDirection()
    {
        Vector3 camPosition = new Vector3(cam.position.x, transform.position.y, cam.position.z); //Setting camera positon with player Y to prevent issues with downward rotated camera
        return (transform.position - camPosition).normalized; //Find direction camera is pointing at to decide what forward will be on input
        //Target direction = Target Position - Origin Position
    }

    Vector3 CalculatePlayerDirection(Vector3 camDirection)
    {
        //Take player direction from input, based on camera
        moveInput = moveAction.ReadValue<Vector2>();
        Vector3 forwardMovement = camDirection * moveInput.y;
        Vector3 horizontalMovement = cam.right * moveInput.x;
        return Vector3.ClampMagnitude(forwardMovement + horizontalMovement, 1); //Clamp, or limit, the vector into a 1 -1 range
    }

    void RotatePlayer(Vector3 direction)
    {
        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up); //Sets the direction to look, based on player input, rotating around Y axis
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime); //Smooth rotation based on speed over time
    }

    void MoveWithGravity(Vector3 direction)
    {
        direction.y += gravity * Time.deltaTime; //apply gravity
        charCon.Move(direction * speed * Time.deltaTime);
    }

    void CheckBatInput()
    {
        if(batAction.triggered && batSwinging == false) //if button pressed and not currently in mid swing
        {
            Debug.Log("Bat been swung!");
            batSwinging = true;
            StartCoroutine(BatSwing());
        }
        else if(batSwinging == true) //while bat is mid swing, player can't move
        {
            speed = 0;
        }
    }

    IEnumerator BatSwing()
    {
        bat.tag = "Bat"; //set tag so collisions activate

        //play animation
        bat.GetComponent<Animator>().Play("BatSwing");
        yield return new WaitForSeconds(0.66f);
        bat.GetComponent<Animator>().Play("New State");

        //turn swinging back off
        bat.tag = "Untagged";
        batSwinging = false;
        speed = tempSpeed;
    }
}