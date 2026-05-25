using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroInputHandler : MonoBehaviour
{
    private ICommand jumpButton;   //Command pattern
    private Rigidbody rb;
    private float moveSpeed = 5f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();   // component pattern

        jumpButton = new JumpCommand();  //Command pattern
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return; // singleton pattern

        if (Input.GetKeyDown(KeyCode.Space))
        {
            jumpButton.Execute(gameObject);
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 moveDirection = new Vector3(moveX, 0f, moveZ) * moveSpeed;
        rb.velocity = new Vector3(moveDirection.x, rb.velocity.y, moveDirection.z);
    }
}
