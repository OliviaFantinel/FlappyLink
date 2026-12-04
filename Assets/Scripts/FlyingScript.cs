using System;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    [SerializeField] private int flyingSpeed = 0;
    [SerializeField] private Rigidbody2D rb;

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rb.linearVelocityY += flyingSpeed * Time.fixedDeltaTime;
        }

    }
}
