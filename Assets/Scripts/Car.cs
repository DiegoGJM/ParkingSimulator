using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Car : MonoBehaviour
{
    [Header("References")]
    public Rigidbody rb;

    public WheelCollider flwheel;
    public WheelCollider frwheel;
    public WheelCollider rlwheel;
    public WheelCollider rrwheel;

    [Header("Driving Settings")]
    public float drivespeed;
    public float steerspeed;

    [Header("Braking Settings")]
    [SerializeField] private float brakeForce = 3000f;
    [SerializeField] private float idleBrakeForce = 100f;
    [SerializeField] private float stoppedSpeedThreshold = 0.15f;

    private float horizontalInput;
    private float verticalInput;

    private bool isBraking;
    private bool controlsLocked;

    public float CurrentSpeed =>
        rb.linearVelocity.magnitude;

    public float CurrentSpeedKmh =>
        CurrentSpeed * 3.6f;

    public bool IsStopped =>
        CurrentSpeed <= stoppedSpeedThreshold;

    public bool ControlsLocked =>
        controlsLocked;

    private void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }
    }

    private void Update()
    {
        if (controlsLocked)
        {
            horizontalInput = 0f;
            verticalInput = 0f;
            isBraking = true;
            return;
        }

        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        isBraking = Input.GetKey(KeyCode.Space);
    }

    private void FixedUpdate()
    {
        float motor = 0f;
        float brake = 0f;

        if (controlsLocked || isBraking)
        {
            brake = brakeForce;
        }
        else
        {
            motor = verticalInput * drivespeed;

            if (Mathf.Abs(verticalInput) < 0.01f)
            {
                brake = idleBrakeForce;
            }
        }

        ApplyMotorTorque(motor);
        ApplyBrakeTorque(brake);
        ApplySteering();
    }

    private void ApplyMotorTorque(float torque)
    {
        flwheel.motorTorque = torque;
        frwheel.motorTorque = torque;
        rlwheel.motorTorque = torque;
        rrwheel.motorTorque = torque;
    }

    private void ApplyBrakeTorque(float torque)
    {
        flwheel.brakeTorque = torque;
        frwheel.brakeTorque = torque;
        rlwheel.brakeTorque = torque;
        rrwheel.brakeTorque = torque;
    }

    private void ApplySteering()
    {
        float steeringAngle = horizontalInput * steerspeed;

        flwheel.steerAngle = steeringAngle;
        frwheel.steerAngle = steeringAngle;
    }

    public void SetControlsLocked(bool locked)
    {
        controlsLocked = locked;

        horizontalInput = 0f;
        verticalInput = 0f;
        isBraking = locked;

        if (locked)
        {
            ApplyMotorTorque(0f);
            ApplyBrakeTorque(brakeForce);
            ApplySteering();
        }
    }
}