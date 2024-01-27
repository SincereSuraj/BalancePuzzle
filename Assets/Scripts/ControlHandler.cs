using UnityEngine;

public class ControlHandler : MonoBehaviour
{
    public InputHandlingSystem inputs;
    public GameObject[] pinBalls;
    public float rotationRate = 20, maxTilt = 10;
    
    [Range(0,1)]public float cameraTiltFactor = 0.3f;
    public Transform cameraTransform;

    private bool joyStickState = false;         //To toggle between Gyro and joystick
    private Vector3 additiveInput, applyRotation = Vector3.zero;
    public void ChangeJoyStickState(bool newState)=> joyStickState = newState;
    private void Awake()
    {
        inputs = new InputHandlingSystem();
    }
    private void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        EstablishBallConfiguration();
    }

    private void EstablishBallConfiguration()
    {
        for (int i = GameManager.Instance.LevelBallCount; i < pinBalls.Length; i++)
        {
            Destroy(pinBalls[i]);
        }
        pinBalls = new GameObject[0];
    }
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
            Vector2 inp = inputs.FindAction("JoyStick").ReadValue<Vector2>();
            additiveInput = new Vector3(inp.y, 0, -inp.x);
        }
        else
        {
            Vector3 inp = inputs.FindAction("Accelerometer").ReadValue<Vector3>().normalized * 3;
            inp = new Vector3(inp.x, inp.y, 0);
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
        transform.rotation = Quaternion.Euler(applyRotation);
        cameraTransform.rotation = Quaternion.Euler(-cameraTiltFactor * applyRotation);
    }
    private void OnEnable()
    {
        inputs.Enable();
    }
    private void OnDisable()
    {
        inputs.Disable();
    }
}
