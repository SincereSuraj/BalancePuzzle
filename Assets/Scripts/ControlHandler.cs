using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Gyroscope = UnityEngine.InputSystem.Gyroscope;

public class ControlHandler : MonoBehaviour
{

    public Rigidbody body;
    public InputAction joyStickInput;
    public InputAction gyroInput;
    public float rotationRate = 20, selfCenterRate = 3;

    private bool joyStickState = false;         //To toggle between Gyro and joystick
    private Vector3 additiveInput, applyRotation = Vector3.zero;
    public void ChangeJoyStickState(bool newState)=> joyStickState = newState;
    private void Update()
    {
        CollectInput();
    }
    private void FixedUpdate()
    {
        CalculateRotation();
        ApplyRotation();
    }
    private void CollectInput()
    {
        if (joyStickState)
        {
            Vector2 inp = joyStickInput.ReadValue<Vector2>();
            additiveInput = new Vector3(inp.y, 0, -inp.x);
        }
        else
        {
            Quaternion inp = gyroInput.ReadValue<Quaternion>();
            additiveInput = inp.eulerAngles.normalized;
            Debug.Log(inp.eulerAngles + " :::normalized " + inp.eulerAngles.normalized);
        }
    }
    private void CalculateRotation()
    {
        if (additiveInput.magnitude > 0)
        {
            applyRotation = new Vector3(Mathf.Clamp(applyRotation.x + rotationRate * additiveInput.x * Time.fixedDeltaTime, -10, 10), Mathf.Clamp(applyRotation.y + rotationRate * additiveInput.y * Time.fixedDeltaTime, -10, 10), Mathf.Clamp(applyRotation.z + rotationRate * additiveInput.z * Time.fixedDeltaTime, -10, 10));
        }
        else if(applyRotation.magnitude > 0)
        {
            applyRotation -= new Vector3(Mathf.Clamp(applyRotation.x * selfCenterRate * Time.fixedDeltaTime, -10, 10), Mathf.Clamp(applyRotation.y * selfCenterRate * Time.fixedDeltaTime, -10, 10), Mathf.Clamp(applyRotation.z * selfCenterRate * Time.fixedDeltaTime, -10, 10));
        }
    }
    private void ApplyRotation()
    {
        body.rotation = Quaternion.Euler(applyRotation);
    }
    private void OnEnable()
    {
        gyroInput.Enable();
        joyStickInput.Enable();
    }
    private void OnDisable()
    {
        gyroInput.Disable();
        joyStickInput.Disable();
    }
}
