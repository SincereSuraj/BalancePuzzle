using UnityEngine;
using UnityEngine.InputSystem;

public class ControlHandler : MonoBehaviour
{

    public Rigidbody body;
    public InputAction joyStickInput;
    public InputAction gyroInput;

    public float rotationRate = 20, maxTilt = 10;
    public RectTransform joyStick;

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
            Vector3 inp = gyroInput.ReadValue<Vector3>().normalized * 3;
            additiveInput =new Vector3(inp.y, 0, -inp.x);}
    }
    private void CalculateRotation()
    {
        applyRotation = new Vector3(
            Mathf.Lerp(applyRotation.x, maxTilt * additiveInput.x, Time.fixedDeltaTime * rotationRate), 
            Mathf.Lerp(applyRotation.y, maxTilt * additiveInput.y, Time.fixedDeltaTime * rotationRate), 
            Mathf.Lerp(applyRotation.z, maxTilt * additiveInput.z, Time.fixedDeltaTime * rotationRate));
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
