using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private Joystick joystick;
    [SerializeField]
    private float moveSpeed;

    private Vector3 moveInput;
    private Rigidbody rigid;
    private PlayerStack playerStack;

    private void Awake()
    {
        rigid = GetComponent<Rigidbody>();
        playerStack = GetComponent<PlayerStack>();
    }

    private void FixedUpdate()
    {
        Movement();
    }

    private void Movement()
    {
        moveInput = new Vector3(joystick.MoveDir.x, 0f, joystick.MoveDir.y);

        Vector3 velocity = moveInput * moveSpeed;

        rigid.velocity = velocity;

        if (moveInput.sqrMagnitude > 0.0001f)
        {
            playerStack.SetMoveDirection(moveInput.normalized);

            transform.forward = moveInput.normalized;
        }
    }
}
