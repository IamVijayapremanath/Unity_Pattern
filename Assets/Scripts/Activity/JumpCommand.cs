
using UnityEngine;

public class JumpCommand : ICommand
{
    private float jumpForce =6f ;

    public void Execute(GameObject actor)
    {
        Rigidbody rb = actor.GetComponent<Rigidbody>();
        if (rb != null)
        {
            if (Mathf.Abs(rb.velocity.y) < 0.05f)
            {
                rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                Debug.Log("Command: Hero Jumped!");
            }
        }
    }
}
