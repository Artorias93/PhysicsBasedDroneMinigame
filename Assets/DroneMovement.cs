using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroneMovement : MonoBehaviour
{
    Rigidbody rb_drone;
    float initialUpForce;
    [Header("Speed Settings")]
    [SerializeField] private float idleUpForce = 100;
    [SerializeField] private float upForce = 200;
    [SerializeField] private float downForce = -200;
    [SerializeField] private float forwardForce = 100;
    [SerializeField] private float tiltAmountForward = 0;
    private float ForwardTiltVelocity;




    private void Awake()
    {
        rb_drone = GetComponent<Rigidbody>();
        initialUpForce = idleUpForce;
    }

    private void FixedUpdate()
    {
        VerticalMovement();
        ForwardMovement();
        rb_drone.AddRelativeForce(Vector3.up * idleUpForce);
        rb_drone.rotation = Quaternion.Euler(new Vector3(tiltAmountForward, rb_drone.rotation.y, rb_drone.rotation.z));         //Slope the Drone
    }

    void VerticalMovement()         //Handle the Vertical Movement of the Drone
    {
        if (Input.GetKey(KeyCode.W)) idleUpForce = upForce;
        else if (Input.GetKey(KeyCode.S)) idleUpForce = downForce;
        else if (!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.S)) idleUpForce = initialUpForce;
    }

    void ForwardMovement()          //Handle the Forward and Backward Movement of the Drone
    {
        if (Input.GetAxis("Vertical") != 0)
        {
            rb_drone.AddRelativeForce(Vector3.forward * Input.GetAxis("Vertical") * forwardForce);
            tiltAmountForward = Mathf.SmoothDamp(tiltAmountForward, 20 * Input.GetAxis("Vertical"),ref ForwardTiltVelocity, 0.1f);
        }
        else rb_drone.AddRelativeForce(Vector3.forward * Input.GetAxis("Vertical") * 0);
    }
}
