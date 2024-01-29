using BalancePuzzle.Generator;
using UnityEngine;

public class ControlHandler : MonoBehaviour
{
    public GameObject pinBallPrefab;
    public float pinBallSpawnY = 0.5f;
    public float rotationRate = 20, maxTilt = 10;

    [Range(0, 1)] public float cameraTiltFactor = 0.3f;

    public bool joyStickState = false;         //To toggle between Gyro and joystick

    private Transform cameraTransform;
    private Vector3 additiveInput, applyRotation = Vector3.zero;
    private GameObject[] pinBalls;
    private InputHandlingSystem inputs;

    public void ChangeJoyStickState(bool newState) => joyStickState = newState;
    private void Awake()
    {
        MazeGenerator.OnSpawnBall += EstablishBallConfiguration;
        inputs = new InputHandlingSystem();
    }
    private void Start()
    {
        cameraTransform = Camera.main.transform.parent;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    private void EstablishBallConfiguration(float offset)
    {
        pinBalls = new GameObject[GameManager.Instance.BallCount];
        for (int i = 0; i < GameManager.Instance.BallCount; i++)
        {
            Vector2 pos = Random.insideUnitCircle.normalized * offset;
            pos.y = pinBallSpawnY;
            pinBalls[i] = Instantiate(pinBallPrefab, pos, Quaternion.identity, transform);
        }
    }
    private void FixedUpdate()
    {
        CollectInput();
        CalculateRotation();
        ApplyRotation();
    }
    private void CollectInput()
    {
        Vector3 acceleroInput = inputs.FindAction("Accelerometer").ReadValue<Vector3>().normalized * 3;
        acceleroInput = new Vector3(acceleroInput.x, acceleroInput.y, 0);


        Vector3 joyInput = inputs.FindAction("JoyStick").ReadValue<Vector2>();

        additiveInput = new Vector3(joyInput.y + acceleroInput.y, 0, -(joyInput.x + acceleroInput.x));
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
    private void OnDestroy()
    {
        MazeGenerator.OnSpawnBall -= EstablishBallConfiguration;
    }
}
