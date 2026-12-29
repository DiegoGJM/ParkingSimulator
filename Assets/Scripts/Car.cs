using UnityEngine;

public class Car : MonoBehaviour
{
    public Rigidbody rb;
    public WheelCollider flwheel, frwheel, rlwheel, rrwheel;
    public float drivespeed, steerspeed;
    float horizontalInput, verticalInput;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //We get the input
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
    }

    //Everything related with physics goes here
    void FixedUpdate()
    {
        float motor = verticalInput * drivespeed;
        flwheel.motorTorque = motor;
        frwheel.motorTorque = motor;
        rlwheel.motorTorque = motor;
        rrwheel.motorTorque = motor;
        flwheel.steerAngle = steerspeed * horizontalInput;
        frwheel.steerAngle = steerspeed * horizontalInput;

    }
    
}
